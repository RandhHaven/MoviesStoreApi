using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Update;
using Moq;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.RenewSubscription;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.SubscriptionCommerce.Commands;

public class RenewSubscriptionCommandHandlerTests : CommerceTestBase
{
    public RenewSubscriptionCommandHandlerTests()
    {
        AsConsumer();
    }

    private RenewSubscriptionCommandHandler Handler =>
        new RenewSubscriptionCommandHandler(Context, Mapper, CurrentUserService.Object, Clock.Object, PaymentGateway.Object);

    private static RenewSubscriptionCommand Command() => new RenewSubscriptionCommand { PaymentMethod = "VISA" };

    [Theory]
    [InlineData(10, 10)]
    [InlineData(0, 0)]
    [InlineData(-5, 0)]
    public async Task Handle_ShouldExtendFromThePeriodEnd_OrFromTodayWhenExpired(int daysLeft, int expectedStart)
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        var subscription = await SeedSubscriptionAsync(plan.Id, currentPeriodEnd: Now.Date.AddDays(daysLeft));
        var periodStart = Now.Date.AddDays(expectedStart);

        var dto = await Handler.Handle(Command(), CancellationToken.None);

        dto.Id.Should().Be(subscription.Id);
        dto.CurrentPeriodEnd.Should().Be(periodStart.AddMonths(1));
        dto.IsCurrent.Should().BeTrue();
        var payment = await CreateContext().Payments.SingleAsync();
        payment.SubscriptionId.Should().Be(subscription.Id);
        payment.PeriodStart.Should().Be(periodStart);
        payment.PeriodEnd.Should().Be(periodStart.AddMonths(1));
    }

    [Fact]
    public async Task Handle_ShouldReactivateACanceledSubscription()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, status: SubscriptionStatus.Canceled);

        var dto = await Handler.Handle(Command(), CancellationToken.None);

        dto.Status.Should().Be(SubscriptionStatus.Active);
        dto.CanceledAt.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldRecordTheRejectedPayment_WithoutExtendingTheSubscription()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        var subscription = await SeedSubscriptionAsync(plan.Id);
        PaymentGatewayResponds(Result.Failure(new[] { "Insufficient funds" }), null);

        Func<Task> act = () => Handler.Handle(Command(), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        (await CreateContext().Subscriptions.SingleAsync()).CurrentPeriodEnd.Should().Be(subscription.CurrentPeriodEnd);
        var payment = await CreateContext().Payments.SingleAsync();
        payment.Status.Should().Be(PaymentStatus.Rejected);
        payment.SubscriptionId.Should().Be(subscription.Id);
    }

    [Fact]
    public async Task Handle_ShouldAddItsPeriodAfterTheOther_WhenAConcurrentRenewalWins()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync();
        var subscription = await SeedSubscriptionAsync(plan.Id);

        var context = ContextWhoseFirstSaveFails(async () =>
        {
            var other = CreateContext();
            (await other.Subscriptions.SingleAsync()).CurrentPeriodEnd = subscription.CurrentPeriodEnd.AddMonths(1);
            await other.SaveChangesAsync();

            var entry = Context.ChangeTracker.Entries<Subscription>().Single();
            return new DbUpdateConcurrencyException("The data may have been modified.", new IUpdateEntry[] { entry.GetInfrastructure() });
        });
        var handler = new RenewSubscriptionCommandHandler(context.Object, Mapper, CurrentUserService.Object, Clock.Object, PaymentGateway.Object);

        var dto = await handler.Handle(Command(), CancellationToken.None);

        dto.CurrentPeriodEnd.Should().Be(subscription.CurrentPeriodEnd.AddMonths(2));
        (await CreateContext().Subscriptions.SingleAsync()).CurrentPeriodEnd.Should().Be(subscription.CurrentPeriodEnd.AddMonths(2));
        (await CreateContext().Payments.SingleAsync()).PeriodStart.Should().Be(subscription.CurrentPeriodEnd.AddMonths(1));
    }

    [Fact]
    public async Task Handle_ShouldNotCharge_WhenThePlanWasDeactivated()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync(active: false);
        await SeedSubscriptionAsync(plan.Id);

        Func<Task> act = () => Handler.Handle(Command(), CancellationToken.None);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors["PlanId"].Should().Equal(PaymentQuoteExtensions.InactivePlanMessage);
        PaymentGateway.Verify(g => g.ChargeAsync(It.IsAny<PaymentCharge>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheAccountHasNoSubscription()
    {
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, OtherConsumerId);

        Func<Task> act = () => Handler.Handle(Command(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
