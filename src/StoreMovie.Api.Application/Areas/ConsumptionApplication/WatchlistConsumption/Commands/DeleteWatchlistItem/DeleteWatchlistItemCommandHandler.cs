using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchlistConsumption.Commands.DeleteWatchlistItem;

public sealed class DeleteWatchlistItemCommandHandler : IRequestHandler<DeleteWatchlistItemCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteWatchlistItemCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<Guid> Handle(DeleteWatchlistItemCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.GetOwnProfileAsync(_currentUserService, request.ProfileId, cancellationToken);

        var item = await _context.WatchlistItems.FindAsync(new object[] { profile.Id, request.ContentId }, cancellationToken);

        if (item is not null)
        {
            _context.WatchlistItems.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return request.ContentId;
    }
}
