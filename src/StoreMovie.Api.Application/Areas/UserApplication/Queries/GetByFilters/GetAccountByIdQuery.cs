using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetByFilters;

[Authorize(Roles = Roles.Administrator)]
public sealed class GetAccountByIdQuery : IRequest<AccountDto>
{
    public string Id { get; set; } = string.Empty;
}
