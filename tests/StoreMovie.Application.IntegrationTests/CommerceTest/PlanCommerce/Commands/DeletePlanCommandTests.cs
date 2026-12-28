using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.DeletePlan;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PlanCommerce.Commands;

public class DeletePlanCommandTests : CommerceTestBase
{
    private DeletePlanCommandValidator Validator => new DeletePlanCommandValidator(Context);

    [Fact]
    public async Task Validate_ShouldPass_WhenThePlanIsNotInUse()
    {
        var plan = await SeedPlanAsync("BASIC");
        var other = await SeedPlanAsync("PREMIUM");
        await SeedSubscriptionAsync(other.Id);

        (await Validator.ValidateAsync(new DeletePlanCommand { Id = plan.Id })).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenThePlanHasSubscriptions()
    {
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id);

        (await Validator.ValidateAsync(new DeletePlanCommand { Id = plan.Id })).Errors
            .Should().Contain(e => e.ErrorMessage == DeletePlanCommandValidator.InUseMessage);
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenThePlanOnlyHasARejectedPayment()
    {
        var plan = await SeedPlanAsync();
        await SeedAsync(new Payment { AccountId = ConsumerId, PlanId = plan.Id, MethodPaymentId = Guid.NewGuid(), Status = PaymentStatus.Rejected });

        (await Validator.ValidateAsync(new DeletePlanCommand { Id = plan.Id })).Errors
            .Should().Contain(e => e.ErrorMessage == DeletePlanCommandValidator.InUseMessage);
    }

    [Fact]
    public async Task Handle_ShouldRemoveThePlan()
    {
        var plan = await SeedPlanAsync();

        var id = await new DeletePlanCommandHandler(Context).Handle(new DeletePlanCommand { Id = plan.Id }, CancellationToken.None);

        id.Should().Be(plan.Id);
        (await CreateContext().SubscriptionPlans.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenThePlanDoesNotExist()
    {
        Func<Task> act = () => new DeletePlanCommandHandler(Context).Handle(new DeletePlanCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
