namespace StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

/// <summary>
/// Cabecera de la promoción con sus líneas de configuración (medio de pago, banco, categoría, cuotas y descuento).
/// </summary>
public sealed class PromotionDto : IMapFrom<Promotion>
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? EffectiveDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Active { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? LastDateModified { get; set; }
    public IList<PromotionConfigureDto> Configurations { get; set; } = new List<PromotionConfigureDto>();

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Promotion, PromotionDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.PromocionName))
            .ForMember(d => d.Configurations, opt => opt.MapFrom(s => s.PromotionsConfigure));
    }
}
