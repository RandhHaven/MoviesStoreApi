using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetContinueWatching;

/// <summary>
/// Seguir viendo (RN-09): por contenido, la película o el último episodio sin terminar, lo último reproducido primero.
/// Solo muestra lo que hoy está disponible para el perfil.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetContinueWatchingQuery : IRequest<GenericObjectDto<WatchProgressDto>>
{
    public Guid ProfileId { get; set; }
}
