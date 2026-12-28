using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreatePlanCommand : IRequest<Guid>, IPlanCommand
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "ARS";
    public int BillingPeriodMonths { get; set; } = 1;
    public MediaQuality MaxQuality { get; set; }
    public int MaxProfiles { get; set; }
    public Guid? ProductCategoryId { get; set; }
    public bool Active { get; set; } = true;
}
