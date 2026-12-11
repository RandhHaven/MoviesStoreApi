using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Commands;

public class UpdateGenreCommandValidatorTests : CatalogTestBase
{
    [Fact]
    public async Task Validate_ShouldPass_WhenKeepingItsOwnName()
    {
        var genre = await SeedGenreAsync("Drama");

        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = genre.Id, Name = "Drama" });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameBelongsToAnotherGenre()
    {
        await SeedGenreAsync("Drama");
        var genre = await SeedGenreAsync("Comedia");

        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = genre.Id, Name = "Drama" });

        result.Errors.Should().Contain(e => e.ErrorMessage == "A genre with the same name already exists.");
    }

    [Fact]
    public async Task Validate_ShouldPass_WhenChangingOnlyTheCaseOfItsOwnName()
    {
        var genre = await SeedGenreAsync("Drama");

        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = genre.Id, Name = "DRAMA" });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameMatchesAnotherGenreIgnoringCase()
    {
        await SeedGenreAsync("Drama");
        var genre = await SeedGenreAsync("Comedia");

        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = genre.Id, Name = "drama" });

        result.Errors.Should().Contain(e => e.ErrorMessage == "A genre with the same name already exists.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_ShouldFail_WhenNameIsEmpty(string? name)
    {
        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = Guid.NewGuid(), Name = name! });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateGenreCommand.Name));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsTooLong()
    {
        var genre = await SeedGenreAsync("Drama");

        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = genre.Id, Name = "  " + new string('x', 101) + "  " });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateGenreCommand.Name) && e.ErrorMessage == GenreNameRules.NameTooLongMessage);
    }

    [Fact]
    public async Task Validate_ShouldMeasureTheLengthWithoutSurroundingSpaces()
    {
        // 100 caracteres útiles más espacios: lo que se guarda cabe, así que no debe rechazarse por longitud.
        var genre = await SeedGenreAsync("Drama");

        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = genre.Id, Name = "  " + new string('x', 100) + "  " });

        result.IsValid.Should().BeTrue();
    }
}
