namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto;

public sealed class GetPromotionValidityBySaleQuery : IRequest<GetQueryPromotionSaleDto>
{
    public string PaymentMethods { get; set; }
    public string Banks { get; set; }
    public IList<string> CategoriesProducts { get; set; }
}