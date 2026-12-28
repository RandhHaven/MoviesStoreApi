using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Commands.UpdateWatchProgress;

public sealed class UpdateWatchProgressCommandHandler : IRequestHandler<UpdateWatchProgressCommand, WatchProgressDto>
{
    /// <summary>
    /// Porcentaje de la duración a partir del cual se considera visto (RN-08).
    /// </summary>
    public const int CompletedPercentage = 90;

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;
    private readonly IMapper _mapper;

    public UpdateWatchProgressCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService, IDateTime dateTime, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<WatchProgressDto> Handle(UpdateWatchProgressCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);
        var content = await _context.GetPlayableContentAsync(profile, request.ContentId, request.EpisodeId, cancellationToken);
        var contentId = content.Id;

        var progress = await FindAsync(profile.Id, contentId, request.EpisodeId, cancellationToken);

        if (progress is null)
        {
            progress = new WatchProgress { ProfileId = profile.Id, ContentId = contentId, EpisodeId = request.EpisodeId };
            Apply(request, progress);
            _context.WatchProgresses.Add(progress);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Otra petición creó el progreso entre la consulta y el guardado: se descarta el nuevo y se actualiza ese.
                _context.WatchProgresses.Remove(progress);
                progress = await FindAsync(profile.Id, contentId, request.EpisodeId, cancellationToken);

                if (progress is null)
                {
                    throw;
                }

                Apply(request, progress);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        else
        {
            Apply(request, progress);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return await _context.WatchProgresses
            .AsNoTracking()
            .Where(w => w.Id == progress.Id)
            .ProjectTo<WatchProgressDto>(_mapper.ConfigurationProvider)
            .SingleAsync(cancellationToken);
    }

    private Task<WatchProgress?> FindAsync(Guid profileId, Guid contentId, Guid? episodeId, CancellationToken cancellationToken)
    {
        return _context.WatchProgresses
            .SingleOrDefaultAsync(w => w.ProfileId == profileId && w.ContentId == contentId && w.EpisodeId == episodeId, cancellationToken);
    }

    private void Apply(UpdateWatchProgressCommand request, WatchProgress progress)
    {
        progress.PositionSeconds = request.PositionSeconds;
        progress.DurationSeconds = request.DurationSeconds;
        progress.Completed = request.PositionSeconds * 100L >= request.DurationSeconds * (long)CompletedPercentage;
        progress.LastWatchedAt = _dateTime.Now;
    }
}
