namespace StoreMovie.Api.WebUI.Areas.Commerce.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CancelSubscription;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CreateSubscription;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.RenewSubscription;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetCurrentSubscription;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Suscripción de la cuenta autenticada (consumidores) y consulta de todas las suscripciones (administradores).
/// </summary>
[ApiController]
[Area("Commerce")]
[Route("api/commerce/subscriptions")]
public class SubscriptionUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<SubscriptionDto>>> GetSubscriptions([FromQuery] GetSubscriptionWithPagination query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("me")]
    public async Task<ActionResult<SubscriptionDto>> GetCurrent()
    {
        return await Mediator.Send(new GetCurrentSubscriptionQuery());
    }

    [HttpPost]
    public async Task<ActionResult<SubscriptionDto>> Create(CreateSubscriptionCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpPost("me/renew")]
    public async Task<ActionResult<SubscriptionDto>> Renew(RenewSubscriptionCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPost("me/cancel")]
    public async Task<ActionResult<SubscriptionDto>> Cancel()
    {
        return await Mediator.Send(new CancelSubscriptionCommand());
    }
}
