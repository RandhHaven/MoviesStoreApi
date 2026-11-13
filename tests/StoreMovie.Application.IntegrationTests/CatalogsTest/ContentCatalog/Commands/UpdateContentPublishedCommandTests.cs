using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.UpdateContentPublished;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.ContentCatalog.Commands;

public class UpdateContentPublishedCommandTests : CatalogTestBase
{
    private const string NotReadyMessage = "A movie needs an active video and a series needs at least one episode before being published.";

    [Fact]
    public async Task Handler_ShouldPublishContent()
    {
        var movie = await SeedMovieAsync(published: false);

        var id = await new UpdateContentPublishedCommandHandler(Context).Handle(new UpdateContentPublishedCommand { Id = movie.Id, Published = true }, CancellationToken.None);

        id.Should().Be(movie.Id);
        (await CreateContext().Contents.SingleAsync(c => c.Id == movie.Id)).Published.Should().BeTrue();
    }

    [Fact]
    public async Task Handler_ShouldThrowNotFoundException_WhenContentDoesNotExist()
    {
        Func<Task> act = () => new UpdateContentPublishedCommandHandler(Context).Handle(new UpdateContentPublishedCommand { Id = Guid.NewGuid(), Published = true }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenPublishingMovieWithoutVideo()
    {
        var movie = await SeedMovieAsync();
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer);

        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = movie.Id, Published = true });

        result.Errors.Should().Contain(e => e.ErrorMessage == NotReadyMessage);
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenPublishingMovieWhoseVideoIsInactive()
    {
        var movie = await SeedMovieAsync();
        await SeedMediaAssetAsync(contentId: movie.Id, active: false);

        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = movie.Id, Published = true });

        result.Errors.Should().Contain(e => e.ErrorMessage == NotReadyMessage);
    }

    [Fact]
    public async Task Validator_ShouldPass_WhenPublishingMovieWithActiveVideo()
    {
        var movie = await SeedMovieAsync();
        await SeedMediaAssetAsync(contentId: movie.Id);

        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = movie.Id, Published = true });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenPublishingSeriesWithoutEpisodes()
    {
        var series = await SeedSeriesAsync();
        await SeedSeasonAsync(series.Id, 1);

        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = series.Id, Published = true });

        result.Errors.Should().Contain(e => e.ErrorMessage == NotReadyMessage);
    }

    [Fact]
    public async Task Validator_ShouldPass_WhenPublishingSeriesWithEpisodes()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        await SeedEpisodeAsync(season.Id, 1);

        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = series.Id, Published = true });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldAlwaysAllowUnpublishing()
    {
        var movie = await SeedMovieAsync(published: true);

        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = movie.Id, Published = false });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldLetUnknownContentThrough_SoTheHandlerReturnsNotFound()
    {
        var result = await new UpdateContentPublishedCommandValidator(Context).ValidateAsync(new UpdateContentPublishedCommand { Id = Guid.NewGuid(), Published = true });

        result.IsValid.Should().BeTrue();
    }
}
