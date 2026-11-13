using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.UpdateMovie;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

public class ContentCommandExtensionsTests
{
    [Fact]
    public void ApplyTo_ShouldCopyCommonFields()
    {
        var countryId = Guid.NewGuid();
        var command = new UpdateMovieCommand
        {
            Title = "Relatos salvajes",
            OriginalTitle = "Wild Tales",
            Synopsis = "Seis relatos.",
            ReleaseYear = 2014,
            AgeRating = AgeRating.Plus16,
            OriginalLanguage = "es",
            PosterUrl = "https://blob.example/poster.jpg",
            BackdropUrl = "https://blob.example/backdrop.jpg",
            TrailerUrl = "https://blob.example/trailer.mp4",
            CountryId = countryId
        };
        var movie = new Movie();

        command.ApplyTo(movie);

        movie.Title.Should().Be("Relatos salvajes");
        movie.OriginalTitle.Should().Be("Wild Tales");
        movie.Synopsis.Should().Be("Seis relatos.");
        movie.ReleaseYear.Should().Be(2014);
        movie.AgeRating.Should().Be(AgeRating.Plus16);
        movie.OriginalLanguage.Should().Be("es");
        movie.PosterUrl.Should().Be("https://blob.example/poster.jpg");
        movie.BackdropUrl.Should().Be("https://blob.example/backdrop.jpg");
        movie.TrailerUrl.Should().Be("https://blob.example/trailer.mp4");
        movie.CountryId.Should().Be(countryId);
    }

    [Fact]
    public void ApplyTo_ShouldAddRemoveAndKeepGenres()
    {
        var kept = Guid.NewGuid();
        var removed = Guid.NewGuid();
        var added = Guid.NewGuid();
        var movie = new Movie();
        var keptLink = new ContentGenre { GenreId = kept };
        movie.Genres.Add(keptLink);
        movie.Genres.Add(new ContentGenre { GenreId = removed });

        new UpdateMovieCommand { GenreIds = new List<Guid> { kept, added, added } }.ApplyTo(movie);

        movie.Genres.Select(g => g.GenreId).Should().BeEquivalentTo(new[] { kept, added });
        movie.Genres.Should().Contain(keptLink, "el vínculo existente se conserva en lugar de recrearse");
    }

    [Fact]
    public void ApplyTo_ShouldClearGenres_WhenCommandHasNone()
    {
        var movie = new Movie();
        movie.Genres.Add(new ContentGenre { GenreId = Guid.NewGuid() });

        new UpdateMovieCommand().ApplyTo(movie);

        movie.Genres.Should().BeEmpty();
    }
}
