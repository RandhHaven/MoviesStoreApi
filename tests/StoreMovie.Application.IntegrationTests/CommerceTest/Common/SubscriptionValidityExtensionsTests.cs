using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Domain.Enums;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.Common;

public class SubscriptionValidityExtensionsTests : CommerceTestBase
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    public async Task CurrentOn_ShouldIncludeTheWholeLastDay(int daysLeft, bool expected)
    {
        var plan = await SeedPlanAsync();
        var periodEnd = Now.Date.AddDays(daysLeft);
        await SeedSubscriptionAsync(plan.Id, currentPeriodEnd: periodEnd);
        var endOfDay = Now.Date.AddDays(1).AddSeconds(-1);

        (await Context.Subscriptions.CurrentOn(endOfDay).AnyAsync()).Should().Be(expected);
        periodEnd.IsCurrentOn(endOfDay).Should().Be(expected);
    }

    [Fact]
    public async Task CurrentOn_ShouldIncludeACanceledSubscriptionStillPaid()
    {
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, status: SubscriptionStatus.Canceled);

        (await Context.Subscriptions.CurrentOn(Now).AnyAsync()).Should().BeTrue();
    }
}
