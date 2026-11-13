using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeries;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class CreateSeriesCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldCreateUnpublishedSeries_WithItsGenres()
    {
        var genre = await SeedGenreAsync("Sci-Fi");
        var command = new CreateSeriesCommand
        {
            Title = "Dark",
            ReleaseYear = 2017,
            AgeRating = AgeRating.Plus16,
            Ongoing = false,
            EndYear = 2020,
            GenreIds = new List<Guid> { genre.Id }
        };

        var id = await new CreateSeriesCommandHandler(Context).Handle(command, CancellationToken.None);

        var series = await CreateContext().Series.Include(s => s.Genres).SingleAsync(s => s.Id == id);
        series.ContentType.Should().Be(ContentType.Series);
        series.Ongoing.Should().BeFalse();
        series.EndYear.Should().Be(2020);
        series.Published.Should().BeFalse("una serie se publica cuando tiene episodios");
        series.Genres.Select(g => g.GenreId).Should().Equal(genre.Id);
    }

    [Fact]
    public void Command_ShouldBeOngoingByDefault()
    {
        new CreateSeriesCommand().Ongoing.Should().BeTrue();
    }
}
