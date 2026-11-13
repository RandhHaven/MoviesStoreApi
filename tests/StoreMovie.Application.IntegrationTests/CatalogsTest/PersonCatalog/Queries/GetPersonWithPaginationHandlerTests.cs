using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetAllPagination;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Queries;

public class GetPersonWithPaginationHandlerTests : CatalogTestBase
{
    private async Task SeedPeopleAsync()
    {
        await SeedPersonAsync("Lana Wachowski");
        await SeedPersonAsync("Keanu Reeves");
        await SeedPersonAsync("Carrie-Anne Moss");
        await SeedPersonAsync("Lilly Wachowski");
    }

    [Fact]
    public async Task Handle_ShouldReturnPeopleSortedByName_WithPaginationData()
    {
        await SeedPeopleAsync();
        var handler = new GetPersonWithPaginationHandler(Context, Mapper);

        var page = await handler.Handle(new GetPersonWithPagination { PageNumber = 1, PageSize = 3 }, CancellationToken.None);

        page.Items.Select(p => p.FullName).Should().Equal("Carrie-Anne Moss", "Keanu Reeves", "Lana Wachowski");
        page.TotalCount.Should().Be(4);
        page.TotalPages.Should().Be(2);
        page.HasNextPage.Should().BeTrue();
        page.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldReturnSecondPage()
    {
        await SeedPeopleAsync();
        var handler = new GetPersonWithPaginationHandler(Context, Mapper);

        var page = await handler.Handle(new GetPersonWithPagination { PageNumber = 2, PageSize = 3 }, CancellationToken.None);

        page.Items.Select(p => p.FullName).Should().Equal("Lilly Wachowski");
        page.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldFilterBySearch()
    {
        await SeedPeopleAsync();
        var handler = new GetPersonWithPaginationHandler(Context, Mapper);

        var page = await handler.Handle(new GetPersonWithPagination { Search = "Wachowski" }, CancellationToken.None);

        page.Items.Select(p => p.FullName).Should().Equal("Lana Wachowski", "Lilly Wachowski");
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyPage_WhenNothingMatches()
    {
        await SeedPeopleAsync();
        var handler = new GetPersonWithPaginationHandler(Context, Mapper);

        var page = await handler.Handle(new GetPersonWithPagination { Search = "Nadie" }, CancellationToken.None);

        page.Items.Should().BeEmpty();
        page.TotalCount.Should().Be(0);
    }
}
