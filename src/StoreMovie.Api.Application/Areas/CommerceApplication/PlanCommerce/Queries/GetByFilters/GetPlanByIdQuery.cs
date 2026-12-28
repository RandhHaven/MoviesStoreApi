using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetByFilters;

/// <summary>
/// Un plan. Es pública; uno inactivo responde 404 a quien no es administrador.
/// </summary>
public sealed class GetPlanByIdQuery : IRequest<SubscriptionPlanDto>
{
    public Guid Id { get; set; }
}
