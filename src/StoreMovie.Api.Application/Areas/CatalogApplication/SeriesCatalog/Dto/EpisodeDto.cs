using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;

public sealed class EpisodeDto : IMapFrom<Episode>
{
    public Guid Id { get; set; }
    public Guid SeasonId { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? ThumbnailUrl { get; set; }
}
