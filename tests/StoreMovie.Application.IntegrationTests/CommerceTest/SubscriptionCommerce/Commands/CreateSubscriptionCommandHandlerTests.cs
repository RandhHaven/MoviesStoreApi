using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CreateSubscription;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.SubscriptionCommerce.Commands;

public class CreateSubscriptionCommandHandlerTests : CommerceTestBase
{
    public CreateSubscriptionCommandHandlerTests()
    {
        AsConsumer();
    }

    private CreateSubscriptionCommandHandler Handler(IApplicationDbContext? context = null) =>
        new CreateSubscriptionCommandHandler(context ?? Context, Mapper, CurrentUserService.Object, Clock.Object, PaymentGateway.Object);

    private static CreateSubscriptionCommand Command(Guid planId, int dues = 1) =>
        new CreateSubscriptionCommand { PlanId = planId, PaymentMethod = "VISA", Dues = dues };

    [Fact]
    public async Task Handle_ShouldCreateTheSubscriptionAndRecordTheApprovedPayment()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync(price: 1000m);
        var line = await SeedAsync(NewPromotionLine(discount: 10, dues: 3, interest: 20));

        var dto = await Handler().Handle(Command(plan.Id, dues: 3), CancellationToken.None);

        dto.IsCurrent.Should().BeTrue();
        dto.Status.Should().Be(SubscriptionStatus.Active);
        dto.Plan.Code.Should().Be(plan.Code);
        dto.StartDate.Should().Be(Now.Date);
        dto.CurrentPeriodEnd.Should().Be(Now.Date.AddMonths(1));

        var payment = await CreateContext().Payments.SingleAsync();
        payment.AccountId.Should().Be(ConsumerId);
        payment.SubscriptionId.Should().Be(dto.Id);
        payment.PromotionConfigureId.Should().Be(line.Id);
        payment.Status.Should().Be(PaymentStatus.Approved);
        payment.GatewayReference.Should().Be("REF-1");
        payment.Price.Should().Be(1000m);
        payment.DiscountAmount.Should().Be(100m);
        payment.InterestAmount.Should().Be(180m);
        payment.Total.Should().Be(1080m);
        payment.PeriodStart.Should().Be(Now.Date);
        payment.PeriodEnd.Should().Be(Now.Date.AddMonths(1));
        PaymentGateway.Verify(g => g.ChargeAsync(
            It.Is<PaymentCharge>(c => c.AccountId == ConsumerId && c.Amount == 1080m && c.Dues == 3 && c.PaymentMethodCode == "VISA" && c.Currency == "ARS"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldRecordTheRejectedPayment_WithoutCreatingTheSubscription()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        PaymentGatewayResponds(Result.Failure(new[] { "Insufficient funds" }), "REF-2");

        Func<Task> act = () => Handler().Handle(Command(plan.Id), CancellationToken.None);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors["PaymentMethod"]
            .Should().Equal(SubscriptionPaymentExtensions.PaymentRejectedMessage);
        (await CreateContext().Subscriptions.AnyAsync()).Should().BeFalse();
        var payment = await CreateContext().Payments.SingleAsync();
        payment.Status.Should().Be(PaymentStatus.Rejected);
        payment.SubscriptionId.Should().BeNull();
        payment.GatewayReference.Should().Be("REF-2");
    }

    [Theory]
    [InlineData(SubscriptionStatus.Active)]
    [InlineData(SubscriptionStatus.Canceled)]
    public async Task Handle_ShouldNotCharge_WhenTheAccountHasACurrentSubscription(SubscriptionStatus status)
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, status: status, currentPeriodEnd: Now.Date);

        Func<Task> act = () => Handler().Handle(Command(plan.Id), CancellationToken.None);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors["PlanId"]
            .Should().Equal(CreateSubscriptionCommandHandler.AlreadySubscribedMessage);
        PaymentGateway.Verify(g => g.ChargeAsync(It.IsAny<PaymentCharge>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldSubscribe_WhenOnlyOtherAccountOrAnExpiredSubscriptionExist()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, OtherConsumerId);
        await SeedSubscriptionAsync(plan.Id, currentPeriodEnd: Now.Date.AddDays(-1));

        var dto = await Handler().Handle(Command(plan.Id), CancellationToken.None);

        dto.IsCurrent.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldKeepThePaymentWithoutSubscription_WhenAConcurrentSignupWins()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        var context = ContextWhoseFirstSaveFails(async () =>
        {
            var other = CreateContext();
            other.Add(new Subscription { AccountId = ConsumerId, PlanId = plan.Id, StartDate = Now.Date, CurrentPeriodEnd = Now.Date.AddMonths(1) });
            await other.SaveChangesAsync();
            return new DbUpdateException("An error occurred while saving the entity changes.");
        });

        Func<Task> act = () => Handler(context.Object).Handle(Command(plan.Id), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        (await CreateContext().Subscriptions.CountAsync()).Should().Be(1);
        var payment = await CreateContext().Payments.SingleAsync();
        payment.Status.Should().Be(PaymentStatus.Approved);
        payment.SubscriptionId.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldRethrow_WhenTheSaveFailsForAnotherReason()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();

        var context = ContextWhoseFirstSaveFails(() => Task.FromResult(new DbUpdateException("An error occurred while saving the entity changes.")));

        Func<Task> act = () => Handler(context.Object).Handle(Command(plan.Id), CancellationToken.None);

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenThePlanDoesNotExist()
    {
        Func<Task> act = () => Handler().Handle(Command(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
