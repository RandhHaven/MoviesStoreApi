using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeason;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class CreateSeasonCommandTests : CatalogTestBase
{
    [Fact]
    public async Task Handler_ShouldCreateSeason()
    {
        var series = await SeedSeriesAsync();

        var id = await new CreateSeasonCommandHandler(Context).Handle(new CreateSeasonCommand { SeriesId = series.Id, Number = 1, Title = "Origen" }, CancellationToken.None);

        var season = await CreateContext().Seasons.SingleAsync(s => s.Id == id);
        season.SeriesId.Should().Be(series.Id);
        season.Number.Should().Be(1);
        season.Title.Should().Be("Origen");
    }

    [Fact]
    public async Task Validator_ShouldPass_ForNewNumber()
    {
        var series = await SeedSeriesAsync();
        await SeedSeasonAsync(series.Id, 1);

        var result = await new CreateSeasonCommandValidator(Context).ValidateAsync(new CreateSeasonCommand { SeriesId = series.Id, Number = 2 });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldPass_WhenSameNumberBelongsToAnotherSeries()
    {
        var other = await SeedSeriesAsync("Other");
        await SeedSeasonAsync(other.Id, 1);
        var series = await SeedSeriesAsync();

        var result = await new CreateSeasonCommandValidator(Context).ValidateAsync(new CreateSeasonCommand { SeriesId = series.Id, Number = 1 });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenNumberIsRepeatedInTheSeries()
    {
        var series = await SeedSeriesAsync();
        await SeedSeasonAsync(series.Id, 1);

        var result = await new CreateSeasonCommandValidator(Context).ValidateAsync(new CreateSeasonCommand { SeriesId = series.Id, Number = 1 });

        result.Errors.Should().Contain(e => e.ErrorMessage == "The series already has a season with this number.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenSeriesDoesNotExist()
    {
        var result = await new CreateSeasonCommandValidator(Context).ValidateAsync(new CreateSeasonCommand { SeriesId = Guid.NewGuid(), Number = 1 });

        result.Errors.Should().Contain(e => e.ErrorMessage == "The series does not exist.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenIdBelongsToAMovie()
    {
        var movie = await SeedMovieAsync();

        var result = await new CreateSeasonCommandValidator(Context).ValidateAsync(new CreateSeasonCommand { SeriesId = movie.Id, Number = 1 });

        result.Errors.Should().Contain(e => e.ErrorMessage == "The series does not exist.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenNumberIsNotPositive()
    {
        var series = await SeedSeriesAsync();

        var result = await new CreateSeasonCommandValidator(Context).ValidateAsync(new CreateSeasonCommand { SeriesId = series.Id, Number = 0 });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateSeasonCommand.Number));
    }
}
