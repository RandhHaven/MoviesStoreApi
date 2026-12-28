using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetContinueWatching;

public sealed class GetContinueWatchingQueryHandler : IRequestHandler<GetContinueWatchingQuery, GenericObjectDto<WatchProgressDto>>
{
    public const int MaxItems = 20;

    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetContinueWatchingQueryHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<GenericObjectDto<WatchProgressDto>> Handle(GetContinueWatchingQuery request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);

        var availableIds = _context.Contents.AvailableFor(profile).Select(c => c.Id);
        var unfinished = _context.WatchProgresses
            .AsNoTracking()
            .Where(w => w.ProfileId == profile.Id && !w.Completed);

        return new GenericObjectDto<WatchProgressDto>
        {
            List = await unfinished
                .Where(w => availableIds.Contains(w.ContentId))
                // De cada serie queda solo el episodio sin terminar que se vio más tarde.
                .Where(w => !unfinished.Any(o => o.ContentId == w.ContentId && o.LastWatchedAt > w.LastWatchedAt))
                .OrderByDescending(w => w.LastWatchedAt)
                .Take(MaxItems)
                .ProjectTo<WatchProgressDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
