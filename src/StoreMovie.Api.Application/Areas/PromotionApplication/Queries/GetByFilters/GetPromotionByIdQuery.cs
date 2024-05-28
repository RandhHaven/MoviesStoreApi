using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

public sealed class GetPromotionByIdQuery : IRequest<PromotionDto>
{
    public Guid Id { get; set; }
}
