using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeries;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

/// <summary>
/// Mismos casos que CreateSeriesCommandValidatorTests: las reglas EndYear/Ongoing están duplicadas en ambos
/// validadores y estos tests detectan si las copias se desincronizan.
/// </summary>
public class UpdateSeriesCommandValidatorTests : CatalogTestBase
{
    private static UpdateSeriesCommand Command(bool ongoing, int? endYear) => new UpdateSeriesCommand
    {
        Id = Guid.NewGuid(),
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
        var result = await new UpdateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(Command(ongoing, endYear));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenOngoingSeriesHasEndYear()
    {
        var result = await new UpdateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(Command(ongoing: true, endYear: 2020));

        result.Errors.Should().Contain(e => e.ErrorMessage == "An ongoing series cannot have an end year.");
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenEndYearIsBeforeReleaseYear()
    {
        var result = await new UpdateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(Command(ongoing: false, endYear: 2016));

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateSeriesCommand.EndYear));
    }

    [Fact]
    public async Task Validate_ShouldApplySharedContentRules()
    {
        var command = Command(ongoing: true, endYear: null);
        command.Title = "";
        command.GenreIds = new List<Guid> { Guid.NewGuid() };

        var result = await new UpdateSeriesCommandValidator(Context, Clock.Object).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateSeriesCommand.Title));
        result.Errors.Should().Contain(e => e.ErrorMessage == "One or more genres do not exist or are inactive.");
    }
}
