using MediatR;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.UpdateContentPublished;

public sealed class UpdateContentPublishedCommandHandler : IRequestHandler<UpdateContentPublishedCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public UpdateContentPublishedCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(UpdateContentPublishedCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Contents.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Content), request.Id);
        }

        entity.Published = request.Published;
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
