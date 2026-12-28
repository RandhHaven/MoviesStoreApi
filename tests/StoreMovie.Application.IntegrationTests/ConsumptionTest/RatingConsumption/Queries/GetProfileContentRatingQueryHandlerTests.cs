using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.RatingConsumption.Queries;

public class GetProfileContentRatingQueryHandlerTests : ConsumptionTestBase
{
    private GetProfileContentRatingQueryHandler Handler => new GetProfileContentRatingQueryHandler(Context, CurrentUserService.Object, Mapper);

    [Fact]
    public async Task Handle_ShouldReturnTheProfileRating()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = 4, Review = "Good" });

        var dto = await Handler.Handle(new GetProfileContentRatingQuery { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        dto.Score.Should().Be(4);
        dto.Review.Should().Be("Good");
        dto.ProfileName.Should().Be("Main");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileHasNotRatedTheContent()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new GetProfileContentRatingQuery { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = 4 });

        Func<Task> act = () => Handler.Handle(new GetProfileContentRatingQuery { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
