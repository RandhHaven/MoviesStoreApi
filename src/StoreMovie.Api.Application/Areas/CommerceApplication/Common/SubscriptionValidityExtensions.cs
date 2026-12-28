using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

/// <summary>
/// Regla de vigencia (RN-14): hoy no supera el último día pagado. Se compara por día, como en
/// <c>PromotionValidityExtensions</c>, y no depende de si la renovación está cancelada.
/// </summary>
public static class SubscriptionValidityExtensions
{
    public static IQueryable<Subscription> CurrentOn(this IQueryable<Subscription> query, DateTime date)
    {
        var day = date.Date;

        return query.Where(s => s.CurrentPeriodEnd >= day);
    }

    public static bool IsCurrentOn(this DateTime currentPeriodEnd, DateTime date)
    {
        return currentPeriodEnd >= date.Date;
    }

    /// <summary>
    /// Plan de la suscripción vigente de la cuenta, aunque ya no admita altas (RN-13); null si no tiene ninguna.
    /// </summary>
    public static async Task<SubscriptionPlan?> GetCurrentPlanAsync(
        this IApplicationDbContext context,
        string accountId,
        DateTime date,
        CancellationToken cancellationToken)
    {
        return await context.Subscriptions
            .AsNoTracking()
            .CurrentOn(date)
            .Where(s => s.AccountId == accountId)
            .OrderByDescending(s => s.CurrentPeriodEnd)
            .Select(s => s.Plan)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Última suscripción de la cuenta del usuario actual, vigente o vencida, trackeada y con su plan.
    /// </summary>
    public static async Task<Subscription> GetOwnSubscriptionAsync(
        this IApplicationDbContext context,
        ICurrentUserService currentUserService,
        CancellationToken cancellationToken)
    {
        var accountId = currentUserService.UserId;

        return await context.Subscriptions
            .Include(s => s.Plan)
            .Where(s => s.AccountId == accountId)
            .OrderByDescending(s => s.CurrentPeriodEnd)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Subscription), accountId!);
    }
}
