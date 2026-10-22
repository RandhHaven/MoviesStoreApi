using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreatePersonCommand : IRequest<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Biography { get; set; }
    public string? PhotoUrl { get; set; }
}
