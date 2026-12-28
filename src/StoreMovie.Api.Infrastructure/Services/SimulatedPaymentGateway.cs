using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Infrastructure.Services;

/// <summary>
/// Pasarela simulada: aprueba todos los cobros sin mover dinero. Se reemplaza al integrar una pasarela real.
/// </summary>
public class SimulatedPaymentGateway : IPaymentGateway
{
    public Task<(Result Result, string? Reference)> ChargeAsync(PaymentCharge charge, CancellationToken cancellationToken)
    {
        return Task.FromResult<(Result, string?)>((Result.Success(), $"SIM-{Guid.NewGuid():N}"));
    }
}
