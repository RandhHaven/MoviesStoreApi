using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;

/// <summary>
/// Crea un perfil en la cuenta del usuario autenticado.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class CreateProfileCommand : IRequest<Guid>, IProfileCommand
{
    public string Name { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public bool IsKids { get; set; }
    public AgeRating MaxAgeRating { get; set; } = AgeRating.Plus18;
    public string? Language { get; set; }
}
