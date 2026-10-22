using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreateGenreCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
}
