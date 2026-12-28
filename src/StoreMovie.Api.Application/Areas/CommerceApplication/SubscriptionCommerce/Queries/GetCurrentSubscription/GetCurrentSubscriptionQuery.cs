using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetCurrentSubscription;

/// <summary>
/// Última suscripción de la cuenta autenticada. Si ya venció la devuelve con IsCurrent en false, para poder renovarla.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetCurrentSubscriptionQuery : IRequest<SubscriptionDto>
{
}
