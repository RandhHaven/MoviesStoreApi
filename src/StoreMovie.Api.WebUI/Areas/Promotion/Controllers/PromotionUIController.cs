namespace StoreMovie.Api.WebUI.Areas.Promotion.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotion;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotionValidityDate;
using StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAllPagination;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.DeletePromotion;
using StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAll;
using StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;
using StoreMovie.Api.WebUI.SharedController;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

[ApiController]
[Area("Promotion")]
[Route("api/promotions")]
public class PromotionUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<PromotionDto>>> GetPromotions([FromQuery] GetPromotionWithPagination query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PromotionDto>> GetPromotionById(Guid id)
    {
        return await this.Mediator.Send(new GetPromotionByIdQuery { Id = id });
    }

    /// <summary>
    /// Promociones vigentes hoy o, si se indica <paramref name="date"/>, en esa fecha.
    /// </summary>
    [HttpGet("valid")]
    public async Task<ActionResult<GetQueryDto>> GetValidPromotions([FromQuery] DateTime? date)
    {
        if (date.HasValue)
        {
            return await this.Mediator.Send(new GetPromotionValidityByDateQuery { Date = date.Value });
        }

        return await this.Mediator.Send(new GetPromotionValiditysQuery());
    }

    /// <summary>
    /// Condiciones vigentes aplicables a una venta, filtradas por medio de pago, banco y categoría.
    /// </summary>
    [HttpGet("valid/by-sale")]
    public async Task<ActionResult<GetQueryPromotionSaleDto>> GetValidPromotionsBySale([FromQuery] GetPromotionValidityBySaleQuery query)
    {
        return await this.Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreatePromotionCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetPromotionById), new { id }, id);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PromotionDto>> Update(Guid id, UpdatePromotionCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }

    [HttpPut("{id}/validity")]
    public async Task<ActionResult<PromotionDto>> UpdateValidityDate(Guid id, UpdatePromotionValidityDateCommand command)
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
        await this.Mediator.Send(new DeletePromotionCommand { Id = id });
        return NoContent();
    }
}
