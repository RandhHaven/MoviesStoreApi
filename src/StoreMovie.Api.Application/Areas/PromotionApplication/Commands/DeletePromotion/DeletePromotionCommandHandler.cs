namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.DeletePromotion;

using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

internal sealed class DeletePromotionCommandHandler : IRequestHandler<DeletePromotionCommand, Guid?>
{
    private readonly IApplicationDbContext context;

    public DeletePromotionCommandHandler(IApplicationDbContext _context)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
    }

    public async Task<Guid?> Handle(DeletePromotionCommand request, CancellationToken cancellationToken)
    {
        var entityDelete = await context.Promotions
               .Where(x => x.Id == request.Id)
               .SingleOrDefaultAsync(cancellationToken);


        if (Equals(entityDelete, null))
        {
            throw new NotFoundException($"Error Delete Promotion {nameof(Promotion)} - {request.Id}");
        }

        context.Promotions.Remove(entityDelete);

        await context.SaveChangesAsync(cancellationToken);

        return entityDelete.Id;
    }
}