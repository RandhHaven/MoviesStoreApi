using MediatR;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.CreateMediaAsset;

/// <summary>
/// Registra un archivo ya subido a Blob Storage para una película (ContentId) o un episodio (EpisodeId).
/// </summary>
[Authorize(Roles = Roles.Administrator)]
public sealed class CreateMediaAssetCommand : IRequest<Guid>
{
    public Guid? ContentId { get; set; }
    public Guid? EpisodeId { get; set; }
    public MediaAssetType AssetType { get; set; }
    public MediaQuality? Quality { get; set; }
    public string? Language { get; set; }
    public string Url { get; set; } = string.Empty;
    public int? DurationSeconds { get; set; }
    public long? SizeBytes { get; set; }
    public bool Active { get; set; } = true;
}
