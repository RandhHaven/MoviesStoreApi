namespace StoreMovie.Api.Domain.Entities.Catalog;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Base del catálogo: una película o una serie (TPH, discriminada por <see cref="ContentType"/>).
/// </summary>
public abstract class Content : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public ContentType ContentType { get; private set; }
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
    public Country? Country { get; set; }
    public ICollection<ContentGenre> Genres { get; set; } = new HashSet<ContentGenre>();
    public ICollection<ContentCredit> Credits { get; set; } = new HashSet<ContentCredit>();
    public ICollection<MediaAsset> MediaAssets { get; set; } = new HashSet<MediaAsset>();
}
