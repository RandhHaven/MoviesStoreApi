using AutoMapper;
using Duende.IdentityServer.EntityFramework.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.Infrastructure.Persistence;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

/// <summary>
/// Base de los tests del catálogo: un ApplicationDbContext real sobre EF InMemory (una base por test),
/// el AutoMapper real del proyecto y mocks para el usuario actual, Identity y el reloj.
/// Los mocks de DbSet no soportan consultas async (AnyAsync, ToListAsync, ProjectTo), por eso se usa InMemory.
/// InMemory no aplica unique indexes, check constraints ni cascadas de base: eso lo cubren los validadores
/// y las pruebas contra SQL Server.
/// </summary>
public abstract class CatalogTestBase : IDisposable
{
    protected static readonly DateTime Now = new DateTime(2026, 10, 24, 10, 0, 0);

    private readonly string _databaseName = $"CatalogTests-{Guid.NewGuid()}";

    protected Mock<ICurrentUserService> CurrentUserService { get; } = new Mock<ICurrentUserService>();
    protected Mock<IIdentityService> IdentityService { get; } = new Mock<IIdentityService>();
    protected Mock<IDateTime> Clock { get; } = new Mock<IDateTime>();
    protected ApplicationDbContext Context { get; }
    protected IMapper Mapper { get; }

    protected CatalogTestBase()
    {
        Clock.SetupGet(c => c.Now).Returns(Now);
        Mapper = new MapperConfiguration(config => config.AddProfile<MappingProfile>()).CreateMapper();
        Context = CreateContext();
        AsAnonymous();
    }

    /// <summary>
    /// Contexto nuevo sobre la misma base, sin entidades trackeadas (como en un request nuevo).
    /// </summary>
    protected ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(_databaseName)
            .Options;

        return new ApplicationDbContext(
            options,
            Options.Create(new OperationalStoreOptions()),
            CurrentUserService.Object,
            Mock.Of<IDomainEventService>(),
            Clock.Object);
    }

    protected void AsAnonymous()
    {
        CurrentUserService.SetupGet(c => c.UserId).Returns((string?)null);
    }

    protected void AsViewer()
    {
        AsUser("viewer-1", isAdministrator: false);
    }

    protected void AsAdministrator()
    {
        AsUser("admin-1", isAdministrator: true);
    }

    private void AsUser(string userId, bool isAdministrator)
    {
        CurrentUserService.SetupGet(c => c.UserId).Returns(userId);
        IdentityService.Setup(i => i.IsInRoleAsync(userId, Roles.Administrator)).ReturnsAsync(isAdministrator);
    }

    protected Task<Genre> SeedGenreAsync(string name, bool active = true)
    {
        return SeedAsync(new Genre { Name = name, Active = active });
    }

    protected Task<Person> SeedPersonAsync(string fullName)
    {
        return SeedAsync(new Person { FullName = fullName });
    }

    protected Task<Movie> SeedMovieAsync(string title = "The Matrix", int releaseYear = 1999, bool published = false, params Genre[] genres)
    {
        var movie = new Movie
        {
            Title = title,
            ReleaseYear = releaseYear,
            AgeRating = AgeRating.Plus13,
            DurationMinutes = 136,
            Published = published
        };

        foreach (var genre in genres)
        {
            movie.Genres.Add(new ContentGenre { GenreId = genre.Id });
        }

        return SeedAsync(movie);
    }

    protected Task<Series> SeedSeriesAsync(string title = "Dark", int releaseYear = 2017, bool published = false, params Genre[] genres)
    {
        var series = new Series
        {
            Title = title,
            ReleaseYear = releaseYear,
            AgeRating = AgeRating.Plus16,
            Ongoing = true,
            Published = published
        };

        foreach (var genre in genres)
        {
            series.Genres.Add(new ContentGenre { GenreId = genre.Id });
        }

        return SeedAsync(series);
    }

    protected Task<Season> SeedSeasonAsync(Guid seriesId, int number)
    {
        return SeedAsync(new Season { SeriesId = seriesId, Number = number });
    }

    protected Task<Episode> SeedEpisodeAsync(Guid seasonId, int number, string title = "Episode")
    {
        return SeedAsync(new Episode { SeasonId = seasonId, Number = number, Title = $"{title} {number}", DurationMinutes = 45 });
    }

    protected Task<MediaAsset> SeedMediaAssetAsync(Guid? contentId = null, Guid? episodeId = null, MediaAssetType assetType = MediaAssetType.Video, bool active = true)
    {
        return SeedAsync(new MediaAsset
        {
            ContentId = contentId,
            EpisodeId = episodeId,
            AssetType = assetType,
            Quality = assetType == MediaAssetType.Video ? MediaQuality.FullHD : null,
            Language = assetType == MediaAssetType.Video ? null : "es",
            Url = $"https://blob.example/{Guid.NewGuid()}",
            Active = active
        });
    }

    protected Task<ContentCredit> SeedCreditAsync(Guid contentId, Guid personId, CreditRole role = CreditRole.Actor, int order = 1)
    {
        return SeedAsync(new ContentCredit { ContentId = contentId, PersonId = personId, Role = role, Order = order });
    }

    /// <summary>
    /// Guarda la entidad y limpia el ChangeTracker para que el handler parta sin entidades trackeadas.
    /// </summary>
    protected async Task<T> SeedAsync<T>(T entity) where T : class
    {
        Context.Add(entity);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
        return entity;
    }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();
        Context.Dispose();
        GC.SuppressFinalize(this);
    }
}
