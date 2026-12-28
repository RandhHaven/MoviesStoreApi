using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Dto;

public sealed class ProfileDto : IMapFrom<AccountProfile>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public bool IsKids { get; set; }
    public AgeRating MaxAgeRating { get; set; }
    public string? Language { get; set; }
}
