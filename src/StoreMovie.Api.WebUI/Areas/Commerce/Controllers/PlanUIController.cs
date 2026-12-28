namespace StoreMovie.Api.WebUI.Areas.Commerce.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.DeletePlan;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.UpdatePlan;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetAll;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetByFilters;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetPlanQuote;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Planes de suscripción: las lecturas son públicas, la cotización es de consumidores y las escrituras, solo de administradores.
/// </summary>
[ApiController]
[Area("Commerce")]
[Route("api/commerce/plans")]
public class PlanUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<SubscriptionPlanDto>>> GetPlans([FromQuery] GetPlanAllQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SubscriptionPlanDto>> GetPlan(Guid id)
    {
        return await Mediator.Send(new GetPlanByIdQuery { Id = id });
    }

    [HttpGet("{id}/quote")]
    public async Task<ActionResult<PaymentQuoteDto>> GetQuote(Guid id, [FromQuery] GetPlanQuoteQuery query)
    {
        query.PlanId = id;
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreatePlanCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SubscriptionPlanDto>> Update(Guid id, UpdatePlanCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeletePlanCommand { Id = id });
        return NoContent();
    }
}
