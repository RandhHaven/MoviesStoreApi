using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetRatingSummary;

/// <summary>
/// Promedio y cantidad de valoraciones de un contenido publicado. Es pública, como el catálogo.
/// </summary>
public sealed class GetRatingSummaryQuery : IRequest<RatingSummaryDto>
{
    public Guid ContentId { get; set; }
}
