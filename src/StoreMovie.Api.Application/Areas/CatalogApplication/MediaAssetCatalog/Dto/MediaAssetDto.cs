using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;

public sealed class MediaAssetDto : IMapFrom<MediaAsset>
{
    public Guid Id { get; set; }
    public Guid? ContentId { get; set; }
    public Guid? EpisodeId { get; set; }
    public MediaAssetType AssetType { get; set; }
    public MediaQuality? Quality { get; set; }
    public string? Language { get; set; }
    public string Url { get; set; } = string.Empty;
    public int? DurationSeconds { get; set; }
    public long? SizeBytes { get; set; }
    public bool Active { get; set; }
}
