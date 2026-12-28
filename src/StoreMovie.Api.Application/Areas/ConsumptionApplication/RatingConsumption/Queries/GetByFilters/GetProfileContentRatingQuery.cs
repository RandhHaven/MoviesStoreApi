using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetByFilters;

/// <summary>
/// Valoración del perfil sobre un contenido, para mostrarla o editarla. 404 si todavía no lo valoró.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetProfileContentRatingQuery : IRequest<ContentRatingDto>
{
    public Guid ProfileId { get; set; }
    public Guid ContentId { get; set; }
}
