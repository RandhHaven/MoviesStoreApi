using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Queries.GetAll;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Queries;

public class GetGenreAllQueryHandlerTests : CatalogTestBase
{
    private GetGenreAllQueryHandler CreateHandler() =>
        new GetGenreAllQueryHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);

    private async Task SeedGenresAsync()
    {
        await SeedGenreAsync("Terror");
        await SeedGenreAsync("Accion");
        await SeedGenreAsync("Oculto", active: false);
    }

    [Fact]
    public async Task Handle_ShouldReturnAllGenresSortedByName_ForAdministrator()
    {
        await SeedGenresAsync();
        AsAdministrator();

        var result = await CreateHandler().Handle(new GetGenreAllQuery(), CancellationToken.None);

        result.List.Select(g => g.Name).Should().ContainInOrder("Accion", "Oculto", "Terror").And.HaveCount(3);
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyActiveGenres_ForAdministratorAskingOnlyActive()
    {
        await SeedGenresAsync();
        AsAdministrator();

        var result = await CreateHandler().Handle(new GetGenreAllQuery { OnlyActive = true }, CancellationToken.None);

        result.List.Select(g => g.Name).Should().Equal("Accion", "Terror");
    }

    [Fact]
    public async Task Handle_ShouldHideInactiveGenres_ForAnonymous()
    {
        await SeedGenresAsync();

        var result = await CreateHandler().Handle(new GetGenreAllQuery { OnlyActive = false }, CancellationToken.None);

        result.List.Select(g => g.Name).Should().Equal("Accion", "Terror");
    }

    [Fact]
    public async Task Handle_ShouldHideInactiveGenres_ForViewer()
    {
        await SeedGenresAsync();
        AsViewer();

        var result = await CreateHandler().Handle(new GetGenreAllQuery(), CancellationToken.None);

        result.List.Should().OnlyContain(g => g.Active);
    }
}
