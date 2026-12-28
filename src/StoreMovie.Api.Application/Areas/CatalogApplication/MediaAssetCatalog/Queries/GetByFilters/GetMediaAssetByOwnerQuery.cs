using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Queries.GetByFilters;

/// <summary>
/// Assets de una película (ContentId) o de un episodio (EpisodeId). Solo los administradores ven todos: el resto, los tráileres.
/// </summary>
public sealed class GetMediaAssetByOwnerQuery : IRequest<GenericObjectDto<MediaAssetDto>>
{
    public Guid? ContentId { get; set; }
    public Guid? EpisodeId { get; set; }
    public bool OnlyActive { get; set; }
}
