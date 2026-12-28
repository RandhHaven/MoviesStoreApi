using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

/// <summary>
/// Precio de un período de un plan con un medio de pago, un banco y una cantidad de cuotas.
/// </summary>
public sealed class PaymentQuote
{
    public SubscriptionPlan Plan { get; set; } = null!;
    public MethodPayment MethodPayment { get; set; } = null!;
    public Bank? Bank { get; set; }

    /// <summary>
    /// Línea de promoción aplicada; null si no aplica ninguna.
    /// </summary>
    public PromotionConfigure? PromotionConfigure { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public int Dues { get; set; }
    public decimal InterestPercentage { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal Total { get; set; }
    public decimal DueAmount { get; set; }
}
