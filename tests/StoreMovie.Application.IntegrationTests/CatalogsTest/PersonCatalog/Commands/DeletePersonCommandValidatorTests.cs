using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.DeletePerson;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class DeletePersonCommandValidatorTests : CatalogTestBase
{
    [Fact]
    public async Task Validate_ShouldPass_WhenPersonHasNoCredits()
    {
        var person = await SeedPersonAsync("Keanu Reeves");

        var result = await new DeletePersonCommandValidator(Context).ValidateAsync(new DeletePersonCommand { Id = person.Id });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenPersonHasCredits()
    {
        var person = await SeedPersonAsync("Keanu Reeves");
        var movie = await SeedMovieAsync();
        await SeedCreditAsync(movie.Id, person.Id);

        var result = await new DeletePersonCommandValidator(Context).ValidateAsync(new DeletePersonCommand { Id = person.Id });

        result.Errors.Should().Contain(e => e.ErrorMessage.StartsWith("The person has credits"));
    }
}
