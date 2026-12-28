namespace StoreMovie.Api.Application.Common.Interfaces;

using StoreMovie.Api.Application.Common.Models;

public interface IPaymentGateway
{
    /// <summary>
    /// Cobra el importe. Un rechazo se informa en <see cref="Result"/>, no como excepción.
    /// </summary>
    Task<(Result Result, string? Reference)> ChargeAsync(PaymentCharge charge, CancellationToken cancellationToken);
}
