using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.UpdatePlan;

public sealed class UpdatePlanCommandHandler : IRequestHandler<UpdatePlanCommand, SubscriptionPlanDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdatePlanCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<SubscriptionPlanDto> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.SubscriptionPlans.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(SubscriptionPlan), request.Id);
        }

        request.ApplyTo(entity);
        await PlanCodeRules.SaveChangesAsync(_context, entity.Code, entity.Id, cancellationToken);

        return _mapper.Map<SubscriptionPlanDto>(entity);
    }
}
