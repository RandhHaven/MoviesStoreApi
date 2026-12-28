using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CancelSubscription;

/// <summary>
/// Apaga la renovación de la suscripción de la cuenta autenticada. El acceso sigue hasta el fin del período pagado (RN-20).
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class CancelSubscriptionCommand : IRequest<SubscriptionDto>
{
}
