using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;

/// <summary>
/// Campos comunes a los comandos de alta y modificación de perfiles.
/// </summary>
public interface IProfileCommand
{
    string Name { get; }
    string? AvatarUrl { get; }
    bool IsKids { get; }
    AgeRating MaxAgeRating { get; }
    string? Language { get; }
}
