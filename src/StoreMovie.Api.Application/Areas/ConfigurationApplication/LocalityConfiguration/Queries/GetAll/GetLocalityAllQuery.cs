using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.LocalityConfiguration.Queries.GetAll;

public class GetLocalityAllQuery : IRequest<GenericObjectDto<LocalityDto>>
{
}
