namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.DeletePromotion;

using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

internal sealed class DeletePromotionCommandHandler : IRequestHandler<DeletePromotionCommand, Guid?>
{
    private readonly IApplicationDbContext context;
    private readonly ILogger<DeletePromotionCommandHandler> logger;

    public DeletePromotionCommandHandler(IApplicationDbContext _context, ILogger<DeletePromotionCommandHandler> _logger)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        logger = _logger ?? throw new ArgumentNullException(nameof(_logger));
    }

    public async Task<Guid?> Handle(DeletePromotionCommand request, CancellationToken cancellationToken)
    {
        try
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
        catch (Exception ex)
        {
            logger.LogError(ex.Message, ex);
        }
        return Guid.Empty;
    }
}