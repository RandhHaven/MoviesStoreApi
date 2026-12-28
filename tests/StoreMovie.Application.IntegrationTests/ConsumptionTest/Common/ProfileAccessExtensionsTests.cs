using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;

public class ProfileAccessExtensionsTests : ConsumptionTestBase
{
    [Fact]
    public async Task GetOwnProfileAsync_ShouldReturnTheProfile_WhenItBelongsToTheCurrentAccount()
    {
        var profile = await SeedProfileAsync(ConsumerId);

        var found = await Context.GetOwnProfileAsync(CurrentUserService.Object, profile.Id, CancellationToken.None);

        found.Id.Should().Be(profile.Id);
    }

    [Fact]
    public async Task GetOwnProfileAsync_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);

        Func<Task> act = () => Context.GetOwnProfileAsync(CurrentUserService.Object, profile.Id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetOwnProfileAsync_ShouldThrowNotFoundException_WhenTheProfileDoesNotExist()
    {
        Func<Task> act = () => Context.GetOwnProfileAsync(CurrentUserService.Object, Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
