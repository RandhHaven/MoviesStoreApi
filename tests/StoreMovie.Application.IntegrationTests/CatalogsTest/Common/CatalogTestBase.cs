using AutoMapper;
using Duende.IdentityServer.EntityFramework.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.Infrastructure.Persistence;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

/// <summary>
/// Base de los tests del catálogo: un ApplicationDbContext real sobre EF InMemory (una base por test),
/// el AutoMapper real del proyecto y mocks para el usuario actual, Identity y el reloj.
/// Los mocks de DbSet no soportan consultas async (AnyAsync, ToListAsync, ProjectTo), por eso se usa InMemory.
/// Límites de InMemory frente a SQL Server, que estos tests NO cubren:
/// - No aplica unique indexes, check constraints ni borrados en cascada de la base. La unicidad la prueban
///   los validadores; las cascadas (Content → Seasons → Episodes) y el ClientCascade de MediaAsset solo se
///   verificaron a mano contra SQL Server, no hay tests automáticos.
/// - Compara textos distinguiendo mayúsculas (== y Contains), mientras SQL Server con collation CI no.
///   Por eso los validadores de unicidad normalizan con ToLower, y las búsquedas usan textos exactos.
/// - La conversión de la violación de IX_Genres_Name en error de validación se prueba simulando la excepción
///   que produce SQL Server; ni esa conversión ni la consulta Trim/ToLower traducida a SQL se ejecutan
///   contra el índice real.
/// </summary>
public abstract class CatalogTestBase : IDisposable
{
    protected static readonly DateTime Now = new DateTime(2026, 10, 24, 10, 0, 0);

    private readonly string _databaseName = $"CatalogTests-{Guid.NewGuid()}";
    private readonly List<ApplicationDbContext> _contexts = new List<ApplicationDbContext>();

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

        var context = new ApplicationDbContext(
            options,
            Options.Create(new OperationalStoreOptions()),
            CurrentUserService.Object,
            Mock.Of<IDomainEventService>(),
            Clock.Object);

        _contexts.Add(context);
        return context;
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

    protected Task<AccountProfile> SeedProfileAsync(string accountId = "consumer-1", string name = "Main")
    {
        return SeedAsync(new AccountProfile { AccountId = accountId, Name = name });
    }

    /// <summary>
    /// Progreso de un perfil: de la película si <paramref name="episodeId"/> es null; si no, del episodio de la serie.
    /// </summary>
    protected Task<WatchProgress> SeedWatchProgressAsync(Guid profileId, Guid contentId, Guid? episodeId = null)
    {
        return SeedAsync(new WatchProgress
        {
            ProfileId = profileId,
            ContentId = contentId,
            EpisodeId = episodeId,
            PositionSeconds = 600,
            DurationSeconds = 2700,
            LastWatchedAt = Now
        });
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

    /// <summary>
    /// Excepción con la forma que produce EF Core sobre SQL Server al violar el índice único de nombres de género.
    /// </summary>
    protected static DbUpdateException GenreNameUniqueIndexViolation() => new DbUpdateException(
        "An error occurred while saving the entity changes. See the inner exception for details.",
        new Exception($"Cannot insert duplicate key row in object 'dbo.Genres' with unique index '{GenreNameRules.UniqueIndexName}'. The duplicate key value is (drama)."));

    /// <summary>
    /// Contexto que lee los géneros reales de la base InMemory pero cuyo guardado falla con la excepción indicada,
    /// para simular un error de la base entre la validación y el guardado.
    /// </summary>
    protected Mock<IApplicationDbContext> ContextWhoseSaveFails(DbUpdateException failure)
    {
        var context = new Mock<IApplicationDbContext>();
        context.SetupGet(c => c.Genres).Returns(Context.Genres);
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(failure);
        return context;
    }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();

        foreach (var context in _contexts)
        {
            context.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}
