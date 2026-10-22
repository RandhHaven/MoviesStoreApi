using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProvinceConfiguration.Queries.GetAll;

public sealed class GetProvinceAllQuery : IRequest<GetQueryDto>
{
}