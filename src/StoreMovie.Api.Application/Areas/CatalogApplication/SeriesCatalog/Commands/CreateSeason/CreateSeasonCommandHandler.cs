using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeason;

public sealed class CreateSeasonCommandHandler : IRequestHandler<CreateSeasonCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateSeasonCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateSeasonCommand request, CancellationToken cancellationToken)
    {
        var entity = new Season
        {
            SeriesId = request.SeriesId,
            Number = request.Number,
            Title = request.Title,
            Synopsis = request.Synopsis,
            ReleaseDate = request.ReleaseDate
        };

        _context.Seasons.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
