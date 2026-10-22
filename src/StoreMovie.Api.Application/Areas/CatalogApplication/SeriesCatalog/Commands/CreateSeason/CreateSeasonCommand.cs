using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeason;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreateSeasonCommand : IRequest<Guid>
{
    public Guid SeriesId { get; set; }
    public int Number { get; set; }
    public string? Title { get; set; }
    public string? Synopsis { get; set; }
    public DateTime? ReleaseDate { get; set; }
}
