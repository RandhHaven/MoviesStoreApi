using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetByFilters;

public sealed class GetPersonByIdQuery : IRequest<PersonDto>
{
    public Guid Id { get; set; }
}
