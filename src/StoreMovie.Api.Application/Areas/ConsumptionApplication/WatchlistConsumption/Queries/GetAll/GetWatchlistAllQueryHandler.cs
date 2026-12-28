using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Queries.GetAll;

public sealed class GetWatchlistAllQueryHandler : IRequestHandler<GetWatchlistAllQuery, GenericObjectDto<ContentSummaryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetWatchlistAllQueryHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<GenericObjectDto<ContentSummaryDto>> Handle(GetWatchlistAllQuery request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);

        var contentIds = _context.WatchlistItems
            .Where(w => w.ProfileId == profile.Id)
            .Select(w => w.ContentId);

        var contents = await _context.Contents
            .AsNoTracking()
            .AvailableFor(profile)
            .Where(c => contentIds.Contains(c.Id))
            .ProjectTo<ContentSummaryDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        // El orden de agregado se aplica en memoria: la lista de un perfil es corta.
        var addedAt = await _context.WatchlistItems
            .AsNoTracking()
            .Where(w => w.ProfileId == profile.Id)
            .ToDictionaryAsync(w => w.ContentId, w => w.DateCreated, cancellationToken);

        return new GenericObjectDto<ContentSummaryDto>
        {
            List = contents
                .OrderByDescending(c => addedAt[c.Id])
                .ThenBy(c => c.Title)
                .ToList()
        };
    }
}
