using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;

public sealed class SubscriptionPlanDto : IMapFrom<SubscriptionPlan>
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int BillingPeriodMonths { get; set; }
    public MediaQuality MaxQuality { get; set; }
    public int MaxProfiles { get; set; }
    public Guid? ProductCategoryId { get; set; }
    public bool Active { get; set; }
}
