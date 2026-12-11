using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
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

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTitleIsEmpty()
    {
        var command = ValidCommand();
        command.Title = "";

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.Title));
    }

    [Theory]
    [InlineData(1888)]
    [InlineData(2031)] // Now (2026) + 5
    public async Task Validate_ShouldPass_AtReleaseYearBoundaries(int year)
    {
        var command = ValidCommand();
        command.ReleaseYear = year;

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldReadTheClockWhenValidating_NotWhenConstructed()
    {
        var validator = new CreateMovieCommandValidator(Context, Clock.Object);
        Clock.SetupGet(c => c.Now).Returns(new DateTime(2030, 1, 1));
        var command = ValidCommand();
        command.ReleaseYear = 2035; // 2030 + 5: inválido con el reloj del constructor (2026), válido con el actual

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(1887)]
    [InlineData(2032)] // Now (2026) + 6
    public async Task Validate_ShouldFail_WhenReleaseYearIsOutOfRange(int year)
    {
        var command = ValidCommand();
        command.ReleaseYear = year;

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.ReleaseYear));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenDurationIsNotPositive()
    {
        var command = ValidCommand();
        command.DurationMinutes = 0;

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.DurationMinutes));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenAgeRatingIsNotDefined()
    {
        var command = ValidCommand();
        command.AgeRating = (AgeRating)99;

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateMovieCommand.AgeRating));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenresAreRepeated()
    {
        var genre = await SeedGenreAsync("Sci-Fi");

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(ValidCommand(genre.Id, genre.Id));

        result.Errors.Should().Contain(e => e.ErrorMessage == "Genres must not be repeated.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenreDoesNotExist()
    {
        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(ValidCommand(Guid.NewGuid()));

        result.Errors.Should().Contain(e => e.ErrorMessage == "One or more genres do not exist or are inactive.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenreIsInactive()
    {
        var genre = await SeedGenreAsync("Oculto", active: false);

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(ValidCommand(genre.Id));

        result.Errors.Should().Contain(e => e.ErrorMessage == "One or more genres do not exist or are inactive.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenCountryDoesNotExist()
    {
        var command = ValidCommand();
        command.CountryId = Guid.NewGuid();

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.ErrorMessage == "The country does not exist.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenUrlsAreTooLong()
    {
        var command = ValidCommand();
        command.PosterUrl = new string('x', 1001);
        command.TrailerUrl = new string('x', 1001);

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(CreateMovieCommand.PosterUrl),
            nameof(CreateMovieCommand.TrailerUrl)
        });
    }

    [Theory]
    [InlineData(nameof(CreateMovieCommand.PosterUrl))]
    [InlineData(nameof(CreateMovieCommand.BackdropUrl))]
    [InlineData(nameof(CreateMovieCommand.TrailerUrl))]
    public async Task Validate_ShouldFail_WhenImageOrTrailerUrlIsNotHttp(string property)
    {
        var command = ValidCommand();
        typeof(CreateMovieCommand).GetProperty(property)!.SetValue(command, "javascript:alert(1)");

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == property && e.ErrorMessage == UrlValidationExtensions.HttpUrlMessage);
    }

    [Fact]
    public async Task Validate_ShouldPass_WithHttpsUrlsOrEmptyUrls()
    {
        var command = ValidCommand();
        command.PosterUrl = "https://blob.example/poster.jpg";
        command.BackdropUrl = "";
        command.TrailerUrl = null;

        var result = await new CreateMovieCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.IsValid.Should().BeTrue();
    }
}
