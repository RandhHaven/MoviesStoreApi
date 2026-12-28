using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetAll;

/// <summary>
/// Planes de suscripción. Es pública; los inactivos solo los ven los administradores.
/// </summary>
public sealed class GetPlanAllQuery : IRequest<GenericObjectDto<SubscriptionPlanDto>>
{
    public bool OnlyActive { get; set; }
}
