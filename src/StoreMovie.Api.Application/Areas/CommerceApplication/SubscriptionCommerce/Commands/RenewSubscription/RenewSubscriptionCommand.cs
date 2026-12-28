using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.RenewSubscription;

/// <summary>
/// Paga un período más de la suscripción de la cuenta autenticada, vigente o vencida, con el precio actual del plan.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class RenewSubscriptionCommand : IRequest<SubscriptionDto>, IPaymentCommand
{
    /// <summary>Código del medio de pago.</summary>
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>Código del banco (opcional).</summary>
    public string? Bank { get; set; }
    public int Dues { get; set; } = 1;
}
