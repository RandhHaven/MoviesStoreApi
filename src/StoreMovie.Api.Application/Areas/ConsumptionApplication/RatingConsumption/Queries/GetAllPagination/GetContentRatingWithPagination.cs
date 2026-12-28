using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetAllPagination;

/// <summary>
/// Valoraciones de un contenido publicado, las más recientes primero. Es pública, como el catálogo.
/// </summary>
public sealed class GetContentRatingWithPagination : IRequest<PaginatedList<ContentRatingDto>>
{
    public Guid ContentId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
