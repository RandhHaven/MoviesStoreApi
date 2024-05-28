namespace StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

public sealed class PromotionDto : IMapFrom<Promotion>
{
    public string Code { get; set; }
    public IEnumerable<string> PaymentMethods { get; set; }
    public IEnumerable<string> Banks { get; set; }
    public IEnumerable<string> CategoriesProducts { get; set; }
    public int? QuantityMaxDues { get; set; }
    public decimal? ValueInterest { get; set; }
    public decimal? PercentageDiscount { get; set; }
    public DateTime? InitDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Activo { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? ModifyDate { get; set; }
}