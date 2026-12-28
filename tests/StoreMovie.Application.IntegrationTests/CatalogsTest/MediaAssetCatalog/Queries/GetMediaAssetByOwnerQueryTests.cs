using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Queries.GetByFilters;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MediaAssetCatalog.Queries;

public class GetMediaAssetByOwnerQueryTests : CatalogTestBase
{
    private GetMediaAssetByOwnerQueryHandler CreateHandler() =>
        new GetMediaAssetByOwnerQueryHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);

    [Fact]
    public async Task Handler_ShouldReturnNothing_ToAnonymous_ForUnpublishedMovie()
    {
        var movie = await SeedMovieAsync(published: false);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer);

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { ContentId = movie.Id }, CancellationToken.None);

        result.List.Should().BeEmpty();
    }

    [Fact]
    public async Task Handler_ShouldReturnOnlyActiveTrailers_ToAnonymous_ForPublishedMovie()
    {
        var movie = await SeedMovieAsync(published: true);
        var active = await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer, active: false);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Video);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Subtitle);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Audio);

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { ContentId = movie.Id }, CancellationToken.None);

        result.List.Select(a => a.Id).Should().Equal(active.Id);
    }

    [Fact]
    public async Task Handler_ShouldUseTheSeriesPublication_ForEpisodeAssets()
    {
        var series = await SeedSeriesAsync(published: true);
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var asset = await SeedMediaAssetAsync(episodeId: episode.Id, assetType: MediaAssetType.Trailer);
        await SeedMediaAssetAsync(episodeId: episode.Id, assetType: MediaAssetType.Video);
        AsViewer();

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { EpisodeId = episode.Id }, CancellationToken.None);

        result.List.Select(a => a.Id).Should().Equal(asset.Id);
    }

    [Fact]
    public async Task Handler_ShouldReturnNothing_ToViewer_ForEpisodeOfUnpublishedSeries()
    {
        var series = await SeedSeriesAsync(published: false);
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        await SeedMediaAssetAsync(episodeId: episode.Id, assetType: MediaAssetType.Trailer);
        AsViewer();

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { EpisodeId = episode.Id }, CancellationToken.None);

        result.List.Should().BeEmpty("no se exponen las URLs de episodios de series sin publicar");
    }

    [Fact]
    public async Task Handler_ShouldReturnEpisodeAssets_ToAdministrator_ForUnpublishedSeries()
    {
        var series = await SeedSeriesAsync(published: false);
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var asset = await SeedMediaAssetAsync(episodeId: episode.Id);
        AsAdministrator();

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { EpisodeId = episode.Id }, CancellationToken.None);

        result.List.Select(a => a.Id).Should().Equal(asset.Id);
    }

    [Fact]
    public async Task Handler_ShouldReturnAllAssetsSortedByType_ToAdministrator()
    {
        var movie = await SeedMovieAsync(published: false);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Subtitle, active: false);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Video);
        AsAdministrator();

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { ContentId = movie.Id }, CancellationToken.None);

        result.List.Select(a => a.AssetType).Should().Equal(MediaAssetType.Video, MediaAssetType.Subtitle);
    }

    [Fact]
    public async Task Handler_ShouldFilterActive_ForAdministratorAskingOnlyActive()
    {
        var movie = await SeedMovieAsync();
        await SeedMediaAssetAsync(contentId: movie.Id, active: false);
        var active = await SeedMediaAssetAsync(contentId: movie.Id);
        AsAdministrator();

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { ContentId = movie.Id, OnlyActive = true }, CancellationToken.None);

        result.List.Select(a => a.Id).Should().Equal(active.Id);
    }

    [Fact]
    public async Task Handler_ShouldNotMixOwners()
    {
        var movie = await SeedMovieAsync(published: true);
        var otherMovie = await SeedMovieAsync("Other", published: true);
        await SeedMediaAssetAsync(contentId: otherMovie.Id, assetType: MediaAssetType.Trailer);
        var asset = await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer);

        var result = await CreateHandler().Handle(new GetMediaAssetByOwnerQuery { ContentId = movie.Id }, CancellationToken.None);

        result.List.Select(a => a.Id).Should().Equal(asset.Id);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void Validator_ShouldRequireExactlyOneOwner(bool withContent, bool withEpisode)
    {
        var query = new GetMediaAssetByOwnerQuery
        {
            ContentId = withContent ? Guid.NewGuid() : null,
            EpisodeId = withEpisode ? Guid.NewGuid() : null
        };

        new GetMediaAssetByOwnerQueryValidator().Validate(query).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validator_ShouldPass_WithOneOwner()
    {
        new GetMediaAssetByOwnerQueryValidator().Validate(new GetMediaAssetByOwnerQuery { EpisodeId = Guid.NewGuid() }).IsValid.Should().BeTrue();
    }
}
