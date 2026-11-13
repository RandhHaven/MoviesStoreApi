using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.UpdateMovie;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MovieCatalog.Commands;

public class UpdateMovieCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldUpdateFieldsAndReplaceGenres_KeepingPublishedState()
    {
        var drama = await SeedGenreAsync("Drama");
        var sciFi = await SeedGenreAsync("Sci-Fi");
        var movie = await SeedMovieAsync(published: true, genres: drama);
        var command = new UpdateMovieCommand
        {
            Id = movie.Id,
            Title = "The Matrix Reloaded",
            ReleaseYear = 2003,
            AgeRating = AgeRating.Plus16,
            DurationMinutes = 138,
            GenreIds = new List<Guid> { sciFi.Id }
        };

        var dto = await new UpdateMovieCommandHandler(Context, Mapper).Handle(command, CancellationToken.None);

        dto.Title.Should().Be("The Matrix Reloaded");
        dto.DurationMinutes.Should().Be(138);
        dto.Genres.Select(g => g.Name).Should().Equal("Sci-Fi");
        var stored = await CreateContext().Movies.Include(m => m.Genres).SingleAsync(m => m.Id == movie.Id);
        stored.ReleaseYear.Should().Be(2003);
        stored.AgeRating.Should().Be(AgeRating.Plus16);
        stored.Published.Should().BeTrue("actualizar no cambia la publicación");
        stored.Genres.Select(g => g.GenreId).Should().Equal(sciFi.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenMovieDoesNotExist()
    {
        var command = new UpdateMovieCommand { Id = Guid.NewGuid(), Title = "X", ReleaseYear = 2000, DurationMinutes = 90 };

        Func<Task> act = () => new UpdateMovieCommandHandler(Context, Mapper).Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenIdBelongsToASeries()
    {
        var series = await SeedSeriesAsync();
        var command = new UpdateMovieCommand { Id = series.Id, Title = "X", ReleaseYear = 2000, DurationMinutes = 90 };

        Func<Task> act = () => new UpdateMovieCommandHandler(Context, Mapper).Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
