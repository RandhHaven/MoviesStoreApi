using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAllPagination;

[Authorize(Roles = Roles.Administrator)]
public sealed class GetAccountWithPagination : IRequest<PaginatedList<AccountDto>>
{
    /// <summary>Busca en el correo y en el nombre de usuario.</summary>
    public string? Search { get; set; }
    public AccountStatus? Status { get; set; }
    public string? Role { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
