using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;

/// <summary>
/// Valoración de un perfil. En el listado público del contenido solo se identifica por el nombre del perfil.
/// </summary>
public sealed class ContentRatingDto : IMapFrom<ContentRating>
{
    public Guid ContentId { get; set; }
    public string ProfileName { get; set; } = string.Empty;
    public int Score { get; set; }
    public string? Review { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime? LastDateModified { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<ContentRating, ContentRatingDto>()
            .ForMember(d => d.ProfileName, opt => opt.MapFrom(s => s.Profile.Name));
    }
}
