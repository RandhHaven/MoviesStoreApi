using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Queries.GetPlayback;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.PlaybackConsumption;

public class GetPlaybackQueryTests : ConsumptionTestBase
{
    private Task<PlaybackDto> PlayAsync(Guid profileId, Guid? contentId = null, Guid? episodeId = null) =>
        new GetPlaybackQueryHandler(Context, Mapper, CurrentUserService.Object, Clock.Object)
            .Handle(new GetPlaybackQuery { ProfileId = profileId, ContentId = contentId, EpisodeId = episodeId }, CancellationToken.None);

    private Task<MediaAsset> SeedVideoAsync(Guid contentId, MediaQuality quality) =>
        SeedAsync(new MediaAsset { ContentId = contentId, AssetType = MediaAssetType.Video, Quality = quality, Url = $"https://blob.example/{quality}", Active = true });

    [Fact]
    public async Task Handle_ShouldReturnActiveAssets_WithVideosUpToThePlanQuality()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedCurrentPlanAsync(maxQuality: MediaQuality.FullHD);
        var fullHd = await SeedVideoAsync(movie.Id, MediaQuality.FullHD);
        var sd = await SeedVideoAsync(movie.Id, MediaQuality.SD);
        await SeedVideoAsync(movie.Id, MediaQuality.UHD4K);
        var subtitle = await SeedMediaAssetAsync(movie.Id, assetType: MediaAssetType.Subtitle);
        await SeedMediaAssetAsync(movie.Id, assetType: MediaAssetType.Audio, active: false);

        var dto = await PlayAsync(profile.Id, movie.Id);

        dto.ContentId.Should().Be(movie.Id);
        dto.EpisodeId.Should().BeNull();
        dto.Title.Should().Be(movie.Title);
        dto.ResumePositionSeconds.Should().Be(0);
        dto.Assets.Select(a => a.Id).Should().Equal(sd.Id, fullHd.Id, subtitle.Id);
    }

    [Fact]
    public async Task Handle_ShouldReturnTheEpisodeAssetsAndItsOwnProgress()
    {
        var profile = await SeedProfileAsync();
        var series = await SeedSeriesAsync(published: true);
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var other = await SeedEpisodeAsync(season.Id, 2);
        await SeedCurrentPlanAsync();
        var asset = await SeedMediaAssetAsync(episodeId: episode.Id);
        await SeedMediaAssetAsync(episodeId: other.Id);
        await SeedWatchProgressAsync(profile.Id, series.Id, episode.Id);

        var dto = await PlayAsync(profile.Id, episodeId: episode.Id);

        dto.ContentId.Should().Be(series.Id);
        dto.EpisodeId.Should().Be(episode.Id);
        dto.Title.Should().Be(episode.Title);
        dto.ResumePositionSeconds.Should().Be(600);
        dto.Assets.Select(a => a.Id).Should().Equal(asset.Id);
        (await PlayAsync(profile.Id, episodeId: other.Id)).ResumePositionSeconds.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldStartOver_WhenTheContentWasCompleted()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedCurrentPlanAsync();
        await SeedAsync(new WatchProgress
        {
            ProfileId = profile.Id, ContentId = movie.Id, PositionSeconds = 95, DurationSeconds = 100, Completed = true, LastWatchedAt = Now
        });

        (await PlayAsync(profile.Id, movie.Id)).ResumePositionSeconds.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldThrowForbiddenAccessException_WithoutACurrentSubscription()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        Func<Task> act = () => PlayAsync(profile.Id, movie.Id);

        await act.Should().ThrowAsync<ForbiddenAccessException>("la cuenta nunca se suscribió");

        await SeedCurrentPlanAsync(periodEnd: Now.Date.AddDays(-1));
        await SeedCurrentPlanAsync(OtherConsumerId);
        await act.Should().ThrowAsync<ForbiddenAccessException>("la suscripción venció y la vigente es de otra cuenta");
    }

    [Fact]
    public async Task Handle_ShouldPlay_WhenTheRenewalWasCanceledButThePeriodIsPaid()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedCurrentPlanAsync(periodEnd: Now.Date, status: SubscriptionStatus.Canceled);

        (await PlayAsync(profile.Id, movie.Id)).ContentId.Should().Be(movie.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_ForAnotherAccountProfileOrUnavailableContent()
    {
        var own = await SeedProfileAsync();
        var foreign = await SeedProfileAsync(OtherConsumerId);
        var published = await SeedMovieAsync(published: true);
        var unpublished = await SeedMovieAsync("Draft", published: false);
        await SeedCurrentPlanAsync();

        foreach (var play in new Func<Task>[]
        {
            () => PlayAsync(foreign.Id, published.Id),
            () => PlayAsync(own.Id, unpublished.Id),
            () => PlayAsync(own.Id, episodeId: Guid.NewGuid())
        })
        {
            await play.Should().ThrowAsync<NotFoundException>();
        }
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenTheRatingExceedsTheProfile()
    {
        var profile = await SeedAsync(new AccountProfile { AccountId = ConsumerId, Name = "Kids", MaxAgeRating = AgeRating.Plus7 });
        var movie = await SeedMovieAsync(published: true);
        await SeedCurrentPlanAsync();

        Func<Task> act = () => PlayAsync(profile.Id, movie.Id);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors["ContentId"]
            .Should().Equal(ContentAvailabilityExtensions.NotAvailableForProfileMessage);
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_ForASeriesWithoutEpisode()
    {
        var profile = await SeedProfileAsync();
        var series = await SeedSeriesAsync(published: true);
        await SeedCurrentPlanAsync();

        Func<Task> act = () => PlayAsync(profile.Id, series.Id);

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors["EpisodeId"]
            .Should().Equal(ContentAvailabilityExtensions.EpisodeRequiredMessage);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    public void Validator_ShouldRequireExactlyOneOwner(bool withContent, bool withEpisode, bool expected)
    {
        var query = new GetPlaybackQuery
        {
            ContentId = withContent ? Guid.NewGuid() : null,
            EpisodeId = withEpisode ? Guid.NewGuid() : null
        };

        new GetPlaybackQueryValidator().Validate(query).IsValid.Should().Be(expected);
    }
}
