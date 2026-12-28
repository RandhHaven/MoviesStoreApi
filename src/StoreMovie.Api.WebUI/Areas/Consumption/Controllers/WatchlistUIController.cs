namespace StoreMovie.Api.WebUI.Areas.Consumption.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.AddWatchlistItem;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.DeleteWatchlistItem;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Mi lista de un perfil de la cuenta autenticada. Solo consumidores.
/// </summary>
[ApiController]
[Area("Consumption")]
[Route("api/profiles/{profileId}/watchlist")]
public class WatchlistUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<ContentSummaryDto>>> GetWatchlist(Guid profileId)
    {
        return await Mediator.Send(new GetWatchlistAllQuery { ProfileId = profileId });
    }

    [HttpPut("{contentId}")]
    public async Task<ActionResult> Add(Guid profileId, Guid contentId)
    {
        await Mediator.Send(new AddWatchlistItemCommand { ProfileId = profileId, ContentId = contentId });
        return NoContent();
    }

    [HttpDelete("{contentId}")]
    public async Task<ActionResult> Delete(Guid profileId, Guid contentId)
    {
        await Mediator.Send(new DeleteWatchlistItemCommand { ProfileId = profileId, ContentId = contentId });
        return NoContent();
    }
}
