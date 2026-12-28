using MediatR;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.DeletePlan;

public sealed class DeletePlanCommandHandler : IRequestHandler<DeletePlanCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public DeletePlanCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(DeletePlanCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.SubscriptionPlans.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(SubscriptionPlan), request.Id);
        }

        _context.SubscriptionPlans.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
