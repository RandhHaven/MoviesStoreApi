using MediatR;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContentCredit;

public sealed class DeleteContentCreditCommandHandler : IRequestHandler<DeleteContentCreditCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public DeleteContentCreditCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(DeleteContentCreditCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ContentCredits.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null || entity.ContentId != request.ContentId)
        {
            throw new NotFoundException(nameof(ContentCredit), request.Id);
        }

        _context.ContentCredits.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
