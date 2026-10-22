namespace StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities;

/// <summary>
/// Línea de configuración de una promoción.
/// </summary>
public sealed class PromotionConfigureDto : IMapFrom<PromotionConfigure>
{
    public Guid Id { get; set; }
    public string? Code { get; set; }
    public Guid? PaymentMethodId { get; set; }
    public string? PaymentMethodDescription { get; set; }
    public string? BankCode { get; set; }
    public string? BankDescription { get; set; }
    public string? ProductCategoryDescription { get; set; }
    public int? QuantityMaxDues { get; set; }
    public decimal? ValueInterest { get; set; }
    public decimal? PercentageDiscount { get; set; }
    public DateTime? InitDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Active { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<PromotionConfigure, PromotionConfigureDto>()
            .ForMember(d => d.PaymentMethodId, opt => opt.MapFrom(s => s.MeansPaymentId))
            .ForMember(d => d.PaymentMethodDescription, opt => opt.MapFrom(s => s.MeansPayment.Description))
            .ForMember(d => d.QuantityMaxDues, opt => opt.MapFrom(s => s.DuesQuanty))
            .ForMember(d => d.ValueInterest, opt => opt.MapFrom(s => s.ValorInteresCuotas))
            .ForMember(d => d.PercentageDiscount, opt => opt.MapFrom(s => s.PorcentajeDeDescuento));
    }
}
