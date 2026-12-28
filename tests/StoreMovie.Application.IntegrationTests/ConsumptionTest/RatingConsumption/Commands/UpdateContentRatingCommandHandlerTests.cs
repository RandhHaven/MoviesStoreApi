using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.UpdateContentRating;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.RatingConsumption.Commands;

public class UpdateContentRatingCommandHandlerTests : ConsumptionTestBase
{
    private UpdateContentRatingCommandHandler Handler => new UpdateContentRatingCommandHandler(Context, CurrentUserService.Object, Mapper);

    [Fact]
    public async Task Handle_ShouldCreateTheRating_WhenTheProfileHasNotRatedTheContent()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);

        var dto = await Handler.Handle(new UpdateContentRatingCommand
        {
            ProfileId = profile.Id,
            ContentId = movie.Id,
            Score = 4,
            Review = "  Great movie  "
        }, CancellationToken.None);

        dto.ContentId.Should().Be(movie.Id);
        dto.ProfileName.Should().Be(profile.Name);
        dto.Score.Should().Be(4);
        dto.Review.Should().Be("Great movie");
        dto.DateCreated.Should().Be(Now);
        (await CreateContext().ContentRatings.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Handle_ShouldReplaceTheExistingRating_KeepingASingleOne()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = 2, Review = "Meh" });

        var dto = await Handler.Handle(new UpdateContentRatingCommand
        {
            ProfileId = profile.Id,
            ContentId = movie.Id,
            Score = 5,
            Review = "   "
        }, CancellationToken.None);

        dto.Score.Should().Be(5);
        dto.Review.Should().BeNull("una reseña en blanco se guarda como sin reseña");
        var stored = await CreateContext().ContentRatings.SingleAsync();
        stored.Score.Should().Be(5);
        stored.LastDateModified.Should().Be(Now);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new UpdateContentRatingCommand { ProfileId = profile.Id, ContentId = movie.Id, Score = 3 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheContentIsNotPublished()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: false);

        Func<Task> act = () => Handler.Handle(new UpdateContentRatingCommand { ProfileId = profile.Id, ContentId = movie.Id, Score = 3 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenTheContentIsAboveTheProfileRating()
    {
        var profile = await SeedAsync(new AccountProfile { AccountId = ConsumerId, Name = "Kids", IsKids = true, MaxAgeRating = AgeRating.Plus7 });
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new UpdateContentRatingCommand { ProfileId = profile.Id, ContentId = movie.Id, Score = 3 }, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        (await CreateContext().ContentRatings.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldUpdateTheRatingOfTheConcurrentRequest_WhenItWasCreatedFirst()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        var context = ContextWhoseFirstSaveLosesTheRace(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = 1 });

        var dto = await new UpdateContentRatingCommandHandler(context.Object, CurrentUserService.Object, Mapper)
            .Handle(new UpdateContentRatingCommand { ProfileId = profile.Id, ContentId = movie.Id, Score = 5 }, CancellationToken.None);

        dto.Score.Should().Be(5);
        (await CreateContext().ContentRatings.SingleAsync()).Score.Should().Be(5);
    }
}
