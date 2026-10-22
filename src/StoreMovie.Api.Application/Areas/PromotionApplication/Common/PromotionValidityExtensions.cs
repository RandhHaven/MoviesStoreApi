namespace StoreMovie.Api.Application.Areas.PromotionApplication.Common;

using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Configuration;

/// <summary>
/// Regla de vigencia: activa y con la fecha dentro del rango [inicio, fin]. Un extremo vacío no limita.
/// Se compara por día, así una promoción que termina el 30 sigue vigente durante todo el 30.
/// </summary>
public static class PromotionValidityExtensions
{
    public static IQueryable<Promotion> ValidOn(this IQueryable<Promotion> query, DateTime date)
    {
        var day = date.Date;
        var nextDay = day.AddDays(1);

        return query.Where(p => p.Active
            && (p.EffectiveDate == null || p.EffectiveDate < nextDay)
            && (p.EndDate == null || p.EndDate >= day));
    }

    /// <summary>
    /// Líneas vigentes de promociones vigentes: se exigen ambas vigencias.
    /// </summary>
    public static IQueryable<PromotionConfigure> ValidOn(this IQueryable<PromotionConfigure> query, DateTime date)
    {
        var day = date.Date;
        var nextDay = day.AddDays(1);

        return query.Where(pc => pc.Active
            && (pc.InitDate == null || pc.InitDate < nextDay)
            && (pc.EndDate == null || pc.EndDate >= day)
            && pc.Promotion.Active
            && (pc.Promotion.EffectiveDate == null || pc.Promotion.EffectiveDate < nextDay)
            && (pc.Promotion.EndDate == null || pc.Promotion.EndDate >= day));
    }
}
