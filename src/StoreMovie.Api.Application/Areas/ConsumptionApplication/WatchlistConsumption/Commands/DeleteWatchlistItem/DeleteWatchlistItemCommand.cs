using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.DeleteWatchlistItem;

/// <summary>
/// Quita un contenido de Mi lista del perfil. Si no estaba, no hace nada: el cliente lo usa como interruptor.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class DeleteWatchlistItemCommand : IRequest<Guid>
{
    public Guid ProfileId { get; set; }
    public Guid ContentId { get; set; }
}
