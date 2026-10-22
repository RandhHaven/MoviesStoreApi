namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteEpisode;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateEpisode;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Episodios de una temporada. Se crean desde api/catalog/seasons/{seasonId}/episodes.
/// </summary>
[ApiController]
[Area("Catalog")]
[Route("api/catalog/episodes")]
public class EpisodeUIController : ApiControllerBase
{
    [HttpPut("{id}")]
    public async Task<ActionResult<EpisodeDto>> Update(Guid id, UpdateEpisodeCommand command)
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
        await Mediator.Send(new DeleteEpisodeCommand { Id = id });
        return NoContent();
    }
}
