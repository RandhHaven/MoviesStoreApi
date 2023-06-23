using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.AuthApplication.Commands;

public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, String>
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

    public async Task<String> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
    {
        var user = await this.identityService.AuthenticateAsync(request.UserName, request.Password);
        var jwtToken = this.tokenSignerService.SignToken(user);
        return jwtToken;
    }
}