using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Consumption;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;

public static class ProfileAccessExtensions
{
    public const string ProfileEntityName = "Profile";

    /// <summary>
    /// Perfil de la cuenta del usuario actual, trackeado para poder modificarlo.
    /// Un perfil de otra cuenta responde igual que uno inexistente, para no revelar que existe.
    /// </summary>
    public static async Task<AccountProfile> GetOwnProfileAsync(
        this IApplicationDbContext context,
        ICurrentUserService currentUserService,
        Guid profileId,
        CancellationToken cancellationToken)
    {
        var accountId = currentUserService.UserId;

        return await context.Profiles.SingleOrDefaultAsync(p => p.Id == profileId && p.AccountId == accountId, cancellationToken)
            ?? throw new NotFoundException(ProfileEntityName, profileId);
    }
}
