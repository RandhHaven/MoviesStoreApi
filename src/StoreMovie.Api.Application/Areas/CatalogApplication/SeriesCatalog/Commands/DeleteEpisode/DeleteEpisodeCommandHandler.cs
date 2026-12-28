using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.DeleteEpisode;

public sealed class DeleteEpisodeCommandHandler : IRequestHandler<DeleteEpisodeCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public DeleteEpisodeCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(DeleteEpisodeCommand request, CancellationToken cancellationToken)
    {
        // Se cargan los MediaAssets para que EF los borre (ClientCascade).
        var entity = await _context.Episodes
            .Include(e => e.MediaAssets)
            .SingleOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Episode), request.Id);
        }

        // El progreso de los perfiles sobre el episodio tampoco se borra en cascada desde la base (ClientCascade).
        var watchProgresses = await _context.WatchProgresses
            .Where(w => w.EpisodeId == entity.Id)
            .ToListAsync(cancellationToken);

        _context.WatchProgresses.RemoveRange(watchProgresses);
        _context.Episodes.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
