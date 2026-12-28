namespace StoreMovie.Api.Domain.Entities.Consumption;

using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Catalog;

/// <summary>
/// Contenido que un perfil agregó a Mi lista. <see cref="AuditableEntity.DateCreated"/> es la fecha de agregado.
/// </summary>
public class WatchlistItem : AuditableEntity
{
    public Guid ProfileId { get; set; }
    public AccountProfile Profile { get; set; } = null!;
    public Guid ContentId { get; set; }
    public Content Content { get; set; } = null!;
}
