using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;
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
    public async Task Validate_ShouldFail_WhenNameIsEmpty()
    {
        var result = await new UpdateGenreCommandValidator(Context).ValidateAsync(new UpdateGenreCommand { Id = Guid.NewGuid(), Name = "" });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateGenreCommand.Name));
    }
}
