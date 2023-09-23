namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.CreateUser;

using MediatR;
using StoreMovie.Api.Application.Common.Models;

public sealed class CreateUserCommand : IRequest<Result>
{
    public string Email { get; set; }
    public string Password { get; set; }
}
