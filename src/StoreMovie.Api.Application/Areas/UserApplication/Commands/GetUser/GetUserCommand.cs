using MediatR;

namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.GetUser;

public sealed class GetUserCommand : IRequest<string>
{
    public string Email { get; set; }
    public string Password { get; set; }
}