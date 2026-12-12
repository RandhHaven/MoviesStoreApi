using FluentValidation.Results;
using MediatR;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;

public sealed class UpdateAccountStatusCommandHandler : IRequestHandler<UpdateAccountStatusCommand, AccountDto>
{
    public const string OwnAccountMessage = "You cannot change the status of your own account.";
    public const string NotConsumerMessage = "Only consumer accounts can be blocked or disabled.";

    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateAccountStatusCommandHandler(IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<AccountDto> Handle(UpdateAccountStatusCommand request, CancellationToken cancellationToken)
    {
        // [Authorize(Roles = Administrator)] garantiza que hay usuario autenticado.
        var administratorId = _currentUserService.UserId!;

        var account = await _identityService.GetAccountAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Account", request.Id);

        if (account.Id == administratorId)
        {
            throw new ValidationException(new[] { new ValidationFailure(nameof(request.Id), OwnAccountMessage) });
        }

        // Un administrador no puede bloquear a otro administrador, aunque también tenga el rol de consumidor.
        if (!account.Roles.Contains(Roles.Consumer) || account.Roles.Contains(Roles.Administrator))
        {
            throw new ValidationException(new[] { new ValidationFailure(nameof(request.Id), NotConsumerMessage) });
        }

        return await _identityService.UpdateAccountStatusAsync(
            request.Id,
            request.Status,
            request.Status == AccountStatus.Active ? null : request.Reason,
            request.Note,
            administratorId,
            cancellationToken);
    }
}
