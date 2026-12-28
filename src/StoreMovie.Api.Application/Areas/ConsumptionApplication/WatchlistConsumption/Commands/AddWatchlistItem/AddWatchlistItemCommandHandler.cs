using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.AddWatchlistItem;

public sealed class AddWatchlistItemCommandHandler : IRequestHandler<AddWatchlistItemCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public AddWatchlistItemCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<Guid> Handle(AddWatchlistItemCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);
        await _context.GetAvailableContentAsync(profile, request.ContentId, cancellationToken);

        if (await IsInWatchlistAsync(request, cancellationToken))
        {
            return request.ContentId;
        }

        _context.WatchlistItems.Add(new WatchlistItem { ProfileId = profile.Id, ContentId = request.ContentId });

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Otra petición lo agregó entre la consulta y el guardado (doble clic): el resultado es el mismo.
            if (!await IsInWatchlistAsync(request, CancellationToken.None))
            {
                throw;
            }
        }

        return request.ContentId;
    }

    private Task<bool> IsInWatchlistAsync(AddWatchlistItemCommand request, CancellationToken cancellationToken)
    {
        return _context.WatchlistItems
            .AsNoTracking()
            .AnyAsync(w => w.ProfileId == request.ProfileId && w.ContentId == request.ContentId, cancellationToken);
    }
}
