using System.ComponentModel.DataAnnotations;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.CountryConfiguration.Commands.UpdateCountry;
public class UpdateCountryCommand : IRequest<CountryDto>
{
    [Required]
    public int Code { get; set; }
    public string Description { get; set; }
    public ICollection<Province> Provinces { get; set; }
}
