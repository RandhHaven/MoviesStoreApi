using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Queries.GetPlayback;

/// <summary>
/// Archivos para reproducir una película (<see cref="ContentId"/>) o un episodio (<see cref="EpisodeId"/>).
/// Exige una suscripción vigente (RN-11).
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetPlaybackQuery : IRequest<PlaybackDto>
{
    public Guid ProfileId { get; set; }
    public Guid? ContentId { get; set; }
    public Guid? EpisodeId { get; set; }
}
