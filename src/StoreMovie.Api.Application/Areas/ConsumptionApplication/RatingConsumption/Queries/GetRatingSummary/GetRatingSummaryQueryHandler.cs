using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetRatingSummary;

public sealed class GetRatingSummaryQueryHandler : IRequestHandler<GetRatingSummaryQuery, RatingSummaryDto>
{
    private readonly IApplicationDbContext _context;

    public GetRatingSummaryQueryHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<RatingSummaryDto> Handle(GetRatingSummaryQuery request, CancellationToken cancellationToken)
    {
        if (!await _context.Contents.AnyAsync(c => c.Id == request.ContentId && c.Published, cancellationToken))
        {
            throw new NotFoundException(ContentAvailabilityExtensions.ContentEntityName, request.ContentId);
        }

        var scores = _context.ContentRatings.Where(r => r.ContentId == request.ContentId);
        var count = await scores.CountAsync(cancellationToken);
        // El promedio se calcula en decimal para que el redondeo a un decimal no dependa del motor.
        decimal? average = count == 0 ? null : await scores.AverageAsync(r => (decimal)r.Score, cancellationToken);

        return new RatingSummaryDto
        {
            ContentId = request.ContentId,
            AverageScore = average is null ? null : Math.Round(average.Value, 1, MidpointRounding.AwayFromZero),
            RatingCount = count
        };
    }
}
