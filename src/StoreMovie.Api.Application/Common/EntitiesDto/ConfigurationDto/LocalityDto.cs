using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
internal class LocalityDto : IMapFrom<Locality>
{
    public int Code { get; private set; }
    public string Description { get; set; }
    public int CountryCode { get; set; }
    public Country Country { get; set; }
    public int ProvinceCode { get; set; }
}
