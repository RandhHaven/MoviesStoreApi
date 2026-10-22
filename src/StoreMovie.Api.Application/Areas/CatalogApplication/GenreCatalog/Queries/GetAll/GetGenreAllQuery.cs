using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Queries.GetAll;

public sealed class GetGenreAllQuery : IRequest<GenericObjectDto<GenreDto>>
{
    public bool OnlyActive { get; set; }
}
