using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;

public sealed class CreateProfileCommandHandler : IRequestHandler<CreateProfileCommand, Guid>
{
    /// <summary>
    /// Perfiles de una cuenta sin suscripción vigente; con suscripción, el límite es el MaxProfiles del plan (RN-01).
    /// Los perfiles que ya existen se conservan aunque el plan nuevo permita menos.
    /// </summary>
    public const int MaxProfilesWithoutSubscription = 1;
    public const string ProfileLimitMessage = "The account has reached the maximum number of profiles.";

    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;

    public CreateProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService, IDateTime dateTime)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
    }

    public async Task<Guid> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
    {
        // [Authorize(Roles = Consumer)] garantiza que hay usuario autenticado.
        var accountId = _currentUserService.UserId!;

        var plan = await _context.GetCurrentPlanAsync(accountId, _dateTime.Now, cancellationToken);
        var maxProfiles = plan?.MaxProfiles ?? MaxProfilesWithoutSubscription;
        var profileCount = await _context.Profiles.CountAsync(p => p.AccountId == accountId, cancellationToken);

        if (profileCount >= maxProfiles)
        {
            throw new ValidationException(new[] { new ValidationFailure(ProfileAccessExtensions.ProfileEntityName, ProfileLimitMessage) });
        }

        var entity = new AccountProfile { AccountId = accountId };
        request.ApplyTo(entity);

        _context.Profiles.Add(entity);
        await ProfileNameRules.SaveChangesAsync(_context, accountId, entity.Name, entity.Id, cancellationToken);

        return entity.Id;
    }
}
