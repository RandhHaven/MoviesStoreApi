using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetByFilters;

/// <summary>
/// Cuenta del usuario autenticado: datos, roles y estado.
/// </summary>
[Authorize]
public sealed class GetCurrentAccountQuery : IRequest<AccountDto>
{
}
