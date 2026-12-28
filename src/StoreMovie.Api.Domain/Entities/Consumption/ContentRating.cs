namespace StoreMovie.Api.Domain.Entities.Consumption;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Catalog;

/// <summary>
/// Valoración de un perfil sobre una película o una serie: una por perfil y contenido.
/// </summary>
public class ContentRating : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }
    public Guid ProfileId { get; set; }
    public AccountProfile Profile { get; set; } = null!;
    public Guid ContentId { get; set; }
    public Content Content { get; set; } = null!;

    /// <summary>
    /// Puntaje de 1 a 5.
    /// </summary>
    public int Score { get; set; }
    public string? Review { get; set; }
}
