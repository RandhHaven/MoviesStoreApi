using MediatR;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;

public class CreatePromotionCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
    public string Code { get; set; }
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
