using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CreateSubscription;

/// <summary>
/// Suscribe la cuenta autenticada a un plan y paga el primer período.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class CreateSubscriptionCommand : IRequest<SubscriptionDto>, IPaymentCommand
{
    public Guid PlanId { get; set; }

    /// <summary>Código del medio de pago.</summary>
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>Código del banco (opcional).</summary>
    public string? Bank { get; set; }
    public int Dues { get; set; } = 1;
}
