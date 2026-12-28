namespace StoreMovie.Api.Domain.Entities.Commerce;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Suscripción de una cuenta a un plan. Está vigente mientras hoy no supere <see cref="CurrentPeriodEnd"/>.
/// </summary>
public class Subscription : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }

    /// <summary>
    /// Id de la cuenta (AspNetUsers).
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    public Guid PlanId { get; set; }
    public SubscriptionPlan Plan { get; set; } = null!;
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Último día con acceso.
    /// </summary>
    public DateTime CurrentPeriodEnd { get; set; }
    public DateTime? CanceledAt { get; set; }
    public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
}
