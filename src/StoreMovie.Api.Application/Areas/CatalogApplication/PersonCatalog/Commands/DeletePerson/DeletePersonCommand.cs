using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.DeletePerson;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeletePersonCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
