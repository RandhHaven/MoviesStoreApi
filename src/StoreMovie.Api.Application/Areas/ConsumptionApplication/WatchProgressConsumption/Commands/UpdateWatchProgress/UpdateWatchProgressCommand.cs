using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Commands.UpdateWatchProgress;

/// <summary>
/// Registra hasta dónde vio el perfil una película (<see cref="ContentId"/>) o un episodio (<see cref="EpisodeId"/>).
/// Crea el progreso o actualiza el que ya existe.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class UpdateWatchProgressCommand : IRequest<WatchProgressDto>
{
    public Guid ProfileId { get; set; }
    public Guid? ContentId { get; set; }
    public Guid? EpisodeId { get; set; }
    public int PositionSeconds { get; set; }
    public int DurationSeconds { get; set; }
}
