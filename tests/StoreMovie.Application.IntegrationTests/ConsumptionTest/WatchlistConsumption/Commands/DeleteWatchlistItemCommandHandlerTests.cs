using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.DeleteWatchlistItem;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchlistConsumption.Commands;

public class DeleteWatchlistItemCommandHandlerTests : ConsumptionTestBase
{
    private DeleteWatchlistItemCommandHandler Handler => new DeleteWatchlistItemCommandHandler(Context, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldRemoveTheContent_KeepingTheRestOfTheWatchlist()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        var series = await SeedSeriesAsync(published: true);
        await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = movie.Id });
        await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = series.Id });

        await Handler.Handle(new DeleteWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        (await CreateContext().WatchlistItems.Select(w => w.ContentId).ToListAsync()).Should().Equal(series.Id);
    }

    [Fact]
    public async Task Handle_ShouldDoNothing_WhenTheContentIsNotInTheWatchlist()
    {
        var profile = await SeedProfileAsync();

        var id = Guid.NewGuid();
        var result = await Handler.Handle(new DeleteWatchlistItemCommand { ProfileId = profile.Id, ContentId = id }, CancellationToken.None);

        result.Should().Be(id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_AndKeepTheItem_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = movie.Id });

        Func<Task> act = () => Handler.Handle(new DeleteWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        (await CreateContext().WatchlistItems.AnyAsync()).Should().BeTrue();
    }
}
