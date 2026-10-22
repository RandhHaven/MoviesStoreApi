using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.Common;

/// <summary>
/// Campos comunes a los comandos de alta y modificación de películas y series.
/// </summary>
public interface IContentCommand
{
    string Title { get; }
    string? OriginalTitle { get; }
    string? Synopsis { get; }
    int ReleaseYear { get; }
    AgeRating AgeRating { get; }
    string? OriginalLanguage { get; }
    string? PosterUrl { get; }
    string? BackdropUrl { get; }
    string? TrailerUrl { get; }
    Guid? CountryId { get; }
    IList<Guid> GenreIds { get; }
}
