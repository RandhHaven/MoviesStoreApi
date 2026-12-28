using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;

public class ContentAvailabilityExtensionsTests : ConsumptionTestBase
{
    [Fact]
    public async Task GetAvailableContentAsync_ShouldReturnPublishedContentWithinTheProfileRating()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: true);

        var content = await Context.GetAvailableContentAsync(profile, movie.Id, CancellationToken.None);

        content.Id.Should().Be(movie.Id);
    }

    [Fact]
    public async Task GetAvailableContentAsync_ShouldThrowNotFoundException_WhenTheContentIsNotPublished()
    {
        var profile = await SeedProfileAsync();
        var movie = await SeedMovieAsync(published: false);

        Func<Task> act = () => Context.GetAvailableContentAsync(profile, movie.Id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetAvailableContentAsync_ShouldThrowValidationException_WhenTheRatingIsAboveTheProfile()
    {
        var profile = new AccountProfile { AccountId = ConsumerId, Name = "Kids", IsKids = true, MaxAgeRating = AgeRating.Plus7 };
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => Context.GetAvailableContentAsync(profile, movie.Id, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<ValidationException>()).Which;
        thrown.Errors.Values.SelectMany(m => m).Should().Contain(ContentAvailabilityExtensions.NotAvailableForProfileMessage);
    }
}
