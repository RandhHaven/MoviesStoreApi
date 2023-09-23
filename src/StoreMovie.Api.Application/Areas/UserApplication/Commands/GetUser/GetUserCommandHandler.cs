using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.GetUser;

internal class GetUserCommandHandler : IRequestHandler<GetUserCommand, string>
{
    private readonly IIdentityService identityService;
    private readonly ITokenSignerService tokenSignerService;

    public GetUserCommandHandler(IIdentityService _identityService, ITokenSignerService _tokenSignerService)
    {
        identityService = _identityService ?? throw new ArgumentNullException(nameof(_identityService));
        tokenSignerService = _tokenSignerService ?? throw new ArgumentNullException(nameof(_tokenSignerService));
    }

    public async Task<string> Handle(GetUserCommand request, CancellationToken cancellationToken)
    {
        var user = await identityService.AuthenticateAsync(request.Email, request.Password);
        var jwtToken = tokenSignerService.SignToken(user);
        return jwtToken;
    }
}
