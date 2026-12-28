using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.DeleteProfile;

/// <summary>
/// Borra un perfil de la cuenta del usuario autenticado, con su lista, su progreso y sus valoraciones.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class DeleteProfileCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
