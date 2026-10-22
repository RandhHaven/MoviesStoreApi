using System.ComponentModel.DataAnnotations;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

public sealed class CountryDto : IMapFrom<Country>
{
    public Guid Id { get; set; }
    [Required]
    public int Code { get; set; }
    public string Description { get; set; }
    public IList<ProvinceDto> Provinces { get; set; } = new List<ProvinceDto>();
}
