using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.CreateMovie;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MovieCatalog.Commands;

public class CreateMovieCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldCreateUnpublishedMovie_WithItsGenres()
    {
        var drama = await SeedGenreAsync("Drama");
        var sciFi = await SeedGenreAsync("Sci-Fi");
        var command = new CreateMovieCommand
        {
            Title = "The Matrix",
            ReleaseYear = 1999,
            AgeRating = AgeRating.Plus13,
            DurationMinutes = 136,
            GenreIds = new List<Guid> { drama.Id, sciFi.Id }
        };

        var id = await new CreateMovieCommandHandler(Context).Handle(command, CancellationToken.None);

        var movie = await CreateContext().Movies.Include(m => m.Genres).SingleAsync(m => m.Id == id);
        movie.Title.Should().Be("The Matrix");
        movie.ContentType.Should().Be(ContentType.Movie);
        movie.DurationMinutes.Should().Be(136);
        movie.Published.Should().BeFalse("una película se publica cuando tiene su video");
        movie.Genres.Select(g => g.GenreId).Should().BeEquivalentTo(new[] { drama.Id, sciFi.Id });
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenContextIsNull()
    {
        Action act = () => new CreateMovieCommandHandler(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
