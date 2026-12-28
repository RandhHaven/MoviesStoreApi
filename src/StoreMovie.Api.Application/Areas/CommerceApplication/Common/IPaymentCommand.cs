namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

/// <summary>
/// Datos de pago comunes a la cotización, el alta y la renovación.
/// </summary>
public interface IPaymentCommand
{
    string PaymentMethod { get; }
    string? Bank { get; }
    int Dues { get; }
}
