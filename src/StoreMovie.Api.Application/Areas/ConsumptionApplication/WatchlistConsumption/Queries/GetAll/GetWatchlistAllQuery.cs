using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Queries.GetAll;

/// <summary>
/// Mi lista del perfil, lo último agregado primero. Solo muestra lo que hoy está disponible para el perfil:
/// un contenido despublicado, o con una clasificación que el perfil ya no admite, queda oculto pero no se borra.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetWatchlistAllQuery : IRequest<GenericObjectDto<ContentSummaryDto>>
{
    public Guid ProfileId { get; set; }
}
