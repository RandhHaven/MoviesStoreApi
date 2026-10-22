namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeason;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeries;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeries;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Series. Las temporadas y episodios se modifican en api/catalog/seasons y api/catalog/episodes;
/// la publicación, el borrado y los créditos están en <see cref="ContentUIController"/>.
/// </summary>
[ApiController]
[Area("Catalog")]
[Route("api/catalog/series")]
public class SeriesUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<ContentSummaryDto>>> GetSeries([FromQuery] GetContentWithPagination query)
    {
        query.ContentType = ContentType.Series;
        return await Mediator.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SeriesDto>> GetSeriesById(Guid id)
    {
        return await Mediator.Send(new GetSeriesByIdQuery { Id = id });
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateSeriesCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetSeriesById), new { id }, id);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SeriesDto>> Update(Guid id, UpdateSeriesCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }

    [HttpPost("{seriesId}/seasons")]
    public async Task<ActionResult<Guid>> CreateSeason(Guid seriesId, CreateSeasonCommand command)
    {
        if (command.SeriesId != Guid.Empty && command.SeriesId != seriesId)
        {
            return BadRequest();
        }

        command.SeriesId = seriesId;
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }
}
