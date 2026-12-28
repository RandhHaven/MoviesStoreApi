using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;

/// <summary>
/// Progreso de un perfil. En una serie, <see cref="Title"/> es el de la serie y los datos del episodio van aparte;
/// en una película, los datos del episodio son null.
/// </summary>
public sealed class WatchProgressDto : IMapFrom<WatchProgress>
{
    public Guid ContentId { get; set; }
    public ContentType ContentType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? PosterUrl { get; set; }
    public Guid? EpisodeId { get; set; }
    public int? SeasonNumber { get; set; }
    public int? EpisodeNumber { get; set; }
    public string? EpisodeTitle { get; set; }
    public int PositionSeconds { get; set; }
    public int DurationSeconds { get; set; }
    public bool Completed { get; set; }
    public DateTime LastWatchedAt { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<WatchProgress, WatchProgressDto>()
            .ForMember(d => d.ContentType, opt => opt.MapFrom(s => s.Content.ContentType))
            .ForMember(d => d.Title, opt => opt.MapFrom(s => s.Content.Title))
            .ForMember(d => d.PosterUrl, opt => opt.MapFrom(s => s.Content.PosterUrl))
            .ForMember(d => d.SeasonNumber, opt => opt.MapFrom(s => s.Episode != null ? (int?)s.Episode.Season.Number : null))
            .ForMember(d => d.EpisodeNumber, opt => opt.MapFrom(s => s.Episode != null ? (int?)s.Episode.Number : null))
            .ForMember(d => d.EpisodeTitle, opt => opt.MapFrom(s => s.Episode != null ? s.Episode.Title : null));
    }
}
