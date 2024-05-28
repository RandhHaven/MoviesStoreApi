using MediatR;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.AuthApplication.Commands.CreateAuthenticate;
public class CreateAuthenticateCommand : IRequest<Result>
{
    public string UserName { get; set; }
    public string Password { get; set; }
}
