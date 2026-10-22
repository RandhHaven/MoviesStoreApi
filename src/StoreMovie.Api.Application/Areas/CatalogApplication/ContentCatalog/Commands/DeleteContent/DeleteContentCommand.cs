using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContent;

/// <summary>
/// Elimina una película o una serie con todo lo que cuelga de ella.
/// </summary>
[Authorize(Roles = Roles.Administrator)]
public sealed class DeleteContentCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
