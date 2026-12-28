using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.DeleteContentRating;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.RatingConsumption.Commands;

public class DeleteContentRatingCommandHandlerTests : ConsumptionTestBase
{
    private DeleteContentRatingCommandHandler Handler => new DeleteContentRatingCommandHandler(Context, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldRemoveTheProfileRating_KeepingOtherProfiles()
    {
        var profile = await SeedProfileAsync();
        var other = await SeedProfileAsync(name: "Kids");
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = 4 });
        var kept = await SeedAsync(new ContentRating { ProfileId = other.Id, ContentId = movie.Id, Score = 2 });

        var id = await Handler.Handle(new DeleteContentRatingCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        id.Should().Be(movie.Id);
        (await CreateContext().ContentRatings.Select(r => r.Id).ToListAsync()).Should().Equal(kept.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileHasNotRatedTheContent()
    {
        var profile = await SeedProfileAsync();

        Func<Task> act = () => Handler.Handle(new DeleteContentRatingCommand { ProfileId = profile.Id, ContentId = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_AndKeepTheRating_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = 4 });

        Func<Task> act = () => Handler.Handle(new DeleteContentRatingCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        (await CreateContext().ContentRatings.AnyAsync()).Should().BeTrue();
    }
}
