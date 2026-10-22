using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.CountryConfiguration.Queries.GetAll;
public class GetCountryAllQuery : IRequest<GenericObjectDto<CountryDto>>
{
}