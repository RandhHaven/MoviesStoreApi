using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAllPagination;

public class GetPromotionWithPagination : IRequest<PaginatedList<PromotionDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
