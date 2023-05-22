using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

internal class CountryDto : IMapFrom<CountryDto>
{
    public string Description { get; set; }
    public ICollection<Province> Provinces { get; set; }
}
