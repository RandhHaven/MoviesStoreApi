namespace StoreMovie.Api.Domain.Entities.Catalog;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;

public class Season : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public Guid SeriesId { get; set; }
    public Series Series { get; set; } = null!;
    public int Number { get; set; }
    public string? Title { get; set; }
    public string? Synopsis { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public ICollection<Episode> Episodes { get; set; } = new HashSet<Episode>();
}
