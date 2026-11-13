using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeason;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class UpdateSeasonCommandTests : CatalogTestBase
{
    [Fact]
    public async Task Handler_ShouldUpdateSeason_AndReturnItWithEpisodesInOrder()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        await SeedEpisodeAsync(season.Id, 2);
        await SeedEpisodeAsync(season.Id, 1);

        var dto = await new UpdateSeasonCommandHandler(Context, Mapper).Handle(new UpdateSeasonCommand { Id = season.Id, Number = 3, Title = "Ciclos" }, CancellationToken.None);

        dto.Number.Should().Be(3);
        dto.Title.Should().Be("Ciclos");
        dto.Episodes.Select(e => e.Number).Should().Equal(1, 2);
    }

    [Fact]
    public async Task Handler_ShouldThrowNotFoundException_WhenSeasonDoesNotExist()
    {
        Func<Task> act = () => new UpdateSeasonCommandHandler(Context, Mapper).Handle(new UpdateSeasonCommand { Id = Guid.NewGuid(), Number = 1 }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Validator_ShouldPass_WhenKeepingItsOwnNumber()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);

        var result = await new UpdateSeasonCommandValidator(Context).ValidateAsync(new UpdateSeasonCommand { Id = season.Id, Number = 1 });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenNumberBelongsToAnotherSeasonOfTheSeries()
    {
        var series = await SeedSeriesAsync();
        await SeedSeasonAsync(series.Id, 1);
        var season = await SeedSeasonAsync(series.Id, 2);

        var result = await new UpdateSeasonCommandValidator(Context).ValidateAsync(new UpdateSeasonCommand { Id = season.Id, Number = 1 });

        result.Errors.Should().Contain(e => e.ErrorMessage == "The series already has a season with this number.");
    }

    [Fact]
    public async Task Validator_ShouldPass_WhenNumberIsUsedOnlyByAnotherSeries()
    {
        var other = await SeedSeriesAsync("Other");
        await SeedSeasonAsync(other.Id, 1);
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 2);

        var result = await new UpdateSeasonCommandValidator(Context).ValidateAsync(new UpdateSeasonCommand { Id = season.Id, Number = 1 });

        result.IsValid.Should().BeTrue();
    }
}
