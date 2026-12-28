using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Commands.UpdateWatchProgress;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchProgressConsumption.Commands;

public class UpdateWatchProgressCommandHandlerTests : ConsumptionTestBase
{
    private UpdateWatchProgressCommandHandler Handler => CreateHandler(Context);

    private UpdateWatchProgressCommandHandler CreateHandler(IApplicationDbContext context) =>
        new UpdateWatchProgressCommandHandler(context, CurrentUserService.Object, Clock.Object, Mapper);

    [Fact]
    public async Task Handle_ShouldCreateTheProgressOfAMovie()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);

        var dto = await Handler.Handle(new UpdateWatchProgressCommand
        {
            ProfileId = profile.Id,
            ContentId = movie.Id,
            PositionSeconds = 600,
            DurationSeconds = 8160
        }, CancellationToken.None);

        dto.ContentId.Should().Be(movie.Id);
        dto.ContentType.Should().Be(ContentType.Movie);
        dto.Title.Should().Be(movie.Title);
        dto.EpisodeId.Should().BeNull();
        dto.SeasonNumber.Should().BeNull();
        dto.EpisodeNumber.Should().BeNull();
        dto.EpisodeTitle.Should().BeNull();
        dto.PositionSeconds.Should().Be(600);
        dto.Completed.Should().BeFalse();
        dto.LastWatchedAt.Should().Be(Now);
        (await CreateContext().WatchProgresses.SingleAsync()).ProfileId.Should().Be(profile.Id);
    }

    [Fact]
    public async Task Handle_ShouldAssociateTheProgressOfAnEpisodeWithItsSeries()
    {
        var profile = await SeedProfileAsync();
        var series = await SeedSeriesAsync(published: true);
        var season = await SeedSeasonAsync(series.Id, 2);
        var episode = await SeedEpisodeAsync(season.Id, 3, "Ghosts");

        var dto = await Handler.Handle(new UpdateWatchProgressCommand
        {
            ProfileId = profile.Id,
            EpisodeId = episode.Id,
            PositionSeconds = 600,
            DurationSeconds = 2700
        }, CancellationToken.None);

        dto.ContentId.Should().Be(series.Id);
        dto.ContentType.Should().Be(ContentType.Series);
        dto.Title.Should().Be(series.Title);
        dto.EpisodeId.Should().Be(episode.Id);
        dto.SeasonNumber.Should().Be(2);
        dto.EpisodeNumber.Should().Be(3);
        dto.EpisodeTitle.Should().Be(episode.Title);
    }

    [Fact]
    public async Task Handle_ShouldUpdateTheExistingProgress_KeepingASingleOne()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedWatchProgressAsync(profile.Id, movie.Id);
        Clock.SetupGet(c => c.Now).Returns(Now.AddHours(1));

        await Handler.Handle(new UpdateWatchProgressCommand
        {
            ProfileId = profile.Id,
            ContentId = movie.Id,
            PositionSeconds = 1200,
            DurationSeconds = 2700
        }, CancellationToken.None);

        var stored = await CreateContext().WatchProgresses.SingleAsync();
        stored.PositionSeconds.Should().Be(1200);
        stored.LastWatchedAt.Should().Be(Now.AddHours(1));
    }

    [Theory]
    [InlineData(899, 1000, false)]
    [InlineData(900, 1000, true)]
    [InlineData(1000, 1000, true)]
    [InlineData(2147483647, 2147483647, true)]
    public async Task Handle_ShouldMarkItAsCompleted_FromNinetyPercent(int position, int duration, bool completed)
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);

        var dto = await Handler.Handle(new UpdateWatchProgressCommand
        {
            ProfileId = profile.Id,
            ContentId = movie.Id,
            PositionSeconds = position,
            DurationSeconds = duration
        }, CancellationToken.None);

        dto.Completed.Should().Be(completed);
    }

    [Fact]
    public async Task Handle_ShouldReopenACompletedMovie_WhenItIsWatchedAgain()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new WatchProgress { ProfileId = profile.Id, ContentId = movie.Id, PositionSeconds = 2700, DurationSeconds = 2700, Completed = true, LastWatchedAt = Now });

        var dto = await Handler.Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, ContentId = movie.Id, PositionSeconds = 10, DurationSeconds = 2700 }, CancellationToken.None);

        dto.Completed.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenASeriesIsGivenWithoutAnEpisode()
    {
        var profile = await SeedProfileAsync();
        var series = await SeedSeriesAsync(published: true);

        Func<Task> act = () => Handler.Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, ContentId = series.Id, DurationSeconds = 2700 }, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<ValidationException>()).Which;
        thrown.Errors["EpisodeId"].Should().Contain(ContentAvailabilityExtensions.EpisodeRequiredMessage);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheEpisodeDoesNotExist()
    {
        var profile = await SeedProfileAsync();

        Func<Task> act = () => Handler.Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, EpisodeId = Guid.NewGuid(), DurationSeconds = 2700 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheSeriesOfTheEpisodeIsNotPublished()
    {
        var profile = await SeedProfileAsync();
        var series = await SeedSeriesAsync(published: false);
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);

        Func<Task> act = () => Handler.Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, EpisodeId = episode.Id, DurationSeconds = 2700 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenTheContentIsAboveTheProfileRating()
    {
        var profile = await SeedAsync(new AccountProfile { AccountId = ConsumerId, Name = "Kids", IsKids = true, MaxAgeRating = AgeRating.Plus7 });
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, ContentId = movie.Id, DurationSeconds = 2700 }, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        (await CreateContext().WatchProgresses.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, ContentId = movie.Id, DurationSeconds = 2700 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldUpdateTheProgressOfTheConcurrentRequest_WhenItWasCreatedFirst()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        var context = ContextWhoseFirstSaveLosesTheRace(new WatchProgress
        {
            ProfileId = profile.Id,
            ContentId = movie.Id,
            PositionSeconds = 10,
            DurationSeconds = 2700,
            LastWatchedAt = Now
        });

        var dto = await CreateHandler(context.Object).Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, ContentId = movie.Id, PositionSeconds = 20, DurationSeconds = 2700 }, CancellationToken.None);

        dto.PositionSeconds.Should().Be(20);
        (await CreateContext().WatchProgresses.SingleAsync()).PositionSeconds.Should().Be(20);
    }

    [Fact]
    public async Task Handle_ShouldRethrow_WhenTheSaveFailsForAnotherReason()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        var context = ContextWhoseFirstSaveLosesTheRace(null);

        Func<Task> act = () => CreateHandler(context.Object).Handle(new UpdateWatchProgressCommand { ProfileId = profile.Id, ContentId = movie.Id, DurationSeconds = 2700 }, CancellationToken.None);

        await act.Should().ThrowAsync<DbUpdateException>();
    }
}
