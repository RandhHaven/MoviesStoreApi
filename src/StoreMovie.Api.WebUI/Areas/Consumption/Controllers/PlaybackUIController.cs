namespace StoreMovie.Api.WebUI.Areas.Consumption.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Queries.GetPlayback;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Archivos para reproducir una película o un episodio con un perfil de la cuenta autenticada. Solo consumidores
/// con suscripción vigente.
/// </summary>
[ApiController]
[Area("Consumption")]
[Route("api/profiles/{profileId}/playback")]
public class PlaybackUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PlaybackDto>> GetPlayback(Guid profileId, [FromQuery] GetPlaybackQuery query)
    {
        query.ProfileId = profileId;
        return await Mediator.Send(query);
    }
}
