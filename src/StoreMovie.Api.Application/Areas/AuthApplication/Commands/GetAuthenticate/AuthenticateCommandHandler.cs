using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.AuthApplication.Commands.GetAuthenticate;

public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, string>
{
    #region Properties
    private readonly IIdentityService identityService;
    private readonly ITokenSignerService tokenSignerService;
    #endregion

    #region Builds
    public AuthenticateCommandHandler(IIdentityService identityService, ITokenSignerService tokenSignerService)
    {
        this.identityService = identityService;
        this.tokenSignerService = tokenSignerService;
    }
    #endregion

    public async Task<string> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
    {
        var user = await identityService.AuthenticateAsync(request.UserName, request.Password);
        var jwtToken = tokenSignerService.SignToken(user);
        return jwtToken;
    }
}