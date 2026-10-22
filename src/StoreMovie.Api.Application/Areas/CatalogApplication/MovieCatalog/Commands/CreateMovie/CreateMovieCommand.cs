using MediatR;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.CreateMovie;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreateMovieCommand : IRequest<Guid>, IContentCommand
{
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string? Synopsis { get; set; }
    public int ReleaseYear { get; set; }
    public AgeRating AgeRating { get; set; }
    public string? OriginalLanguage { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public string? TrailerUrl { get; set; }
    public Guid? CountryId { get; set; }
    public IList<Guid> GenreIds { get; set; } = new List<Guid>();
    public int DurationMinutes { get; set; }
}
