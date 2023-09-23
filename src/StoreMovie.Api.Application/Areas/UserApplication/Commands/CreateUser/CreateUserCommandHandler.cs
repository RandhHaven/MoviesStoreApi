namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.CreateUser;

using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;

internal class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result>
{
    private readonly IIdentityService identityService;

    public CreateUserCommandHandler(IIdentityService _identityService)
    {
        identityService = _identityService ?? throw new ArgumentNullException(nameof(_identityService));
    }

    public async Task<Result> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await identityService.CreateUserAsync(request.Email, request.Password);

        return user.Result;
    }
}