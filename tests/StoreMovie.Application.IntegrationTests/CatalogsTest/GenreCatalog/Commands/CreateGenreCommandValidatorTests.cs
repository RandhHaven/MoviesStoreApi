using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;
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
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_ShouldFail_WhenNameIsEmpty(string name)
    {
        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = name });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateGenreCommand.Name));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsTooLong()
    {
        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = new string('x', 101) });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateGenreCommand.Name));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameAlreadyExists()
    {
        await SeedGenreAsync("Drama");

        var result = await new CreateGenreCommandValidator(Context).ValidateAsync(new CreateGenreCommand { Name = "Drama" });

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
