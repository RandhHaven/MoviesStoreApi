using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.DeleteContentRating;

public sealed class DeleteContentRatingCommandHandler : IRequestHandler<DeleteContentRatingCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteContentRatingCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<Guid> Handle(DeleteContentRatingCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);

        var rating = await _context.ContentRatings
            .SingleOrDefaultAsync(r => r.ProfileId == profile.Id && r.ContentId == request.ContentId, cancellationToken)
            ?? throw new NotFoundException(nameof(ContentRating), request.ContentId);

        _context.ContentRatings.Remove(rating);
        await _context.SaveChangesAsync(cancellationToken);

        return request.ContentId;
    }
}
