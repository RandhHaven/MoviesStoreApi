using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Queries.GetByFilters;

public sealed class GetSeriesByIdQuery : IRequest<SeriesDto>
{
    public Guid Id { get; set; }
}
