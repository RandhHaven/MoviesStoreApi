using System.ComponentModel.DataAnnotations;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

public sealed class CountryDto : IMapFrom<CountryDto>
{
    [Required]
    public int Code { get; set; }
    public string Description { get; set; }
    public ICollection<Province> Provinces { get; set; }
}
