namespace StoreMovie.Api.WebUI.Areas.Consumption.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Commands.UpdateWatchProgress;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetContinueWatching;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Progreso de reproducción de un perfil de la cuenta autenticada, Seguir viendo e historial. Solo consumidores.
/// </summary>
[ApiController]
[Area("Consumption")]
[Route("api/profiles/{profileId}")]
public class WatchProgressUIController : ApiControllerBase
{
    [HttpPut("progress")]
    public async Task<ActionResult<WatchProgressDto>> Update(Guid profileId, UpdateWatchProgressCommand command)
    {
        if (command.ProfileId != Guid.Empty && command.ProfileId != profileId)
        {
            return BadRequest();
        }

        command.ProfileId = profileId;
        return await Mediator.Send(command);
    }

    [HttpGet("continue-watching")]
    public async Task<ActionResult<GenericObjectDto<WatchProgressDto>>> GetContinueWatching(Guid profileId)
    {
        return await Mediator.Send(new GetContinueWatchingQuery { ProfileId = profileId });
    }

    [HttpGet("history")]
    public async Task<ActionResult<PaginatedList<WatchProgressDto>>> GetHistory(Guid profileId, [FromQuery] GetWatchHistoryWithPagination query)
    {
        query.ProfileId = profileId;
        return await Mediator.Send(query);
    }
}
