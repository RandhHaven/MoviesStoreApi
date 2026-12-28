namespace StoreMovie.Api.Application.Common.Models;

/// <summary>
/// Cobro que se envía a la pasarela de pago.
/// </summary>
public sealed class PaymentCharge
{
    public string AccountId { get; set; } = string.Empty;
    public string PaymentMethodCode { get; set; } = string.Empty;
    public string? BankCode { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int Dues { get; set; }
}
