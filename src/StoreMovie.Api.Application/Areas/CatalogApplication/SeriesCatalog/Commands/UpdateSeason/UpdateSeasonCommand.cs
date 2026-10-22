using MediatR;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeason;

[Authorize(Roles = Roles.Administrator)]
public sealed class UpdateSeasonCommand : IRequest<SeasonDto>
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public string? Title { get; set; }
    public string? Synopsis { get; set; }
    public DateTime? ReleaseDate { get; set; }
}
