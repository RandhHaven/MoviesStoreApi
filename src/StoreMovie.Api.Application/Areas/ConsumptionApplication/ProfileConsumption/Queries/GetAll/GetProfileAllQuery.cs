using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Queries.GetAll;

/// <summary>
/// Perfiles de la cuenta del usuario autenticado, en el orden en que se crearon.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetProfileAllQuery : IRequest<GenericObjectDto<ProfileDto>>
{
}
