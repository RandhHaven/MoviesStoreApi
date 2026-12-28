using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetAll;

public sealed class GetPlanAllQueryHandler : IRequestHandler<GetPlanAllQuery, GenericObjectDto<SubscriptionPlanDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetPlanAllQueryHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<GenericObjectDto<SubscriptionPlanDto>> Handle(GetPlanAllQuery request, CancellationToken cancellationToken)
    {
        var query = _context.SubscriptionPlans.AsNoTracking();

        if (request.OnlyActive || !await _identityService.IsCatalogAdministratorAsync(_currentUserService))
        {
            query = query.Where(p => p.Active);
        }

        return new GenericObjectDto<SubscriptionPlanDto>
        {
            List = await query
                .OrderBy(p => p.Price)
                .ThenBy(p => p.Name)
                .ProjectTo<SubscriptionPlanDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
