using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContent;

public sealed class DeleteContentCommandHandler : IRequestHandler<DeleteContentCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public DeleteContentCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(DeleteContentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Contents.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Content), request.Id);
        }

        // Géneros, créditos, temporadas, episodios y assets de la película se borran en cascada
        // desde la base, igual que la lista, el progreso y las valoraciones de los perfiles. Los assets de los
        // episodios y el progreso por episodio no (ClientCascade), así que se eliminan antes.
        var episodeAssets = await _context.MediaAssets
            .Where(m => m.Episode != null && m.Episode.Season.SeriesId == entity.Id)
            .ToListAsync(cancellationToken);
        var episodeProgresses = await _context.WatchProgresses
            .Where(w => w.EpisodeId != null && w.ContentId == entity.Id)
            .ToListAsync(cancellationToken);

        _context.MediaAssets.RemoveRange(episodeAssets);
        _context.WatchProgresses.RemoveRange(episodeProgresses);
        _context.Contents.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
