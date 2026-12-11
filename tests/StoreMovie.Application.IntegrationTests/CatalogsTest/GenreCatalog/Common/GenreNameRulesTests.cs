using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Common;

public class GenreNameRulesTests
{
    [Fact]
    public void IsUniqueNameViolation_ShouldRecognizeTheIndexInAnInnerException()
    {
        var exception = new DbUpdateException(
            "An error occurred while saving the entity changes. See the inner exception for details.",
            new Exception("Cannot insert duplicate key row in object 'dbo.Genres' with unique index 'IX_Genres_Name'."));

        GenreNameRules.IsUniqueNameViolation(exception).Should().BeTrue();
    }

    [Theory]
    [InlineData("The INSERT statement conflicted with the FOREIGN KEY constraint \"FK_ContentGenres_Genres_GenreId\".")]
    [InlineData("Cannot insert duplicate key row in object 'dbo.People' with unique index 'IX_People_Code'.")]
    [InlineData("String or binary data would be truncated.")]
    public void IsUniqueNameViolation_ShouldIgnoreOtherFailures(string innerMessage)
    {
        var exception = new DbUpdateException("An error occurred while saving the entity changes.", new Exception(innerMessage));

        GenreNameRules.IsUniqueNameViolation(exception).Should().BeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Drama")]
    [InlineData("   Drama   ")]
    public void HasValidLength_ShouldAcceptShortNames(string? name)
    {
        GenreNameRules.HasValidLength(name).Should().BeTrue();
    }

    [Fact]
    public void HasValidLength_ShouldMeasureWithoutSurroundingSpaces()
    {
        GenreNameRules.HasValidLength(" " + new string('x', GenreNameRules.MaxNameLength) + " ").Should().BeTrue();
        GenreNameRules.HasValidLength(new string('x', GenreNameRules.MaxNameLength + 1)).Should().BeFalse();
    }
}
