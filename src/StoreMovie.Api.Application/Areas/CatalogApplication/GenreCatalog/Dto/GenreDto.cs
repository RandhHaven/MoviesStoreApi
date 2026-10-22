using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;

public sealed class GenreDto : IMapFrom<Genre>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; }
}
