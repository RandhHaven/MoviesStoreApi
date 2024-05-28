using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

namespace StoreMovie.Api.Application.Common.EntitiesDto;

public sealed class GetQueryDto
{
    public IList<PromotionDto> ListPromotions { get; set; } = new List<PromotionDto>();

    public IList<ProvinceDto> ListProvinces { get; set; } = new List<ProvinceDto>();
}