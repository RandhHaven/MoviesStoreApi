using AutoMapper;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;

public sealed class SeriesDto : ContentDetailDto, IMapFrom<Series>
{
    public int? EndYear { get; set; }
    public bool Ongoing { get; set; }
    public IList<SeasonDto> Seasons { get; set; } = new List<SeasonDto>();

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Series, SeriesDto>()
            .ForMember(d => d.Genres, opt => opt.MapFrom(s => s.Genres.Select(g => g.Genre)))
            .ForMember(d => d.Credits, opt => opt.MapFrom(s => s.Credits.OrderBy(c => c.Order)))
            .ForMember(d => d.Seasons, opt => opt.MapFrom(s => s.Seasons.OrderBy(x => x.Number)));
    }
}
