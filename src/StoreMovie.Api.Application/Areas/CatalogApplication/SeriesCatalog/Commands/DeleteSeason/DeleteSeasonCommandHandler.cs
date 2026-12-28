using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteSeason;

public sealed class DeleteSeasonCommandHandler : IRequestHandler<DeleteSeasonCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public DeleteSeasonCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(DeleteSeasonCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Seasons.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Season), request.Id);
        }

        // Los episodios se borran en cascada desde la base, pero sus MediaAssets y el progreso de los perfiles
        // no (ClientCascade), así que se eliminan explícitamente antes.
        var mediaAssets = await _context.MediaAssets
            .Where(m => m.Episode != null && m.Episode.SeasonId == entity.Id)
            .ToListAsync(cancellationToken);
        var watchProgresses = await _context.WatchProgresses
            .Where(w => w.Episode != null && w.Episode.SeasonId == entity.Id)
            .ToListAsync(cancellationToken);

        _context.MediaAssets.RemoveRange(mediaAssets);
        _context.WatchProgresses.RemoveRange(watchProgresses);
        _context.Seasons.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
