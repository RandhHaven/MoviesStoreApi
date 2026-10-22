namespace StoreMovie.Api.WebUI.Areas.Catalog.Controllers;

using Microsoft.AspNetCore.Mvc;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.CreateMediaAsset;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.DeleteMediaAsset;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.WebUI.SharedController;

[ApiController]
[Area("Catalog")]
[Route("api/catalog/media-assets")]
public class MediaAssetUIController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GenericObjectDto<MediaAssetDto>>> GetMediaAssets([FromQuery] GetMediaAssetByOwnerQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateMediaAssetCommand command)
    {
        return StatusCode(StatusCodes.Status201Created, await Mediator.Send(command));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteMediaAssetCommand { Id = id });
        return NoContent();
    }
}
