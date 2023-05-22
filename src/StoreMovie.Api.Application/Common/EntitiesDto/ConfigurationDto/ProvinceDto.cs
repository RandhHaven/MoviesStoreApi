using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

internal class ProvinceDto : IMapFrom<Province>
{
    public Guid Id { get; set; }
    public int Code { get; set; }
    public string Description { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; }
}