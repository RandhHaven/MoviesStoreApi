namespace StoreMovie.Api.Domain.Entities.Consumption;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Catalog;

/// <summary>
/// Hasta dónde vio un perfil una película o un episodio. En una serie, <see cref="ContentId"/> es la serie
/// y <see cref="EpisodeId"/> el episodio; en una película, <see cref="EpisodeId"/> es null.
/// </summary>
public class WatchProgress : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public Guid ProfileId { get; set; }
    public AccountProfile Profile { get; set; } = null!;
    public Guid ContentId { get; set; }
    public Content Content { get; set; } = null!;
    public Guid? EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    public int PositionSeconds { get; set; }
    public int DurationSeconds { get; set; }

    /// <summary>
    /// Visto: la posición llegó al 90 % de la duración.
    /// </summary>
    public bool Completed { get; set; }
    public DateTime LastWatchedAt { get; set; }
}
