using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.DeleteProfile;

public sealed class DeleteProfileCommandHandler : IRequestHandler<DeleteProfileCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<Guid> Handle(DeleteProfileCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.GetOwnProfileAsync(_currentUserService, request.Id, cancellationToken);

        // La lista, el progreso y las valoraciones del perfil se borran en cascada desde la base.
        _context.Profiles.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
