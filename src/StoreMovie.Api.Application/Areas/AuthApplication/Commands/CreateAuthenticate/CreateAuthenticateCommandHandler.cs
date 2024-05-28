using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.AuthApplication.Commands.CreateAuthenticate;

public class CreateAuthenticateCommandHandler : IRequestHandler<CreateAuthenticateCommand, Result>
{
    private readonly IIdentityService identityService;

    public CreateAuthenticateCommandHandler(IIdentityService _identityService)
    {
        identityService = _identityService ?? throw new ArgumentNullException(nameof(_identityService));
    }

    public async Task<Result> Handle(CreateAuthenticateCommand request, CancellationToken cancellationToken)
    {
        var user = await identityService.CreateUserAsync(request.UserName, request.Password);
        return user.Result;
    }
}
