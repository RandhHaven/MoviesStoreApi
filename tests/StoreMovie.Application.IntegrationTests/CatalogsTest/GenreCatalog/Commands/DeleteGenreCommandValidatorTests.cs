using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.DeleteGenre;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Commands;

public class DeleteGenreCommandValidatorTests : CatalogTestBase
{
    [Fact]
    public async Task Validate_ShouldPass_WhenGenreIsNotInUse()
    {
        var genre = await SeedGenreAsync("Drama");

        var result = await new DeleteGenreCommandValidator(Context).ValidateAsync(new DeleteGenreCommand { Id = genre.Id });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenGenreIsAssignedToContent()
    {
        var genre = await SeedGenreAsync("Drama");
        await SeedMovieAsync(genres: genre);

        var result = await new DeleteGenreCommandValidator(Context).ValidateAsync(new DeleteGenreCommand { Id = genre.Id });

        result.Errors.Should().Contain(e => e.ErrorMessage.StartsWith("The genre is assigned to one or more contents"));
    }
}
