using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.UpdateContentRating;

/// <summary>
/// Crea o reemplaza la valoración del perfil sobre un contenido: hay una sola por perfil y contenido (RN-10).
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class UpdateContentRatingCommand : IRequest<ContentRatingDto>
{
    public Guid ProfileId { get; set; }
    public Guid ContentId { get; set; }

    /// <summary>Puntaje de 1 a 5.</summary>
    public int Score { get; set; }

    public string? Review { get; set; }
}
