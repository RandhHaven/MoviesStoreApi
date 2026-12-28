using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.AddWatchlistItem;

/// <summary>
/// Agrega un contenido a Mi lista del perfil. Si ya está, no hace nada (RN-07).
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class AddWatchlistItemCommand : IRequest<Guid>
{
    public Guid ProfileId { get; set; }
    public Guid ContentId { get; set; }
}
