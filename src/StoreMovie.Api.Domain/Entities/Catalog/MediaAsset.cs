namespace StoreMovie.Api.Domain.Entities.Catalog;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Archivo reproducible (video, tráiler, subtítulo, pista de audio) en Blob Storage.
/// Pertenece a una película (<see cref="ContentId"/>) o a un episodio (<see cref="EpisodeId"/>), nunca a ambos.
/// </summary>
public class MediaAsset : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public Guid? ContentId { get; set; }
    public Content? Content { get; set; }
    public Guid? EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    public MediaAssetType AssetType { get; set; }
    public MediaQuality? Quality { get; set; }
    public string? Language { get; set; }
    public string Url { get; set; } = string.Empty;
    public int? DurationSeconds { get; set; }
    public long? SizeBytes { get; set; }
    public bool Active { get; set; }
}
