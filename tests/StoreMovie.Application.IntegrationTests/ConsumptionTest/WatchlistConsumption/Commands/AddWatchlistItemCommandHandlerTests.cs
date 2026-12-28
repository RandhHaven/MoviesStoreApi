using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.AddWatchlistItem;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchlistConsumption.Commands;

public class AddWatchlistItemCommandHandlerTests : ConsumptionTestBase
{
    private AddWatchlistItemCommandHandler Handler => new AddWatchlistItemCommandHandler(Context, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldAddTheContentToTheProfileWatchlist()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);

        var id = await Handler.Handle(new AddWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        id.Should().Be(movie.Id);
        var item = await CreateContext().WatchlistItems.SingleAsync();
        item.ProfileId.Should().Be(profile.Id);
        item.ContentId.Should().Be(movie.Id);
        item.DateCreated.Should().Be(Now);
    }

    [Fact]
    public async Task Handle_ShouldDoNothing_WhenTheContentIsAlreadyInTheWatchlist()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);
        await SeedAsync(new WatchlistItem { ProfileId = profile.Id, ContentId = movie.Id });

        await Handler.Handle(new AddWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        (await CreateContext().WatchlistItems.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId);
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new AddWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        (await CreateContext().WatchlistItems.AnyAsync()).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheContentIsNotPublished()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: false);

        Func<Task> act = () => Handler.Handle(new AddWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenTheContentIsAboveTheProfileRating()
    {
        var profile = await SeedAsync(new AccountProfile { AccountId = ConsumerId, Name = "Kids", IsKids = true, MaxAgeRating = AgeRating.Plus7 });
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Handler.Handle(new AddWatchlistItemCommand { ProfileId = profile.Id, ContentId = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        (await CreateContext().WatchlistItems.AnyAsync()).Should().BeFalse();
    }
}
