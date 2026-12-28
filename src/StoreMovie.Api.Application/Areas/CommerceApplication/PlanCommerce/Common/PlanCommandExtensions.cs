using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;

public static class PlanCommandExtensions
{
    /// <summary>
    /// Copia los campos comunes del comando al plan. El código y la moneda se guardan en mayúsculas.
    /// </summary>
    public static void ApplyTo(this IPlanCommand command, SubscriptionPlan entity)
    {
        entity.Code = PlanCodeRules.Normalize(command.Code);
        entity.Name = command.Name.Trim();
        entity.Description = command.Description;
        entity.Price = command.Price;
        entity.Currency = command.Currency.ToUpperInvariant();
        entity.BillingPeriodMonths = command.BillingPeriodMonths;
        entity.MaxQuality = command.MaxQuality;
        entity.MaxProfiles = command.MaxProfiles;
        entity.ProductCategoryId = command.ProductCategoryId;
        entity.Active = command.Active;
    }
}
