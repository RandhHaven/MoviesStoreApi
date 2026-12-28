using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;

/// <summary>
/// Campos comunes a los comandos de alta y modificación de planes.
/// </summary>
public interface IPlanCommand
{
    string Code { get; }
    string Name { get; }
    string? Description { get; }
    decimal Price { get; }
    string Currency { get; }
    int BillingPeriodMonths { get; }
    MediaQuality MaxQuality { get; }
    int MaxProfiles { get; }
    Guid? ProductCategoryId { get; }
    bool Active { get; }
}
