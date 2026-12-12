using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetByFilters;

public sealed class GetCurrentAccountQueryHandler : IRequestHandler<GetCurrentAccountQuery, AccountDto>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentAccountQueryHandler(IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<AccountDto> Handle(GetCurrentAccountQuery request, CancellationToken cancellationToken)
    {
        // [Authorize] garantiza que hay usuario autenticado.
        var userId = _currentUserService.UserId!;

        return await _identityService.GetAccountAsync(userId, cancellationToken)
            ?? throw new NotFoundException("Account", userId);
    }
}
