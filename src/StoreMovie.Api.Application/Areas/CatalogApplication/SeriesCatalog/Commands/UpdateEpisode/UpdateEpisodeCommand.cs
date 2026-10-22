using MediatR;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateEpisode;

[Authorize(Roles = Roles.Administrator)]
public sealed class UpdateEpisodeCommand : IRequest<EpisodeDto>
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? ThumbnailUrl { get; set; }
}
