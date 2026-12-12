using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAllPagination;

public sealed class GetAccountWithPaginationHandler : IRequestHandler<GetAccountWithPagination, PaginatedList<AccountDto>>
{
    private readonly IIdentityService _identityService;

    public GetAccountWithPaginationHandler(IIdentityService identityService)
    {
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
    }

    public Task<PaginatedList<AccountDto>> Handle(GetAccountWithPagination request, CancellationToken cancellationToken)
    {
        return _identityService.GetAccountsAsync(
            request.Search,
            request.Status,
            request.Role,
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }
}
