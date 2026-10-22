using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteSeason;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeleteSeasonCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
