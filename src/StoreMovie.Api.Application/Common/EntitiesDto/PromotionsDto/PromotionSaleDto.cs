namespace StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities;

/// <summary>
/// Condición de promoción aplicable a una venta: una línea de configuración vigente con los datos de su promoción.
/// </summary>
public sealed class PromotionSaleDto : IMapFrom<PromotionConfigure>
{
    public Guid PromotionId { get; set; }
    public int PromotionCode { get; set; }
    public string PromotionName { get; set; } = string.Empty;
    public Guid ConfigurationId { get; set; }
    public string? PaymentMethodCode { get; set; }
    public string? PaymentMethodDescription { get; set; }
    public string? BankCode { get; set; }
    public string? BankDescription { get; set; }
    public int? ProductCategoryCode { get; set; }
    public string? ProductCategoryDescription { get; set; }
    public int? QuantityMaxDues { get; set; }
    public decimal? ValueInterest { get; set; }
    public decimal? PercentageDiscount { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<PromotionConfigure, PromotionSaleDto>()
            // PromotionConfigure.PromotionCode es la FK (Guid) a la promoción; el código está en Promotion.Code.
            .ForMember(d => d.PromotionCode, opt => opt.MapFrom(s => s.Promotion.Code))
            .ForMember(d => d.PromotionName, opt => opt.MapFrom(s => s.Promotion.PromocionName))
            .ForMember(d => d.ConfigurationId, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.PaymentMethodCode, opt => opt.MapFrom(s => s.MeansPayment!.Code))
            .ForMember(d => d.PaymentMethodDescription, opt => opt.MapFrom(s => s.MeansPayment!.Description))
            .ForMember(d => d.ProductCategoryCode, opt => opt.MapFrom(s => (int?)s.ProductCategory!.Code))
            .ForMember(d => d.QuantityMaxDues, opt => opt.MapFrom(s => s.DuesQuanty))
            .ForMember(d => d.ValueInterest, opt => opt.MapFrom(s => s.ValorInteresCuotas))
            .ForMember(d => d.PercentageDiscount, opt => opt.MapFrom(s => s.PorcentajeDeDescuento));
    }
}
