using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeries;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class CreateSeriesCommandValidatorTests : CatalogTestBase
{
    private static CreateSeriesCommand Command(bool ongoing, int? endYear) => new CreateSeriesCommand
    {
        Title = "Dark",
        ReleaseYear = 2017,
        Ongoing = ongoing,
        EndYear = endYear
    };

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, 2020)]
    [InlineData(false, 2017)]
    [InlineData(false, null)]
    public async Task Validate_ShouldPass_ForConsistentDates(bool ongoing, int? endYear)
    {
        var result = await new CreateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(Command(ongoing, endYear));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenOngoingSeriesHasEndYear()
    {
        var result = await new CreateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(Command(ongoing: true, endYear: 2020));

        result.Errors.Should().Contain(e => e.ErrorMessage == "An ongoing series cannot have an end year.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenEndYearIsBeforeReleaseYear()
    {
        var result = await new CreateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(Command(ongoing: false, endYear: 2016));

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateSeriesCommand.EndYear));
    }
}
