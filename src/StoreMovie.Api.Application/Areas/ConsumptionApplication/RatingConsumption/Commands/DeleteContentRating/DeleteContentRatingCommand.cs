using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.DeleteContentRating;

/// <summary>
/// Borra la valoración del perfil sobre un contenido.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class DeleteContentRatingCommand : IRequest<Guid>
{
    public Guid ProfileId { get; set; }
    public Guid ContentId { get; set; }
}
