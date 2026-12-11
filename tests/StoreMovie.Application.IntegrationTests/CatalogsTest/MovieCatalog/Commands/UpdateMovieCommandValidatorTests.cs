using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.UpdateMovie;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MovieCatalog.Commands;

public class UpdateMovieCommandValidatorTests : CatalogTestBase
{
    private static UpdateMovieCommand ValidCommand() => new UpdateMovieCommand
    {
        Id = Guid.NewGuid(),
        Title = "The Matrix",
        ReleaseYear = 1999,
        AgeRating = AgeRating.Plus13,
        DurationMinutes = 136
    };

    [Fact]
    public async Task Validate_ShouldPass_WithValidData()
    {
        var genre = await SeedGenreAsync("Sci-Fi");
        var command = ValidCommand();
        command.GenreIds = new List<Guid> { genre.Id };

        var result = await new UpdateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenDurationIsNotPositive()
    {
        var command = ValidCommand();
        command.DurationMinutes = 0;

        var result = await new UpdateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateMovieCommand.DurationMinutes));
    }

    [Theory]
    [InlineData(2031, true)]  // Now (2026) + 5
    [InlineData(2032, false)] // Now (2026) + 6
    public async Task Validate_ShouldUseTheClockForTheMaximumReleaseYear(int year, bool expectedValid)
    {
        var command = ValidCommand();
        command.ReleaseYear = year;

        var result = await new UpdateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.IsValid.Should().Be(expectedValid);
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenresAreRepeated()
    {
        var genre = await SeedGenreAsync("Sci-Fi");
        var command = ValidCommand();
        command.GenreIds = new List<Guid> { genre.Id, genre.Id };

        var result = await new UpdateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "Genres must not be repeated.");
    }
}
