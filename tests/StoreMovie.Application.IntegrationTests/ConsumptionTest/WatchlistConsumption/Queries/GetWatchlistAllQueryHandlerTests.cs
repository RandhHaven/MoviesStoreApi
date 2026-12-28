using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Queries.GetAll;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchlistConsumption.Queries;

public class GetWatchlistAllQueryHandlerTests : ConsumptionTestBase
{
    private GetWatchlistAllQueryHandler Handler => new GetWatchlistAllQueryHandler(Context, Mapper, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldReturnTheProfileWatchlist_LastAddedFirst()
    {
        var profile = await SeedProfileAsync();
        var other = await SeedProfileAsync(name: "Kids");
        var movie = await SeedMovieAsync(published: true);
        var series = await SeedSeriesAsync(published: true);
        Clock.SetupGet(c => c.Now).Returns(Now);
        await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = movie.Id });
        Clock.SetupGet(c => c.Now).Returns(Now.AddMinutes(1));
        await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = series.Id });
        await SeedAsync(new WatchlistItem { ProfileId = other.Id, ContentId = movie.Id });

        var result = await Handler.Handle(new GetWatchlistAllQuery { ProfileId = profile.Id }, CancellationToken.None);

        result.List.Select(c => c.Id).Should().Equal(series.Id, movie.Id);
    }

    [Fact]
    public async Task Handle_ShouldHideContentThatIsNoLongerAvailable_WithoutRemovingIt()
    {
        var profile = await SeedAsync(new AccountProfile { AccountId = ConsumerId, Name = "Teen", MaxAgeRating = AgeRating.Plus13 });
        var visible = await SeedMovieAsync("Visible", published: true);
        var unpublished = await SeedMovieAsync("Unpublished", published: false);
        var adult = await SeedAsync(new StoreMovie.Api.Domain.Entities.Catalog.Movie
        {
            Title = "Adult",
            ReleaseYear = 2020,
            AgeRating = AgeRating.Plus18,
            DurationMinutes = 100,
            Published = true
        });
        foreach (var contentId in new[] { visible.Id, unpublished.Id, adult.Id })
        {
            await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = contentId });
        }

        var result = await Handler.Handle(new GetWatchlistAllQuery { ProfileId = profile.Id }, CancellationToken.None);

        result.List.Select(c => c.Id).Should().Equal(visible.Id);
        CreateContext().WatchlistItems.Count().Should().Be(3);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);

        Func<Task> act = () => Handler.Handle(new GetWatchlistAllQuery { ProfileId = profile.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
