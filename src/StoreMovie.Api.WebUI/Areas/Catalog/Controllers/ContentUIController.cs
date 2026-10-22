namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.CreateContentCredit;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContent;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContentCredit;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.UpdateContentPublished;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.WebUI.SharedController;

/// <summary>
/// Operaciones comunes a películas y series: navegación del catálogo, publicación, borrado y créditos.
/// </summary>
[ApiController]
[Area("Catalog")]
[Route("api/catalog/contents")]
public class ContentUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<ContentSummaryDto>>> GetContents([FromQuery] GetContentWithPagination query)
    {
        return await Mediator.Send(query);
    }

    [HttpPut("{id}/published")]
    public async Task<ActionResult> UpdatePublished(Guid id, UpdateContentPublishedCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        await Mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteContentCommand { Id = id });
        return NoContent();
    }

    [HttpPost("{id}/credits")]
    public async Task<ActionResult<Guid>> CreateCredit(Guid id, CreateContentCreditCommand command)
    {
        if (command.ContentId != Guid.Empty && command.ContentId != id)
        {
            return BadRequest();
        }

        command.ContentId = id;
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpDelete("{id}/credits/{creditId}")]
    public async Task<ActionResult> DeleteCredit(Guid id, Guid creditId)
    {
        await Mediator.Send(new DeleteContentCreditCommand { ContentId = id, Id = creditId });
        return NoContent();
    }
}
