namespace StoreMovie.Api.WebUI.Areas.Consumption.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.DeleteContentRating;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.UpdateContentRating;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetByFilters;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetRatingSummary;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Valoraciones: las de un perfil (solo consumidores) y las públicas de cada contenido del catálogo (anónimas).
/// </summary>
[ApiController]
[Area("Consumption")]
[Route("api")]
public class RatingUIController : ApiControllerBase
{
    [HttpGet("profiles/{profileId}/ratings/{contentId}")]
    public async Task<ActionResult<ContentRatingDto>> GetProfileRating(Guid profileId, Guid contentId)
    {
        return await Mediator.Send(new GetProfileContentRatingQuery { ProfileId = profileId, ContentId = contentId });
    }

    [HttpPut("profiles/{profileId}/ratings/{contentId}")]
    public async Task<ActionResult<ContentRatingDto>> Update(Guid profileId, Guid contentId, UpdateContentRatingCommand command)
    {
        if ((command.ProfileId != Guid.Empty && command.ProfileId != profileId)
            || (command.ContentId != Guid.Empty && command.ContentId != contentId))
        {
            return BadRequest();
        }

        command.ProfileId = profileId;
        command.ContentId = contentId;
        return await Mediator.Send(command);
    }

    [HttpDelete("profiles/{profileId}/ratings/{contentId}")]
    public async Task<ActionResult> Delete(Guid profileId, Guid contentId)
    {
        await Mediator.Send(new DeleteContentRatingCommand { ProfileId = profileId, ContentId = contentId });
        return NoContent();
    }

    [HttpGet("catalog/contents/{contentId}/ratings")]
    public async Task<ActionResult<PaginatedList<ContentRatingDto>>> GetContentRatings(Guid contentId, [FromQuery] GetContentRatingWithPagination query)
    {
        query.ContentId = contentId;
        return await Mediator.Send(query);
    }

    [HttpGet("catalog/contents/{contentId}/rating-summary")]
    public async Task<ActionResult<RatingSummaryDto>> GetRatingSummary(Guid contentId)
    {
        return await Mediator.Send(new GetRatingSummaryQuery { ContentId = contentId });
    }
}
