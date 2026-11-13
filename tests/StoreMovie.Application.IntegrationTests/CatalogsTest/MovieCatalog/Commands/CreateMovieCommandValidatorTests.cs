using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.CreateMovie;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MovieCatalog.Commands;

/// <summary>
/// Cubre también las reglas comunes de ContentCommandValidator (compartidas con series).
/// </summary>
public class CreateMovieCommandValidatorTests : CatalogTestBase
{
    private static CreateMovieCommand ValidCommand(params Guid[] genreIds) => new CreateMovieCommand
    {
        Title = "The Matrix",
        ReleaseYear = 1999,
        AgeRating = AgeRating.Plus13,
        DurationMinutes = 136,
        GenreIds = genreIds.ToList()
    };

    [Fact]
    public async Task Validate_ShouldPass_WithExistingActiveGenresAndCountry()
    {
        var genre = await SeedGenreAsync("Sci-Fi");
        var country = await SeedAsync(Country.Create(54, "Argentina"));
        var command = ValidCommand(genre.Id);
        command.CountryId = country.Id;

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTitleIsEmpty()
    {
        var command = ValidCommand();
        command.Title = "";

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.Title));
    }

    [Theory]
    [InlineData(1887)]
    [InlineData(3000)]
    public async Task Validate_ShouldFail_WhenReleaseYearIsOutOfRange(int year)
    {
        var command = ValidCommand();
        command.ReleaseYear = year;

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.ReleaseYear));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenDurationIsNotPositive()
    {
        var command = ValidCommand();
        command.DurationMinutes = 0;

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.DurationMinutes));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenAgeRatingIsNotDefined()
    {
        var command = ValidCommand();
        command.AgeRating = (AgeRating)99;

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.AgeRating));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenresAreRepeated()
    {
        var genre = await SeedGenreAsync("Sci-Fi");

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(ValidCommand(genre.Id, genre.Id));

        result.Errors.Should().Contain(e => e.ErrorMessage == "Genres must not be repeated.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenreDoesNotExist()
    {
        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(ValidCommand(Guid.NewGuid()));

        result.Errors.Should().Contain(e => e.ErrorMessage == "One or more genres do not exist or are inactive.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenreIsInactive()
    {
        var genre = await SeedGenreAsync("Oculto", active: false);

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(ValidCommand(genre.Id));

        result.Errors.Should().Contain(e => e.ErrorMessage == "One or more genres do not exist or are inactive.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenCountryDoesNotExist()
    {
        var command = ValidCommand();
        command.CountryId = Guid.NewGuid();

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "The country does not exist.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenUrlsAreTooLong()
    {
        var command = ValidCommand();
        command.PosterUrl = new string('x', 1001);
        command.TrailerUrl = new string('x', 1001);

        var result = await new CreateMovieCommandValidator(Context).ValidateAsync(command);

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(CreateMovieCommand.PosterUrl),
            nameof(CreateMovieCommand.TrailerUrl)
        });
    }
}
