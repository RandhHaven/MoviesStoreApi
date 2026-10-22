using AutoMapper;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Dto;

public sealed class MovieDto : ContentDetailDto, IMapFrom<Movie>
{
    public int DurationMinutes { get; set; }
    public IList<MediaAssetDto> MediaAssets { get; set; } = new List<MediaAssetDto>();

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Movie, MovieDto>()
            .ForMember(d => d.Genres, opt => opt.MapFrom(s => s.Genres.Select(g => g.Genre)))
            .ForMember(d => d.Credits, opt => opt.MapFrom(s => s.Credits.OrderBy(c => c.Order)));
    }
}
