using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetAllPagination;

public sealed class GetWatchHistoryWithPaginationHandler : IRequestHandler<GetWatchHistoryWithPagination, PaginatedList<WatchProgressDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetWatchHistoryWithPaginationHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<PaginatedList<WatchProgressDto>> Handle(GetWatchHistoryWithPagination request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);

        var availableIds = _context.Contents.AvailableFor(profile).Select(c => c.Id);

        return await _context.WatchProgresses
            .AsNoTracking()
            .Where(w => w.ProfileId == profile.Id && availableIds.Contains(w.ContentId))
            .OrderByDescending(w => w.LastWatchedAt)
            .ThenBy(w => w.Id)
            .ProjectTo<WatchProgressDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
