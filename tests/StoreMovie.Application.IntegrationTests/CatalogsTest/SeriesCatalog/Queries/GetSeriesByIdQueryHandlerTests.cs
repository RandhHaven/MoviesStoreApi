using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Queries;

public class GetSeriesByIdQueryHandlerTests : CatalogTestBase
{
    private GetSeriesByIdQueryHandler CreateHandler() =>
        new GetSeriesByIdQueryHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);

    [Fact]
    public async Task Handle_ShouldReturnSeasonsAndEpisodesInOrder()
    {
        var genre = await SeedGenreAsync("Sci-Fi");
        var series = await SeedSeriesAsync(published: true, genres: genre);
        var season2 = await SeedSeasonAsync(series.Id, 2);
        var season1 = await SeedSeasonAsync(series.Id, 1);
        await SeedEpisodeAsync(season1.Id, 2);
        await SeedEpisodeAsync(season1.Id, 1);
        await SeedEpisodeAsync(season2.Id, 1);

        var dto = await CreateHandler().Handle(new GetSeriesByIdQuery { Id = series.Id }, CancellationToken.None);

        dto.ContentType.Should().Be(ContentType.Series);
        dto.Genres.Select(g => g.Name).Should().Equal("Sci-Fi");
        dto.Seasons.Select(s => s.Number).Should().Equal(1, 2);
        dto.Seasons[0].Episodes.Select(e => e.Number).Should().Equal(1, 2);
        dto.Seasons[1].Episodes.Should().ContainSingle();
    }

    [Fact]
    public async Task Handle_ShouldHideUnpublishedSeries_FromAnonymous()
    {
        var series = await SeedSeriesAsync(published: false);

        Func<Task> act = () => CreateHandler().Handle(new GetSeriesByIdQuery { Id = series.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldHideUnpublishedSeries_FromViewer()
    {
        var series = await SeedSeriesAsync(published: false);
        AsViewer();

        Func<Task> act = () => CreateHandler().Handle(new GetSeriesByIdQuery { Id = series.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldReturnCreditsInOrder()
    {
        var series = await SeedSeriesAsync(published: true);
        var creator = await SeedPersonAsync("Baran bo Odar");
        var actor = await SeedPersonAsync("Louis Hofmann");
        await SeedCreditAsync(series.Id, creator.Id, CreditRole.Director, order: 2);
        await SeedCreditAsync(series.Id, actor.Id, CreditRole.Actor, order: 1);

        var dto = await CreateHandler().Handle(new GetSeriesByIdQuery { Id = series.Id }, CancellationToken.None);

        dto.Credits.Select(c => c.PersonFullName).Should().Equal("Louis Hofmann", "Baran bo Odar");
    }

    [Fact]
    public async Task Handle_ShouldReturnUnpublishedSeries_ToAdministrator()
    {
        var series = await SeedSeriesAsync(published: false);
        AsAdministrator();

        var dto = await CreateHandler().Handle(new GetSeriesByIdQuery { Id = series.Id }, CancellationToken.None);

        dto.Id.Should().Be(series.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenIdBelongsToAMovie()
    {
        var movie = await SeedMovieAsync(published: true);

        Func<Task> act = () => CreateHandler().Handle(new GetSeriesByIdQuery { Id = movie.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
