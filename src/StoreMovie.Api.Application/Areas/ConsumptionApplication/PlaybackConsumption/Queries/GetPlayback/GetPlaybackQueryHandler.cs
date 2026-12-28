using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Queries.GetPlayback;

public sealed class GetPlaybackQueryHandler : IRequestHandler<GetPlaybackQuery, PlaybackDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;

    public GetPlaybackQueryHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService, IDateTime dateTime)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
    }

    public async Task<PlaybackDto> Handle(GetPlaybackQuery request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);
        var content = await _context.GetPlayableContentAsync(profile, request.ContentId, request.EpisodeId, cancellationToken);

        var plan = await _context.GetCurrentPlanAsync(profile.AccountId, _dateTime.Now, cancellationToken)
            ?? throw new ForbiddenAccessException();

        var title = request.EpisodeId is null
            ? content.Title
            : await _context.Episodes.Where(e => e.Id == request.EpisodeId).Select(e => e.Title).SingleAsync(cancellationToken);

        var resumePosition = await _context.WatchProgresses
            .Where(w => w.ProfileId == profile.Id && w.ContentId == content.Id && w.EpisodeId == request.EpisodeId && !w.Completed)
            .Select(w => w.PositionSeconds)
            .SingleOrDefaultAsync(cancellationToken);

        // El plan limita solo la calidad de los videos; tráileres, subtítulos y audios se entregan siempre.
        var assets = await _context.MediaAssets
            .AsNoTracking()
            .Where(m => m.ContentId == request.ContentId && m.EpisodeId == request.EpisodeId && m.Active
                && (m.AssetType != MediaAssetType.Video || m.Quality <= plan.MaxQuality))
            .OrderBy(m => m.AssetType)
            .ThenBy(m => m.Quality)
            .ThenBy(m => m.Language)
            .ProjectTo<MediaAssetDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PlaybackDto
        {
            ContentId = content.Id,
            EpisodeId = request.EpisodeId,
            Title = title,
            ResumePositionSeconds = resumePosition,
            Assets = assets
        };
    }
}
