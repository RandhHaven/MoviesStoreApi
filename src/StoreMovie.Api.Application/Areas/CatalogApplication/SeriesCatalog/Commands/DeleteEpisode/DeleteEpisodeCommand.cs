using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteEpisode;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeleteEpisodeCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
