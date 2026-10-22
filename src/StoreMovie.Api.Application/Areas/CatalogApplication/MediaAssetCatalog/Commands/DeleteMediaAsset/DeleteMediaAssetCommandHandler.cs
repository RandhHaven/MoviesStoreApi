using MediatR;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.DeleteMediaAsset;

public sealed class DeleteMediaAssetCommandHandler : IRequestHandler<DeleteMediaAssetCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public DeleteMediaAssetCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(DeleteMediaAssetCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.MediaAssets.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(MediaAsset), request.Id);
        }

        _context.MediaAssets.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
