using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.DeleteGenre;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeleteGenreCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
