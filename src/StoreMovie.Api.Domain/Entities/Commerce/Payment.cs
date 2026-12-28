namespace StoreMovie.Api.Domain.Entities.Commerce;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Intento de pago de un período, aprobado o rechazado. Guarda los importes del momento del pago:
/// no cambian si después cambian el plan o la promoción.
/// </summary>
public class Payment : AuditableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; private set; }

    /// <summary>
    /// Id de la cuenta (AspNetUsers).
    /// </summary>
    public string AccountId { get; set; } = string.Empty;

    /// <summary>
    /// Null si se rechazó el pago del alta: la suscripción no llegó a crearse.
    /// </summary>
    public Guid? SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionPlan Plan { get; set; } = null!;
    public Guid MethodPaymentId { get; set; }
    public MethodPayment MethodPayment { get; set; } = null!;
    public Guid? BankId { get; set; }
    public Bank? Bank { get; set; }

    /// <summary>
    /// Línea de promoción aplicada.
    /// </summary>
    public Guid? PromotionConfigureId { get; set; }
    public PromotionConfigure? PromotionConfigure { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public int Dues { get; set; } = 1;
    public decimal InterestPercentage { get; set; }
    public decimal InterestAmount { get; set; }

    /// <summary>
    /// Price - DiscountAmount + InterestAmount.
    /// </summary>
    public decimal Total { get; set; }
    public string Currency { get; set; } = "ARS";
    public PaymentStatus Status { get; set; }
    public string? GatewayReference { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
}
