using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.UpdateContentRating;

public sealed class UpdateContentRatingCommandHandler : IRequestHandler<UpdateContentRatingCommand, ContentRatingDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateContentRatingCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ContentRatingDto> Handle(UpdateContentRatingCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);
        await _context.GetAvailableContentAsync(profile, request.ContentId, cancellationToken);

        var rating = await FindAsync(request, cancellationToken);

        if (rating is null)
        {
            rating = new ContentRating { ProfileId = profile.Id, ContentId = request.ContentId };
            Apply(request, rating);
            _context.ContentRatings.Add(rating);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Otra petición creó la valoración entre la consulta y el guardado: se descarta la nueva y se actualiza esa.
                _context.ContentRatings.Remove(rating);
                rating = await FindAsync(request, cancellationToken);

                if (rating is null)
                {
                    throw;
                }

                Apply(request, rating);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
        else
        {
            Apply(request, rating);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return await _context.ContentRatings
            .AsNoTracking()
            .Where(r => r.Id == rating.Id)
            .ProjectTo<ContentRatingDto>(_mapper.ConfigurationProvider)
            .SingleAsync(cancellationToken);
    }

    private Task<ContentRating?> FindAsync(UpdateContentRatingCommand request, CancellationToken cancellationToken)
    {
        return _context.ContentRatings
            .SingleOrDefaultAsync(r => r.ProfileId == request.ProfileId && r.ContentId == request.ContentId, cancellationToken);
    }

    private static void Apply(UpdateContentRatingCommand request, ContentRating rating)
    {
        rating.Score = request.Score;
        // Una reseña en blanco se guarda como "sin reseña".
        rating.Review = string.IsNullOrWhiteSpace(request.Review) ? null : request.Review.Trim();
    }
}
