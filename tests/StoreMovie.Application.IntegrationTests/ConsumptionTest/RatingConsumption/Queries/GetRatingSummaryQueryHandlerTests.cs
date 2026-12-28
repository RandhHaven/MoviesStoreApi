using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetRatingSummary;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.RatingConsumption.Queries;

public class GetRatingSummaryQueryHandlerTests : ConsumptionTestBase
{
    private GetRatingSummaryQueryHandler Handler => new GetRatingSummaryQueryHandler(Context);

    [Fact]
    public async Task Handle_ShouldReturnTheAverageRoundedToOneDecimal_AndTheCount()
    {
        AsAnonymous();
        var movie = await SeedMovieAsync(published: true);
        var scores = new[] { 5, 4, 4 };
        for (var i = 0; i < scores.Length; i++)
        {
            var profile = await SeedProfileAsync($"account-{i}");
            await SeedAsync(new ContentRating { ProfileId = profile.Id, ContentId = movie.Id, Score = scores[i] });
        }

        var summary = await Handler.Handle(new GetRatingSummaryQuery { ContentId = movie.Id }, CancellationToken.None);

        summary.ContentId.Should().Be(movie.Id);
        summary.AverageScore.Should().Be(4.3m);
        summary.RatingCount.Should().Be(3);
    }

    [Fact]
    public async Task Handle_ShouldReturnNoAverage_WhenTheContentHasNoRatings()
    {
        AsAnonymous();
        var movie = await SeedMovieAsync(published: true);

        var summary = await Handler.Handle(new GetRatingSummaryQuery { ContentId = movie.Id }, CancellationToken.None);

        summary.AverageScore.Should().BeNull();
        summary.RatingCount.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheContentIsNotPublished()
    {
        AsAnonymous();
        var movie = await SeedMovieAsync(published: false);

        Func<Task> act = () => Handler.Handle(new GetRatingSummaryQuery { ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
