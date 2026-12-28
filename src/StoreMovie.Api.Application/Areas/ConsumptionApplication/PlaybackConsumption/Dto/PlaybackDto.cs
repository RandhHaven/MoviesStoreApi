using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Dto;

public sealed class PlaybackDto
{
    /// <summary>
    /// La película o, si se reproduce un episodio, su serie.
    /// </summary>
    public Guid ContentId { get; set; }
    public Guid? EpisodeId { get; set; }

    /// <summary>
    /// Título de la película o del episodio.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Segundo desde donde retomar; 0 si el perfil no la empezó o ya la terminó.
    /// </summary>
    public int ResumePositionSeconds { get; set; }
    public IList<MediaAssetDto> Assets { get; set; } = new List<MediaAssetDto>();
}
