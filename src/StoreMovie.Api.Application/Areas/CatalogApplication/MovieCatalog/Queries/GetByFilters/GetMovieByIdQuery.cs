using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Queries.GetByFilters;

public sealed class GetMovieByIdQuery : IRequest<MovieDto>
{
    public Guid Id { get; set; }
}
