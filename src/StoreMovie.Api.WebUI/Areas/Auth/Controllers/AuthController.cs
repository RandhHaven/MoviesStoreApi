using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.AuthApplication.Commands.CreateAuthenticate;
using StoreMovie.Api.Application.Areas.AuthApplication.Commands.GetAuthenticate;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

namespace StoreMovie.Api.WebUI.Areas.Auth.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    // ~/get/token es la ruta anterior; se mantiene porque MoviesStoreMobile la consume.
    [HttpPost("token")]
    [HttpPost("~/get/token")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(String), 200)]
    public async Task<ActionResult<String>> Authenticate([FromForm] AuthenticateCommand user)
    {
        try
        {
            return await this.Mediator.Send(user);
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("users")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(String), 200)]
    public async Task<ActionResult<Result>> Create([FromForm] CreateAuthenticateCommand command)
    {
        return await Mediator.Send(command);
    }
}
