namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateEpisode;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteSeason;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeason;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Temporadas de una serie. Se crean desde api/catalog/series/{seriesId}/seasons.
/// </summary>
[ApiController]
[Area("Catalog")]
[Route("api/catalog/seasons")]
public class SeasonUIController : ApiControllerBase
{
    [HttpPut("{id}")]
    public async Task<ActionResult<SeasonDto>> Update(Guid id, UpdateSeasonCommand command)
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
        await Mediator.Send(new DeleteSeasonCommand { Id = id });
        return NoContent();
    }

    [HttpPost("{seasonId}/episodes")]
    public async Task<ActionResult<Guid>> CreateEpisode(Guid seasonId, CreateEpisodeCommand command)
    {
        if (command.SeasonId != Guid.Empty && command.SeasonId != seasonId)
        {
            return BadRequest();
        }

        command.SeasonId = seasonId;
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }
}
