using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetByFilters;

public sealed class GetPlanByIdQueryHandler : IRequestHandler<GetPlanByIdQuery, SubscriptionPlanDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetPlanByIdQueryHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<SubscriptionPlanDto> Handle(GetPlanByIdQuery request, CancellationToken cancellationToken)
    {
        var isAdministrator = await _identityService.IsCatalogAdministratorAsync(_currentUserService);

        return await _context.SubscriptionPlans
            .AsNoTracking()
            .Where(p => p.Id == request.Id && (isAdministrator || p.Active))
            .ProjectTo<SubscriptionPlanDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(SubscriptionPlan), request.Id);
    }
}
