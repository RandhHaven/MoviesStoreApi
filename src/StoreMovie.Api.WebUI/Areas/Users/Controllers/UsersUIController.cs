namespace StoreMovie.Api.WebUI.Areas.Users.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.CreateUser;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.GetUser;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.UserApplication.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

// Las rutas ~/api/UsersUI/... son las anteriores. MoviesStoreWeb ya usa api/users; quitarlas cuando
// ningún cliente las consuma.
[ApiController]
[Area("Users")]
[Route("api/users")]
public class UsersUIController : ApiControllerBase
{
    [AllowAnonymous]
    [HttpPost("signin")]
    [HttpPost("~/api/UsersUI/Signin")]
    public async Task<ActionResult<string>> GetUser(GetUserCommand command)
    {
        return await Mediator.Send(command);
    }

    [AllowAnonymous]
    [HttpPost]
    [HttpPost("~/api/UsersUI/Register")]
    public async Task<ActionResult<Result>> Register(CreateUserCommand command)
    {
        return await Mediator.Send(command);
    }

    /// <summary>
    /// Cuentas de usuario paginadas. Solo administradores.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PaginatedList<AccountDto>>> GetAccounts([FromQuery] GetAccountWithPagination query)
    {
        return await Mediator.Send(query);
    }

    /// <summary>
    /// Cuenta del usuario autenticado.
    /// </summary>
    [HttpGet("me")]
    public async Task<ActionResult<AccountDto>> GetCurrentAccount()
    {
        return await Mediator.Send(new GetCurrentAccountQuery());
    }

    /// <summary>
    /// Detalle de una cuenta. Solo administradores.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AccountDto>> GetAccountById(string id)
    {
        return await Mediator.Send(new GetAccountByIdQuery { Id = id });
    }

    /// <summary>
    /// Bloquea, inhabilita o reactiva una cuenta de consumidor. Solo administradores.
    /// </summary>
    [HttpPut("{id}/status")]
    public async Task<ActionResult<AccountDto>> UpdateStatus(string id, UpdateAccountStatusCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }
}
