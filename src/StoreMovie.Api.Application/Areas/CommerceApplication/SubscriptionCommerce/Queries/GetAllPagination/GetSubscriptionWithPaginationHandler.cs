using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetAllPagination;

public sealed class GetSubscriptionWithPaginationHandler : IRequestHandler<GetSubscriptionWithPagination, PaginatedList<SubscriptionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly IDateTime _dateTime;

    public GetSubscriptionWithPaginationHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, IDateTime dateTime)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
    }

    public async Task<PaginatedList<SubscriptionDto>> Handle(GetSubscriptionWithPagination request, CancellationToken cancellationToken)
    {
        var now = _dateTime.Now;
        var query = _context.Subscriptions.AsNoTracking();

        if (request.OnlyCurrent)
        {
            query = query.CurrentOn(now);
        }

        if (request.PlanId.HasValue)
        {
            query = query.Where(s => s.PlanId == request.PlanId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var accountIds = _identityService.SearchUserIds(request.Search.Trim());
            query = query.Where(s => accountIds.Contains(s.AccountId));
        }

        var page = await query
            .OrderByDescending(s => s.StartDate)
            .ThenBy(s => s.Id)
            .ProjectTo<SubscriptionDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);

        var userNames = await _identityService.GetUserNamesAsync(page.Items.Select(s => s.AccountId).Distinct().ToList(), cancellationToken);

        foreach (var item in page.Items)
        {
            item.WithValidityOn(now);
            item.UserName = userNames.TryGetValue(item.AccountId, out var userName) ? userName : null;
        }

        return page;
    }
}
