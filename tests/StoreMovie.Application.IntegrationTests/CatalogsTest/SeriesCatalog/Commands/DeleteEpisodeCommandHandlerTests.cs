using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteEpisode;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class DeleteEpisodeCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveEpisodeAndItsAssets()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var otherEpisode = await SeedEpisodeAsync(season.Id, 2);
        await SeedMediaAssetAsync(episodeId: episode.Id);
        var keptAsset = await SeedMediaAssetAsync(episodeId: otherEpisode.Id);

        var id = await new DeleteEpisodeCommandHandler(Context).Handle(new DeleteEpisodeCommand { Id = episode.Id }, CancellationToken.None);

        id.Should().Be(episode.Id);
        var context = CreateContext();
        (await context.Episodes.Select(e => e.Id).ToListAsync()).Should().Equal(otherEpisode.Id);
        (await context.MediaAssets.Select(m => m.Id).ToListAsync()).Should().Equal(keptAsset.Id);
    }

    [Fact]
    public async Task Handle_ShouldRemoveTheWatchProgressOfTheEpisode_KeepingOtherEpisodes()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var otherEpisode = await SeedEpisodeAsync(season.Id, 2);
        var profile = await SeedProfileAsync();
        await SeedWatchProgressAsync(profile.Id, series.Id, episode.Id);
        var keptProgress = await SeedWatchProgressAsync(profile.Id, series.Id, otherEpisode.Id);

        await new DeleteEpisodeCommandHandler(Context).Handle(new DeleteEpisodeCommand { Id = episode.Id }, CancellationToken.None);

        (await CreateContext().WatchProgresses.Select(w => w.Id).ToListAsync()).Should().Equal(keptProgress.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenEpisodeDoesNotExist()
    {
        Func<Task> act = () => new DeleteEpisodeCommandHandler(Context).Handle(new DeleteEpisodeCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
