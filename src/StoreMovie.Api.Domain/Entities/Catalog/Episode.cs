namespace StoreMovie.Api.Domain.Entities.Catalog;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;

public class Episode : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public Guid SeasonId { get; set; }
    public Season Season { get; set; } = null!;
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? ThumbnailUrl { get; set; }
    public ICollection<MediaAsset> MediaAssets { get; set; } = new HashSet<MediaAsset>();
}
