using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContent;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.ContentCatalog.Commands;

/// <summary>
/// Géneros, créditos, temporadas y episodios se borran en cascada en SQL Server (no en InMemory);
/// aquí se verifica lo que resuelve el handler: el contenido y los assets de los episodios de la serie.
/// </summary>
public class DeleteContentCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveMovie()
    {
        var movie = await SeedMovieAsync();

        var id = await new DeleteContentCommandHandler(Context).Handle(new DeleteContentCommand { Id = movie.Id }, CancellationToken.None);

        id.Should().Be(movie.Id);
        (await CreateContext().Contents.AnyAsync(c => c.Id == movie.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldRemoveSeriesAndTheAssetsOfAllItsEpisodes_KeepingOtherContentAssets()
    {
        var series = await SeedSeriesAsync();
        var season1 = await SeedSeasonAsync(series.Id, 1);
        var season2 = await SeedSeasonAsync(series.Id, 2);
        await SeedMediaAssetAsync(episodeId: (await SeedEpisodeAsync(season1.Id, 1)).Id);
        await SeedMediaAssetAsync(episodeId: (await SeedEpisodeAsync(season2.Id, 1)).Id);
        var otherSeries = await SeedSeriesAsync("Other");
        var otherSeason = await SeedSeasonAsync(otherSeries.Id, 1);
        var keptEpisodeAsset = await SeedMediaAssetAsync(episodeId: (await SeedEpisodeAsync(otherSeason.Id, 1)).Id);
        var movie = await SeedMovieAsync();
        var keptMovieAsset = await SeedMediaAssetAsync(contentId: movie.Id);

        await new DeleteContentCommandHandler(Context).Handle(new DeleteContentCommand { Id = series.Id }, CancellationToken.None);

        var context = CreateContext();
        (await context.Series.AnyAsync(s => s.Id == series.Id)).Should().BeFalse();
        (await context.MediaAssets.Select(m => m.Id).ToListAsync()).Should().BeEquivalentTo(new[] { keptEpisodeAsset.Id, keptMovieAsset.Id });
    }

    [Fact]
    public async Task Handle_ShouldRemoveTheEpisodeWatchProgressOfTheSeries_KeepingOtherContents()
    {
        var series = await SeedSeriesAsync();
        var episode = await SeedEpisodeAsync((await SeedSeasonAsync(series.Id, 1)).Id, 1);
        var otherSeries = await SeedSeriesAsync("Other");
        var otherEpisode = await SeedEpisodeAsync((await SeedSeasonAsync(otherSeries.Id, 1)).Id, 1);
        var movie = await SeedMovieAsync();
        var profile = await SeedProfileAsync();
        await SeedWatchProgressAsync(profile.Id, series.Id, episode.Id);
        var keptEpisodeProgress = await SeedWatchProgressAsync(profile.Id, otherSeries.Id, otherEpisode.Id);
        var keptMovieProgress = await SeedWatchProgressAsync(profile.Id, movie.Id);

        await new DeleteContentCommandHandler(Context).Handle(new DeleteContentCommand { Id = series.Id }, CancellationToken.None);

        (await CreateContext().WatchProgresses.Select(w => w.Id).ToListAsync())
            .Should().BeEquivalentTo(new[] { keptEpisodeProgress.Id, keptMovieProgress.Id });
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenContentDoesNotExist()
    {
        Func<Task> act = () => new DeleteContentCommandHandler(Context).Handle(new DeleteContentCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
