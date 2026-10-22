using MediatR;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.UpdatePerson;

[Authorize(Roles = Roles.Administrator)]
public sealed class UpdatePersonCommand : IRequest<PersonDto>
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Biography { get; set; }
    public string? PhotoUrl { get; set; }
}
