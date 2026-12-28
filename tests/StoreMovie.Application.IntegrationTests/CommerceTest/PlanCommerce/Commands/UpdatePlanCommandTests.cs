using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.UpdatePlan;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PlanCommerce.Commands;

public class UpdatePlanCommandTests : CommerceTestBase
{
    private static UpdatePlanCommand Command(Guid id, string code) => new UpdatePlanCommand
    {
        Id = id,
        Code = code,
        Name = "Renamed",
        Price = 2000m,
        MaxQuality = MediaQuality.UHD4K,
        MaxProfiles = 5,
        Active = false
    };

    [Fact]
    public async Task Validate_ShouldPass_WhenKeepingItsOwnCode()
    {
        var plan = await SeedPlanAsync("BASIC");

        (await new UpdatePlanCommandValidator(Context).ValidateAsync(Command(plan.Id, "basic"))).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTheCodeBelongsToAnotherPlan()
    {
        await SeedPlanAsync("BASIC");
        var plan = await SeedPlanAsync("PREMIUM");

        var result = await new UpdatePlanCommandValidator(Context).ValidateAsync(Command(plan.Id, "basic"));

        result.Errors.Should().Contain(e => e.ErrorMessage == PlanCodeRules.DuplicateCodeMessage);
    }

    [Fact]
    public async Task Handle_ShouldUpdateAndDeactivateThePlan_KeepingItsSubscriptions()
    {
        var plan = await SeedPlanAsync("BASIC");
        var subscription = await SeedSubscriptionAsync(plan.Id);

        var dto = await new UpdatePlanCommandHandler(Context, Mapper).Handle(Command(plan.Id, "BASIC"), CancellationToken.None);

        dto.Name.Should().Be("Renamed");
        dto.Price.Should().Be(2000m);
        dto.Active.Should().BeFalse();
        (await CreateContext().Subscriptions.SingleAsync()).Id.Should().Be(subscription.Id);
        (await CreateContext().SubscriptionPlans.SingleAsync()).Active.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenThePlanDoesNotExist()
    {
        Func<Task> act = () => new UpdatePlanCommandHandler(Context, Mapper).Handle(Command(Guid.NewGuid(), "BASIC"), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
