using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateEpisode;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreateEpisodeCommand : IRequest<Guid>
{
    public Guid SeasonId { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? ThumbnailUrl { get; set; }
}
