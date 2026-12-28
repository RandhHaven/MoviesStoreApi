using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetAllPagination;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.RatingConsumption.Queries;

public class GetContentRatingWithPaginationHandlerTests : ConsumptionTestBase
{
    private GetContentRatingWithPaginationHandler Handler => new GetContentRatingWithPaginationHandler(Context, Mapper);

    [Fact]
    public async Task Handle_ShouldReturnTheContentRatings_MostRecentFirst_Paginated()
    {
        AsAnonymous();
        var movie = await SeedMovieAsync(published: true);
        var otherMovie = await SeedMovieAsync("Other", published: true);
        var names = new[] { "Ana", "Bruno", "Carla" };
        for (var i = 0; i < names.Length; i++)
        {
            var profile = await SeedProfileAsync($"account-{i}", names[i]);
            Clock.SetupGet(c => c.Now).Returns(Now.AddMinutes(i));
            await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = i + 3 });
            await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = otherMovie.Id, Score = 1 });
        }

        var page = await Handler.Handle(new GetContentRatingWithPagination { ContentId = movie.Id, PageNumber = 1, PageSize = 2 }, CancellationToken.None);

        page.TotalCount.Should().Be(3);
        page.Items.Select(r => r.ProfileName).Should().Equal("Carla", "Bruno");
        page.Items.Should().OnlyContain(r => r.ContentId == movie.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheContentIsNotPublished()
    {
        AsAnonymous();
        var movie = await SeedMovieAsync(published: false);

        Func<Task> act = () => Handler.Handle(new GetContentRatingWithPagination { ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public void Validate_ShouldFail_WhenThePageIsOutOfRange(int pageNumber, int pageSize)
    {
        var result = new GetContentRatingWithPaginationValidator()
            .Validate(new GetContentRatingWithPagination { PageNumber = pageNumber, PageSize = pageSize });

        result.IsValid.Should().BeFalse();
    }
}
