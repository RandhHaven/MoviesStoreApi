using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteSeason;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

/// <summary>
/// La cascada Season -> Episodes la hace SQL Server; aquí se verifica lo que resuelve el handler:
/// borrar la temporada y los MediaAssets de sus episodios (ClientCascade), sin tocar los de otras temporadas.
/// </summary>
public class DeleteSeasonCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveSeasonAndTheAssetsOfItsEpisodes()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var otherSeason = await SeedSeasonAsync(series.Id, 2);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var otherEpisode = await SeedEpisodeAsync(otherSeason.Id, 1);
        await SeedMediaAssetAsync(episodeId: episode.Id);
        await SeedMediaAssetAsync(episodeId: episode.Id, assetType: MediaAssetType.Subtitle);
        var keptAsset = await SeedMediaAssetAsync(episodeId: otherEpisode.Id);

        var id = await new DeleteSeasonCommandHandler(Context).Handle(new DeleteSeasonCommand { Id = season.Id }, CancellationToken.None);

        id.Should().Be(season.Id);
        var context = CreateContext();
        (await context.Seasons.AnyAsync(s => s.Id == season.Id)).Should().BeFalse();
        (await context.MediaAssets.Select(m => m.Id).ToListAsync()).Should().Equal(keptAsset.Id);
    }

    [Fact]
    public async Task Handle_ShouldRemoveTheWatchProgressOfItsEpisodes_KeepingOtherSeasons()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var otherSeason = await SeedSeasonAsync(series.Id, 2);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var otherEpisode = await SeedEpisodeAsync(otherSeason.Id, 1);
        var profile = await SeedProfileAsync();
        await SeedWatchProgressAsync(profile.Id, series.Id, episode.Id);
        var keptProgress = await SeedWatchProgressAsync(profile.Id, series.Id, otherEpisode.Id);

        await new DeleteSeasonCommandHandler(Context).Handle(new DeleteSeasonCommand { Id = season.Id }, CancellationToken.None);

        (await CreateContext().WatchProgresses.Select(w => w.Id).ToListAsync()).Should().Equal(keptProgress.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenSeasonDoesNotExist()
    {
        Func<Task> act = () => new DeleteSeasonCommandHandler(Context).Handle(new DeleteSeasonCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
