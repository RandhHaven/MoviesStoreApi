using FluentAssertions;
using Moq;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetCurrentSubscription;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Infrastructure.Identity;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.SubscriptionCommerce.Queries;

public class GetSubscriptionQueryHandlerTests : CommerceTestBase
{
    private GetCurrentSubscriptionQueryHandler CurrentHandler =>
        new GetCurrentSubscriptionQueryHandler(Context, Mapper, CurrentUserService.Object, Clock.Object);

    private GetSubscriptionWithPaginationHandler AllHandler =>
        new GetSubscriptionWithPaginationHandler(Context, Mapper, IdentityService.Object, Clock.Object);

    [Fact]
    public async Task GetCurrent_ShouldReturnTheLatestSubscriptionOfTheAccount()
    {
        AsConsumer();
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, currentPeriodEnd: Now.Date.AddMonths(-6));
        var latest = await SeedSubscriptionAsync(plan.Id);
        await SeedSubscriptionAsync(plan.Id, OtherConsumerId, currentPeriodEnd: Now.Date.AddYears(1));

        var dto = await CurrentHandler.Handle(new GetCurrentSubscriptionQuery(), CancellationToken.None);

        dto.Id.Should().Be(latest.Id);
        dto.Plan.Id.Should().Be(plan.Id);
        dto.IsCurrent.Should().BeTrue();
        dto.UserName.Should().BeNull();
    }

    [Fact]
    public async Task GetCurrent_ShouldReturnAnExpiredSubscriptionAsNotCurrent()
    {
        AsConsumer();
        var plan = await SeedPlanAsync();
        await SeedSubscriptionAsync(plan.Id, currentPeriodEnd: Now.Date.AddDays(-1));

        (await CurrentHandler.Handle(new GetCurrentSubscriptionQuery(), CancellationToken.None)).IsCurrent.Should().BeFalse();
    }

    [Fact]
    public async Task GetCurrent_ShouldThrowNotFoundException_WhenTheAccountHasNoSubscription()
    {
        AsConsumer();

        Func<Task> act = () => CurrentHandler.Handle(new GetCurrentSubscriptionQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetAll_ShouldFilterByPlanValidityAndUser_AndIncludeTheUserName()
    {
        var basic = await SeedPlanAsync("BASIC");
        var premium = await SeedPlanAsync("PREMIUM");
        await SeedAsync(new ApplicationUser { Id = ConsumerId, UserName = "ana@test", Email = "ana@test" });
        await SeedAsync(new ApplicationUser { Id = OtherConsumerId, UserName = "beto@test", Email = "beto@test" });
        var current = await SeedSubscriptionAsync(basic.Id);
        var expired = await SeedSubscriptionAsync(premium.Id, OtherConsumerId, currentPeriodEnd: Now.Date.AddDays(-1));
        IdentityService.Setup(i => i.SearchUserIds("beto")).Returns(Context.Users.Where(u => u.Email.Contains("beto")).Select(u => u.Id));
        IdentityService.Setup(i => i.GetUserNamesAsync(It.IsAny<IList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, string> { [ConsumerId] = "ana@test" });

        var all = await AllHandler.Handle(new GetSubscriptionWithPagination(), CancellationToken.None);
        all.TotalCount.Should().Be(2);
        all.Items.Single(s => s.Id == current.Id).UserName.Should().Be("ana@test");
        all.Items.Single(s => s.Id == current.Id).IsCurrent.Should().BeTrue();
        all.Items.Single(s => s.Id == expired.Id).IsCurrent.Should().BeFalse();

        await ShouldReturn(new GetSubscriptionWithPagination { OnlyCurrent = true }, current.Id);
        await ShouldReturn(new GetSubscriptionWithPagination { PlanId = premium.Id }, expired.Id);
        await ShouldReturn(new GetSubscriptionWithPagination { Search = " beto " }, expired.Id);
    }

    [Theory]
    [InlineData(0, 10, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 101, false)]
    [InlineData(1, 100, true)]
    public void Validate_ShouldCheckThePage(int pageNumber, int pageSize, bool expected)
    {
        new GetSubscriptionWithPaginationValidator()
            .Validate(new GetSubscriptionWithPagination { PageNumber = pageNumber, PageSize = pageSize }).IsValid.Should().Be(expected);
    }

    private async Task ShouldReturn(GetSubscriptionWithPagination query, Guid expectedId)
    {
        (await AllHandler.Handle(query, CancellationToken.None)).Items.Select(s => s.Id).Should().Equal(expectedId);
    }
}
