using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
internal class LocalityDto : IMapFrom<Locality>
{
    public string Description { get; set; }
    public int CountryId { get; set; }
    public CountryDto Country { get; set; }
    public int ProvinceId { get; set; }
}
