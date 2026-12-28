namespace StoreMovie.Api.Domain.Entities.Consumption;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Perfil de una cuenta. La lista, el progreso y las valoraciones son de cada perfil.
/// </summary>
public class AccountProfile : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }

    /// <summary>
    /// Id de la cuenta de Identity (texto, no Guid).
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// Un perfil infantil no puede superar <see cref="AgeRating.Plus7"/>.
    /// </summary>
    public bool IsKids { get; set; }
    public AgeRating MaxAgeRating { get; set; } = AgeRating.Plus18;

    /// <summary>
    /// Idioma preferido de audio y subtítulos.
    /// </summary>
    public string? Language { get; set; }
    public ICollection<WatchlistItem> Watchlist { get; set; } = new HashSet<WatchlistItem>();
    public ICollection<WatchProgress> WatchProgresses { get; set; } = new HashSet<WatchProgress>();
    public ICollection<ContentRating> Ratings { get; set; } = new HashSet<ContentRating>();
}
