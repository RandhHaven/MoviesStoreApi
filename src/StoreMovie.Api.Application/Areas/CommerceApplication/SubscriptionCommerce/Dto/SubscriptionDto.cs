using AutoMapper;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;

public sealed class SubscriptionDto : IMapFrom<Subscription>
{
    public Guid Id { get; set; }
    public string AccountId { get; set; } = string.Empty;

    /// <summary>
    /// Solo se informa en la consulta de administración.
    /// </summary>
    public string? UserName { get; set; }
    public SubscriptionPlanDto Plan { get; set; } = null!;
    public SubscriptionStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime CurrentPeriodEnd { get; set; }

    /// <summary>
    /// Depende de la fecha de la consulta: la completa <see cref="WithValidityOn"/>.
    /// </summary>
    public bool IsCurrent { get; set; }
    public DateTime? CanceledAt { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Subscription, SubscriptionDto>()
            .ForMember(d => d.UserName, opt => opt.Ignore())
            .ForMember(d => d.IsCurrent, opt => opt.Ignore());
    }

    public SubscriptionDto WithValidityOn(DateTime date)
    {
        IsCurrent = CurrentPeriodEnd.IsCurrentOn(date);
        return this;
    }
}
