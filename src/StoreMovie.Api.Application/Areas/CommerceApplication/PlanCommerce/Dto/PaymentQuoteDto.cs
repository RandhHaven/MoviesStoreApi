using AutoMapper;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Common.Mappings;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;

public sealed class PaymentQuoteDto : IMapFrom<PaymentQuote>
{
    public Guid PlanId { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public Guid? PromotionId { get; set; }
    public string? PromotionName { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public int Dues { get; set; }
    public decimal InterestPercentage { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal Total { get; set; }

    /// <summary>
    /// Importe de cada cuota, redondeado.
    /// </summary>
    public decimal DueAmount { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<PaymentQuote, PaymentQuoteDto>()
            .ForMember(d => d.Currency, opt => opt.MapFrom(s => s.Plan.Currency))
            .ForMember(d => d.PromotionId, opt => opt.MapFrom(s => s.PromotionConfigure != null ? s.PromotionConfigure.Promotion.Id : (Guid?)null))
            .ForMember(d => d.PromotionName, opt => opt.MapFrom(s => s.PromotionConfigure != null ? s.PromotionConfigure.Promotion.PromocionName : null));
    }
}
