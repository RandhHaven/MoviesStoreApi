using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;

/// <summary>
/// Vista resumida de una película o serie para listados y navegación del catálogo.
/// </summary>
public sealed class ContentSummaryDto : IMapFrom<Content>
{
    public Guid Id { get; set; }
    public ContentType ContentType { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public AgeRating AgeRating { get; set; }
    public string? PosterUrl { get; set; }
    public bool Published { get; set; }
    public IList<string> Genres { get; set; } = new List<string>();

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Content, ContentSummaryDto>()
            .ForMember(d => d.Genres, opt => opt.MapFrom(s => s.Genres.Select(g => g.Genre.Name)));
    }
}
