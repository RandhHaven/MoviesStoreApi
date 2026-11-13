using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.ContentCatalog.Queries;

public class GetContentWithPaginationHandlerTests : CatalogTestBase
{
    private GetContentWithPaginationHandler CreateHandler() =>
        new GetContentWithPaginationHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);

    /// <summary>
    /// The Matrix (1999, publicada, Sci-Fi), Dark (2017, publicada, Sci-Fi + Drama),
    /// Relatos salvajes (2014, sin publicar, Drama).
    /// </summary>
    private async Task<(Guid SciFiId, Guid DramaId)> SeedCatalogAsync()
    {
        var sciFi = await SeedGenreAsync("Sci-Fi");
        var drama = await SeedGenreAsync("Drama");
        await SeedMovieAsync("The Matrix", 1999, published: true, sciFi);
        await SeedSeriesAsync("Dark", 2017, published: true, sciFi, drama);
        await SeedMovieAsync("Relatos salvajes", 2014, published: false, drama);
        return (sciFi.Id, drama.Id);
    }

    [Fact]
    public async Task Handle_ShouldReturnOnlyPublishedContent_ToAnonymous()
    {
        await SeedCatalogAsync();

        var page = await CreateHandler().Handle(new GetContentWithPagination(), CancellationToken.None);

        page.Items.Select(c => c.Title).Should().Equal("Dark", "The Matrix");
    }

    [Fact]
    public async Task Handle_ShouldIgnoreUnpublishedFilter_ForViewer()
    {
        await SeedCatalogAsync();
        AsViewer();

        var page = await CreateHandler().Handle(new GetContentWithPagination { Published = false }, CancellationToken.None);

        page.Items.Should().BeEmpty("un usuario sin rol nunca ve contenido sin publicar");
    }

    [Fact]
    public async Task Handle_ShouldReturnEverythingSortedByYearDescending_ToAdministrator()
    {
        await SeedCatalogAsync();
        AsAdministrator();

        var page = await CreateHandler().Handle(new GetContentWithPagination(), CancellationToken.None);

        page.Items.Select(c => c.Title).Should().Equal("Dark", "Relatos salvajes", "The Matrix");
        page.TotalCount.Should().Be(3);
    }

    [Fact]
    public async Task Handle_ShouldFilterByPublished_ForAdministrator()
    {
        await SeedCatalogAsync();
        AsAdministrator();

        var page = await CreateHandler().Handle(new GetContentWithPagination { Published = false }, CancellationToken.None);

        page.Items.Select(c => c.Title).Should().Equal("Relatos salvajes");
    }

    [Theory]
    [InlineData(ContentType.Movie, "The Matrix")]
    [InlineData(ContentType.Series, "Dark")]
    public async Task Handle_ShouldFilterByContentType(ContentType contentType, string expectedTitle)
    {
        await SeedCatalogAsync();

        var page = await CreateHandler().Handle(new GetContentWithPagination { ContentType = contentType }, CancellationToken.None);

        page.Items.Select(c => c.Title).Should().Equal(expectedTitle);
        page.Items.Should().OnlyContain(c => c.ContentType == contentType);
    }

    [Fact]
    public async Task Handle_ShouldFilterByGenre()
    {
        var (_, dramaId) = await SeedCatalogAsync();

        var page = await CreateHandler().Handle(new GetContentWithPagination { GenreId = dramaId }, CancellationToken.None);

        page.Items.Select(c => c.Title).Should().Equal("Dark");
    }

    [Fact]
    public async Task Handle_ShouldSearchInTitleAndOriginalTitle()
    {
        await SeedCatalogAsync();
        var movie = await SeedMovieAsync("Relatos", 2015, published: true);
        var stored = await Context.Movies.FindAsync(movie.Id);
        stored!.OriginalTitle = "Wild Tales";
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var byTitle = await CreateHandler().Handle(new GetContentWithPagination { Search = "Matrix" }, CancellationToken.None);
        var byOriginalTitle = await CreateHandler().Handle(new GetContentWithPagination { Search = "Wild" }, CancellationToken.None);

        byTitle.Items.Select(c => c.Title).Should().Equal("The Matrix");
        byOriginalTitle.Items.Select(c => c.Title).Should().Equal("Relatos");
    }

    [Fact]
    public async Task Handle_ShouldMapGenreNamesInSummary()
    {
        await SeedCatalogAsync();

        var page = await CreateHandler().Handle(new GetContentWithPagination { ContentType = ContentType.Series }, CancellationToken.None);

        page.Items.Single().Genres.Should().BeEquivalentTo("Sci-Fi", "Drama");
    }

    [Fact]
    public async Task Handle_ShouldPaginate()
    {
        await SeedCatalogAsync();
        AsAdministrator();

        var page = await CreateHandler().Handle(new GetContentWithPagination { PageNumber = 2, PageSize = 2 }, CancellationToken.None);

        page.Items.Select(c => c.Title).Should().Equal("The Matrix");
        page.TotalPages.Should().Be(2);
        page.HasPreviousPage.Should().BeTrue();
        page.HasNextPage.Should().BeFalse();
    }
}
