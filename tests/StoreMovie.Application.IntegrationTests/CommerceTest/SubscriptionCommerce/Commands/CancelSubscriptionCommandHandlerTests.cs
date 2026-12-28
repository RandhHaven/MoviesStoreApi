using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CancelSubscription;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.SubscriptionCommerce.Commands;

public class CancelSubscriptionCommandHandlerTests : CommerceTestBase
{
    public CancelSubscriptionCommandHandlerTests()
    {
        AsConsumer();
    }

    private CancelSubscriptionCommandHandler Handler => new CancelSubscriptionCommandHandler(Context, Mapper, CurrentUserService.Object, Clock.Object);

    [Fact]
    public async Task Handle_ShouldCancelTheRenewal_KeepingTheAccess()
    {
        var plan = await SeedPlanAsync();
        var subscription = await SeedSubscriptionAsync(plan.Id);

        var dto = await Handler.Handle(new CancelSubscriptionCommand(), CancellationToken.None);

        dto.Status.Should().Be(SubscriptionStatus.Canceled);
        dto.CanceledAt.Should().Be(Now);
        dto.CurrentPeriodEnd.Should().Be(subscription.CurrentPeriodEnd);
        dto.IsCurrent.Should().BeTrue();
        (await CreateContext().Subscriptions.SingleAsync()).Status.Should().Be(SubscriptionStatus.Canceled);
    }

    [Fact]
    public async Task Handle_ShouldKeepTheFirstCancellationDate_WhenItWasAlreadyCanceled()
    {
        var plan = await SeedPlanAsync();
        var subscription = await SeedSubscriptionAsync(plan.Id, status: SubscriptionStatus.Canceled);

        var dto = await Handler.Handle(new CancelSubscriptionCommand(), CancellationToken.None);

        dto.CanceledAt.Should().Be(subscription.CanceledAt);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheAccountHasNoSubscription()
    {
        Func<Task> act = () => Handler.Handle(new CancelSubscriptionCommand(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
