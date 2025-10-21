using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.EntitiesDto.UsersDto;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAll;
public class GetUserAllQuery : IRequest<GenericObjectDto<UserDto>>
{
}
