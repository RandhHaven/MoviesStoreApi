namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.DeleteGenre;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

[ApiController]
[Area("Catalog")]
[Route("api/catalog/genres")]
public class GenreUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<GenreDto>>> GetGenres([FromQuery] GetGenreAllQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateGenreCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GenreDto>> Update(Guid id, UpdateGenreCommand command)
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
        await Mediator.Send(new DeleteGenreCommand { Id = id });
        return NoContent();
    }
}
