using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MovieCatalog.Queries;

public class GetMovieByIdQueryHandlerTests : CatalogTestBase
{
    private GetMovieByIdQueryHandler CreateHandler() =>
        new GetMovieByIdQueryHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldReturnDetailWithGenresCountryAndCreditsInOrder()
    {
        var genre = await SeedGenreAsync("Sci-Fi");
        var country = await SeedAsync(Country.Create(1, "Estados Unidos"));
        var movie = await SeedMovieAsync(published: true, genres: genre);
        var director = await SeedPersonAsync("Lana Wachowski");
        var actor = await SeedPersonAsync("Keanu Reeves");
        await SeedCreditAsync(movie.Id, director.Id, CreditRole.Director, order: 2);
        await SeedCreditAsync(movie.Id, actor.Id, CreditRole.Actor, order: 1);
        var stored = await Context.Movies.FindAsync(movie.Id);
        stored!.CountryId = country.Id;
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var dto = await CreateHandler().Handle(new GetMovieByIdQuery { Id = movie.Id }, CancellationToken.None);

        dto.Title.Should().Be("The Matrix");
        dto.ContentType.Should().Be(ContentType.Movie);
        dto.CountryDescription.Should().Be("Estados Unidos");
        dto.Genres.Select(g => g.Name).Should().Equal("Sci-Fi");
        dto.Credits.Select(c => c.PersonFullName).Should().Equal("Keanu Reeves", "Lana Wachowski");
        dto.Credits[1].Role.Should().Be(CreditRole.Director);
    }

    [Fact]
    public async Task Handle_ShouldHideUnpublishedMovie_FromAnonymous()
    {
        var movie = await SeedMovieAsync(published: false);

        Func<Task> act = () => CreateHandler().Handle(new GetMovieByIdQuery { Id = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldHideUnpublishedMovie_FromViewer()
    {
        var movie = await SeedMovieAsync(published: false);
        AsViewer();

        Func<Task> act = () => CreateHandler().Handle(new GetMovieByIdQuery { Id = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldReturnUnpublishedMovie_ToAdministrator()
    {
        var movie = await SeedMovieAsync(published: false);
        AsAdministrator();

        var dto = await CreateHandler().Handle(new GetMovieByIdQuery { Id = movie.Id }, CancellationToken.None);

        dto.Published.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyActiveTrailers_ToAnonymous()
    {
        var movie = await SeedMovieAsync(published: true);
        var active = await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Trailer, active: false);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Video);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Subtitle);

        var dto = await CreateHandler().Handle(new GetMovieByIdQuery { Id = movie.Id }, CancellationToken.None);

        dto.MediaAssets.Select(a => a.Id).Should().Equal(active.Id);
    }

    [Fact]
    public async Task Handle_ShouldReturnAllAssets_ToAdministrator()
    {
        var movie = await SeedMovieAsync(published: true);
        await SeedMediaAssetAsync(contentId: movie.Id);
        await SeedMediaAssetAsync(contentId: movie.Id, assetType: MediaAssetType.Subtitle, active: false);
        AsAdministrator();

        var dto = await CreateHandler().Handle(new GetMovieByIdQuery { Id = movie.Id }, CancellationToken.None);

        dto.MediaAssets.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenIdBelongsToASeries()
    {
        var series = await SeedSeriesAsync(published: true);
        AsAdministrator();

        Func<Task> act = () => CreateHandler().Handle(new GetMovieByIdQuery { Id = series.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
