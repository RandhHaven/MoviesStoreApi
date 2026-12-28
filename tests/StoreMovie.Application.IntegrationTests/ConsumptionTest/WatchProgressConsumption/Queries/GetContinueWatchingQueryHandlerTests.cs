using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetContinueWatching;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchProgressConsumption.Queries;

public class GetContinueWatchingQueryHandlerTests : ConsumptionTestBase
{
    private GetContinueWatchingQueryHandler Handler => new GetContinueWatchingQueryHandler(Context, Mapper, CurrentUserService.Object);

    private Task<WatchProgress> SeedAsync(Guid profileId, Guid contentId, int minutes, Guid? episodeId = null, bool completed = false) =>
        SeedAsync(new WatchProgress
        {
            ProfileId = profileId,
            ContentId = contentId,
            EpisodeId = episodeId,
            PositionSeconds = completed ? 2700 : 600,
            DurationSeconds = 2700,
            Completed = completed,
            LastWatchedAt = Now.AddMinutes(minutes)
        });

    [Fact]
    public async Task Handle_ShouldReturnTheUnfinishedContentOfTheProfile_LastWatchedFirst()
    {
        var profile = await SeedProfileAsync();
        var other = await SeedProfileAsync(name: "Kids");
        var first = await SeedMovieAsync("First", published: true);
        var second = await SeedMovieAsync("Second", published: true);
        var finished = await SeedMovieAsync("Finished", published: true);
        var fromOther = await SeedMovieAsync("From other", published: true);
        await SeedAsync(profile.Id, first.Id, 1);
        await SeedAsync(profile.Id, second.Id, 2);
        await SeedAsync(profile.Id, finished.Id, 3, completed: true);
        await SeedAsync(other.Id, fromOther.Id, 4);
        await SeedAsync(other.Id, first.Id, 5);

        var result = await Handler.Handle(new GetContinueWatchingQuery { ProfileId = profile.Id }, CancellationToken.None);

        result.List.Select(w => w.Title).Should().Equal("Second", "First");
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyTheLastUnfinishedEpisodeOfASeries()
    {
        var profile = await SeedProfileAsync();
        var series = await SeedSeriesAsync(published: true);
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode1 = await SeedEpisodeAsync(season.Id, 1);
        var episode2 = await SeedEpisodeAsync(season.Id, 2);
        var episode3 = await SeedEpisodeAsync(season.Id, 3);
        await SeedAsync(profile.Id, series.Id, 1, episode1.Id);
        await SeedAsync(profile.Id, series.Id, 2, episode2.Id);
        await SeedAsync(profile.Id, series.Id, 3, episode3.Id, completed: true);

        var result = await Handler.Handle(new GetContinueWatchingQuery { ProfileId = profile.Id }, CancellationToken.None);

        result.List.Select(w => w.EpisodeId).Should().Equal(episode2.Id);
        result.List[0].EpisodeNumber.Should().Be(2);
    }

    [Fact]
    public async Task Handle_ShouldHideContentThatIsNotAvailable()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: false);
        await SeedAsync(profile.Id, movie.Id, 1);

        var result = await Handler.Handle(new GetContinueWatchingQuery { ProfileId = profile.Id }, CancellationToken.None);

        result.List.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnAtMostTheLimit()
    {
        var profile = await SeedProfileAsync();
        for (var i = 0; i <= GetContinueWatchingQueryHandler.MaxItems; i++)
        {
            var movie = await SeedMovieAsync($"Movie {i}", published: true);
            await SeedAsync(profile.Id, movie.Id, i);
        }

        var result = await Handler.Handle(new GetContinueWatchingQuery { ProfileId = profile.Id }, CancellationToken.None);

        result.List.Should().HaveCount(GetContinueWatchingQueryHandler.MaxItems);
        result.List.Should().NotContain(w => w.Title == "Movie 0", "queda afuera lo que se vio hace más tiempo");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);

        Func<Task> act = () => Handler.Handle(new GetContinueWatchingQuery { ProfileId = profile.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
