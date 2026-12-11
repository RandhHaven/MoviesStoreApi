using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Commands;

public class CreateGenreCommandValidatorTests : CatalogTestBase
{
    [Fact]
    public async Task Validate_ShouldPass_WhenNameIsNewAndValid()
    {
        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = "Drama" });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_ShouldFail_WhenNameIsEmpty(string? name)
    {
        // Con null, la regla de unicidad no debe lanzar: el error se informa como validación (400), no como 500.
        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = name! });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateGenreCommand.Name));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsTooLong()
    {
        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = "  " + new string('x', 101) + "  " });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateGenreCommand.Name) && e.ErrorMessage == GenreNameRules.NameTooLongMessage);
    }

    [Fact]
    public async Task Validate_ShouldMeasureTheLengthWithoutSurroundingSpaces()
    {
        // 100 caracteres útiles más espacios: lo que se guarda cabe, así que no debe rechazarse por longitud.
        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = "  " + new string('x', 100) + "  " });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameAlreadyExists()
    {
        await SeedGenreAsync("Drama");

        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = "Drama" });

        result.Errors.Should().Contain(e => e.ErrorMessage == "A genre with the same name already exists.");
    }

    [Theory]
    [InlineData("drama")]
    [InlineData("DRAMA")]
    [InlineData(" Drama")]
    [InlineData("Drama ")]
    public async Task Validate_ShouldFail_WhenNameDiffersOnlyInCase(string name)
    {
        // En SQL Server (collation CI) el índice único rechazaría el duplicado; el validador debe anticiparlo.
        await SeedGenreAsync("Drama");

        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = name });

        result.Errors.Should().Contain(e => e.ErrorMessage == "A genre with the same name already exists.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenDescriptionIsTooLong()
    {
        var command = new CreateGenreCommand { Name = "Drama", Description = new string('x', 501) };

        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateGenreCommand.Description));
    }
}
