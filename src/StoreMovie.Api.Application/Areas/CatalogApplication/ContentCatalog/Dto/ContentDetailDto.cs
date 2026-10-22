using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;

/// <summary>
/// Datos comunes del detalle de una película o serie.
/// </summary>
public abstract class ContentDetailDto
{
    public Guid Id { get; set; }
    public ContentType ContentType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string? Synopsis { get; set; }
    public int ReleaseYear { get; set; }
    public AgeRating AgeRating { get; set; }
    public string? OriginalLanguage { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public bool Published { get; set; }
    public Guid? CountryId { get; set; }
    public string? CountryDescription { get; set; }
    public IList<GenreDto> Genres { get; set; } = new List<GenreDto>();
    public IList<ContentCreditDto> Credits { get; set; } = new List<ContentCreditDto>();
}
