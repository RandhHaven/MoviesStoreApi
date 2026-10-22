using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Dto;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetAllPagination;

public sealed class GetPersonWithPagination : IRequest<PaginatedList<PersonDto>>
{
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
