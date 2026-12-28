using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PlanCommerce.Commands;

public class CreatePlanCommandHandlerTests : CommerceTestBase
{
    [Fact]
    public async Task Handle_ShouldPersistThePlan_WithCodeAndCurrencyInUpperCase()
    {
        var id = await new CreatePlanCommandHandler(Context).Handle(new CreatePlanCommand
        {
            Code = " basic ",
            Name = " Basic ",
            Description = "One profile",
            Price = 4999.99m,
            Currency = "usd",
            BillingPeriodMonths = 3,
            MaxQuality = MediaQuality.FullHD,
            MaxProfiles = 2
        }, CancellationToken.None);

        var plan = await CreateContext().SubscriptionPlans.SingleAsync(p => p.Id == id);
        plan.Code.Should().Be("BASIC");
        plan.Name.Should().Be("Basic");
        plan.Description.Should().Be("One profile");
        plan.Price.Should().Be(4999.99m);
        plan.Currency.Should().Be("USD");
        plan.BillingPeriodMonths.Should().Be(3);
        plan.MaxQuality.Should().Be(MediaQuality.FullHD);
        plan.MaxProfiles.Should().Be(2);
        plan.Active.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldReturnValidationError_WhenAConcurrentRequestCreatedTheSameCode()
    {
        await SeedPlanAsync("BASIC");

        Func<Task> act = () => new CreatePlanCommandHandler(ContextWhoseSaveViolatesTheCodeIndex().Object)
            .Handle(new CreatePlanCommand { Code = "basic", Name = "Basic", Price = 1 }, CancellationToken.None);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors.Should().ContainKey("Code");
    }
}
