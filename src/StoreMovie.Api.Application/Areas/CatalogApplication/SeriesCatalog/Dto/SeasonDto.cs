using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;

public sealed class SeasonDto : IMapFrom<Season>
{
    public Guid Id { get; set; }
    public Guid SeriesId { get; set; }
    public int Number { get; set; }
    public string? Title { get; set; }
    public string? Synopsis { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public IList<EpisodeDto> Episodes { get; set; } = new List<EpisodeDto>();

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Season, SeasonDto>()
            .ForMember(d => d.Episodes, opt => opt.MapFrom(s => s.Episodes.OrderBy(e => e.Number)));
    }
}
