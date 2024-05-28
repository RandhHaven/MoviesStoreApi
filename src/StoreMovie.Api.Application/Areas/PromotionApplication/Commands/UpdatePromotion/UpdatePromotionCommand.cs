namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotion;

using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

public class UpdatePromotionCommand : IRequest<PromotionDto>
{
    public Guid Id { get; set; }
    public IList<string> PaymentMethods { get; set; }
    public IList<string> Banks { get; set; }
    public IList<string> CategoriesProducts { get; set; }
    public int? QuantityMaxDues { get; set; }
    public decimal? ValueInterest { get; set; }
    public decimal? PercentageDiscount { get; set; }
    public DateTime? InitDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Active { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? ModifyDate { get; set; }
}