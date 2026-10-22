namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.CreateMovie;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.UpdateMovie;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Películas. La publicación, el borrado y los créditos son comunes a películas y series
/// y están en <see cref="ContentUIController"/> (api/catalog/contents).
/// </summary>
[ApiController]
[Area("Catalog")]
[Route("api/catalog/movies")]
public class MovieUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<ContentSummaryDto>>> GetMovies([FromQuery] GetContentWithPagination query)
    {
        query.ContentType = ContentType.Movie;
        return await Mediator.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovieById(Guid id)
    {
        return await Mediator.Send(new GetMovieByIdQuery { Id = id });
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateMovieCommand command)
    {
        var id = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetMovieById), new { id }, id);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MovieDto>> Update(Guid id, UpdateMovieCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }
}
