namespace StoreMovie.Api.WebUI.Areas.Users.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAll;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.CreateUser;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.GetUser;
using StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.EntitiesDto.UsersDto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

[ApiController]
[Area("Users")]
public class UsersUIController : ApiControllerBase
{
    [AllowAnonymous]
    [HttpPost("Signin")]
    public async Task<ActionResult<string>> GetUser(GetUserCommand command)
    {
        return await Mediator.Send(command);
    }

    [AllowAnonymous]
    [HttpGet("getUsers")]
    public async Task<ActionResult<GenericObjectDto<UserDto>>> GetUsers()
    {
        return await this.Mediator.Send(new GetUserAllQuery());
    }

    [AllowAnonymous]
    [HttpPost("Register")]
    public async Task<ActionResult<Result>> Register(CreateUserCommand command)
    {
        return await Mediator.Send(command);
    }
}