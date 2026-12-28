using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetAllPagination;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchProgressConsumption.Queries;

public class GetWatchHistoryWithPaginationHandlerTests : ConsumptionTestBase
{
    private GetWatchHistoryWithPaginationHandler Handler => new GetWatchHistoryWithPaginationHandler(Context, Mapper, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldReturnFinishedAndUnfinished_LastWatchedFirst_Paginated()
    {
        var profile = await SeedProfileAsync();
        var other = await SeedProfileAsync(name: "Kids");
        for (var i = 1; i <= 3; i++)
        {
            var movie = await SeedMovieAsync($"Movie {i}", published: true);
            await SeedAsync(new WatchProgress { ProfileId = profile.Id, ContentId = movie.Id, PositionSeconds = 2700, DurationSeconds = 2700, Completed = i == 3, LastWatchedAt = Now.AddMinutes(i) });
            await SeedWatchProgressAsync(other.Id, movie.Id);
        }

        var page = await Handler.Handle(new GetWatchHistoryWithPagination { ProfileId = profile.Id, PageNumber = 1, PageSize = 2 }, CancellationToken.None);

        page.TotalCount.Should().Be(3);
        page.Items.Select(w => w.Title).Should().Equal("Movie 3", "Movie 2");
    }

    [Fact]
    public async Task Handle_ShouldHideContentThatIsNotAvailable()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: false);
        await SeedWatchProgressAsync(profile.Id, movie.Id);

        var page = await Handler.Handle(new GetWatchHistoryWithPagination { ProfileId = profile.Id }, CancellationToken.None);

        page.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);

        Func<Task> act = () => Handler.Handle(new GetWatchHistoryWithPagination { ProfileId = profile.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void Validate_ShouldFail_WhenThePageIsOutOfRange(int pageNumber, int pageSize)
    {
        var result = new GetWatchHistoryWithPaginationValidator()
            .Validate(new GetWatchHistoryWithPagination { PageNumber = pageNumber, PageSize = pageSize });

        result.IsValid.Should().BeFalse();
    }
}
