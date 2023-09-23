using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Commands.UpdateCountry;
public class UpdateCountryCommand : IRequest<CountryDto>
{
}
