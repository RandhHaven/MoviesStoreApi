using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.CreateMediaAsset;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MediaAssetCatalog.Commands;

public class CreateMediaAssetCommandTests : CatalogTestBase
{
    private const string OwnerMessage = "Specify either a movie (ContentId) or an episode (EpisodeId), not both.";

    private static CreateMediaAssetCommand Video(Guid? contentId = null, Guid? episodeId = null) => new CreateMediaAssetCommand
    {
        ContentId = contentId,
        EpisodeId = episodeId,
        AssetType = MediaAssetType.Video,
        Quality = MediaQuality.FullHD,
        Url = "https://blob.example/video.mp4"
    };

    private async Task<Guid> SeedEpisodeIdAsync()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        return (await SeedEpisodeAsync(season.Id, 1)).Id;
    }

    [Fact]
    public async Task Handler_ShouldCreateActiveAsset()
    {
        var movie = await SeedMovieAsync();

        var id = await new CreateMediaAssetCommandHandler(Context).Handle(Video(contentId: movie.Id), CancellationToken.None);

        var asset = await CreateContext().MediaAssets.SingleAsync(m => m.Id == id);
        asset.ContentId.Should().Be(movie.Id);
        asset.EpisodeId.Should().BeNull();
        asset.Quality.Should().Be(MediaQuality.FullHD);
        asset.Active.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldPass_ForMovieVideo()
    {
        var movie = await SeedMovieAsync();

        (await new CreateMediaAssetCommandValidator(Context).ValidateAsync(Video(contentId: movie.Id))).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldPass_ForEpisodeVideo()
    {
        var episodeId = await SeedEpisodeIdAsync();

        (await new CreateMediaAssetCommandValidator(Context).ValidateAsync(Video(episodeId: episodeId))).IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenOwnerIsMissing()
    {
        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(Video());

        result.Errors.Should().Contain(e => e.ErrorMessage == OwnerMessage);
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenBothOwnersAreSet()
    {
        var movie = await SeedMovieAsync();
        var episodeId = await SeedEpisodeIdAsync();

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(Video(movie.Id, episodeId));

        result.Errors.Should().Contain(e => e.ErrorMessage == OwnerMessage);
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenContentIsASeries()
    {
        var series = await SeedSeriesAsync();

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(Video(contentId: series.Id));

        result.Errors.Should().Contain(e => e.ErrorMessage.StartsWith("The content does not exist or is not a movie"));
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenEpisodeDoesNotExist()
    {
        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(Video(episodeId: Guid.NewGuid()));

        result.Errors.Should().Contain(e => e.ErrorMessage == "The episode does not exist.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenVideoHasNoQuality()
    {
        var movie = await SeedMovieAsync();
        var command = Video(contentId: movie.Id);
        command.Quality = null;

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "Video assets require a quality.");
    }

    [Theory]
    [InlineData(MediaAssetType.Subtitle)]
    [InlineData(MediaAssetType.Audio)]
    public async Task Validator_ShouldFail_WhenSubtitleOrAudioHasNoLanguage(MediaAssetType assetType)
    {
        var movie = await SeedMovieAsync();
        var command = new CreateMediaAssetCommand { ContentId = movie.Id, AssetType = assetType, Url = "https://blob.example/track" };

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "Subtitle and audio assets require a language.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("videos/matrix.mp4")]
    [InlineData("/videos/matrix.mp4")]
    [InlineData("file:///videos/matrix.mp4")]
    [InlineData("ftp://blob.example/matrix.mp4")]
    [InlineData("javascript:alert(1)")]
    public async Task Validator_ShouldFail_WhenUrlIsNotAbsoluteHttp(string url)
    {
        var movie = await SeedMovieAsync();
        var command = Video(contentId: movie.Id);
        command.Url = url;

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMediaAssetCommand.Url));
    }

    [Theory]
    [InlineData("http://blob.example/matrix.mp4")]
    [InlineData("https://blob.example/matrix.mp4")]
    public async Task Validator_ShouldPass_ForHttpAndHttpsUrls(string url)
    {
        var movie = await SeedMovieAsync();
        var command = Video(contentId: movie.Id);
        command.Url = url;

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenSizesAreNotPositive()
    {
        var movie = await SeedMovieAsync();
        var command = Video(contentId: movie.Id);
        command.DurationSeconds = 0;
        command.SizeBytes = -1;

        var result = await new CreateMediaAssetCommandValidator(Context).ValidateAsync(command);

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(CreateMediaAssetCommand.DurationSeconds),
            nameof(CreateMediaAssetCommand.SizeBytes)
        });
    }
}
