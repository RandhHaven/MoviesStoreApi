using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;

public sealed class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreatePlanCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        var entity = new SubscriptionPlan();
        request.ApplyTo(entity);

        _context.SubscriptionPlans.Add(entity);
        await PlanCodeRules.SaveChangesAsync(_context, entity.Code, entity.Id, cancellationToken);

        return entity.Id;
    }
}
