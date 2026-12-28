using AutoMapper;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Dto;

public sealed class PaymentDto : IMapFrom<Payment>
{
    public Guid Id { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public Guid? SubscriptionId { get; set; }
    public string PlanCode { get; set; } = string.Empty;
    public string PaymentMethodCode { get; set; } = string.Empty;
    public string? BankCode { get; set; }
    public string? PromotionName { get; set; }
    public decimal Price { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int Dues { get; set; }
    public PaymentStatus Status { get; set; }
    public string? GatewayReference { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public DateTime DateCreated { get; set; }

    public void Mapping(Profile profile)
    {
        profile.CreateMap<Payment, PaymentDto>()
            .ForMember(d => d.PaymentMethodCode, opt => opt.MapFrom(s => s.MethodPayment.Code))
            .ForMember(d => d.PromotionName, opt => opt.MapFrom(s => s.PromotionConfigure!.Promotion.PromocionName));
    }
}
