namespace StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

public sealed class PromotionSaleDto : IMapFrom<Promotion>
{
    public IEnumerable<string> PaymentMethods { get; private set; }
    public IEnumerable<string> Banks { get; private set; }
    public IEnumerable<string> CategoriesProducts { get; private set; }
    public int? QuantityMaxDues { get; private set; }
    public decimal? ValueInterest  { get; private set; }
    public decimal? PercentageDiscount { get; private set; }
}