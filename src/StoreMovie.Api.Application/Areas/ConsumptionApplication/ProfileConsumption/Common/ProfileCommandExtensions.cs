using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;

public static class ProfileCommandExtensions
{
    /// <summary>
    /// Copia los campos comunes del comando al perfil. El nombre se guarda sin los espacios de los extremos.
    /// </summary>
    public static void ApplyTo(this IProfileCommand command, AccountProfile entity)
    {
        entity.Name = ProfileNameRules.Normalize(command.Name);
        entity.AvatarUrl = command.AvatarUrl;
        entity.IsKids = command.IsKids;
        entity.MaxAgeRating = command.MaxAgeRating;
        entity.Language = command.Language;
    }
}
