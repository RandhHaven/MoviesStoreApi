using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Infrastructure.Persistence;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.Common;

public class SeedPlansTests : CommerceTestBase
{
    [Fact]
    public async Task SeedPlansAsync_ShouldCreateTheConfiguredPlans_WhenThereAreNone()
    {
        await ApplicationDbContextSeed.SeedPlansAsync(Context, new[] { NewPlan("BASIC"), NewPlan("PREMIUM") });

        (await CreateContext().SubscriptionPlans.Select(p => p.Code).ToListAsync()).Should().BeEquivalentTo("BASIC", "PREMIUM");
    }

    [Fact]
    public async Task SeedPlansAsync_ShouldDoNothing_WhenThereIsAlreadyAPlan()
    {
        await SeedPlanAsync("OTHER");

        await ApplicationDbContextSeed.SeedPlansAsync(Context, new[] { NewPlan("BASIC") });

        (await CreateContext().SubscriptionPlans.Select(p => p.Code).ToListAsync()).Should().Equal("OTHER");
    }

    [Fact]
    public async Task SeedPlansAsync_ShouldDoNothing_WhenNoPlansAreConfigured()
    {
        await ApplicationDbContextSeed.SeedPlansAsync(Context, null);

        (await CreateContext().SubscriptionPlans.AnyAsync()).Should().BeFalse();
    }
}
