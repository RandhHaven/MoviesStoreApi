using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetAllPagination;

/// <summary>
/// Historial del perfil: todas las películas y episodios que reprodujo, terminados o no, lo último primero.
/// Solo muestra lo que hoy está disponible para el perfil.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetWatchHistoryWithPagination : IRequest<PaginatedList<WatchProgressDto>>
{
    public Guid ProfileId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
