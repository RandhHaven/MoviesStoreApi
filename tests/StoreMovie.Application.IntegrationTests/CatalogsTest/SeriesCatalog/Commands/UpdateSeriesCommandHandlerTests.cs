using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeries;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class UpdateSeriesCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldUpdateSeries_AndReturnDtoWithSeasons()
    {
        var drama = await SeedGenreAsync("Drama");
        var series = await SeedSeriesAsync(genres: drama);
        await SeedSeasonAsync(series.Id, 1);
        var command = new UpdateSeriesCommand
        {
            Id = series.Id,
            Title = "Dark (2017)",
            ReleaseYear = 2017,
            Ongoing = false,
            EndYear = 2020
        };

        var dto = await new UpdateSeriesCommandHandler(Context, Mapper).Handle(command, CancellationToken.None);

        dto.Title.Should().Be("Dark (2017)");
        dto.Ongoing.Should().BeFalse();
        dto.EndYear.Should().Be(2020);
        dto.Genres.Should().BeEmpty();
        dto.Seasons.Should().ContainSingle(s => s.Number == 1);
        var stored = await CreateContext().Series.Include(s => s.Genres).SingleAsync(s => s.Id == series.Id);
        stored.Genres.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenIdBelongsToAMovie()
    {
        var movie = await SeedMovieAsync();

        Func<Task> act = () => new UpdateSeriesCommandHandler(Context, Mapper).Handle(new UpdateSeriesCommand { Id = movie.Id, Title = "X" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
