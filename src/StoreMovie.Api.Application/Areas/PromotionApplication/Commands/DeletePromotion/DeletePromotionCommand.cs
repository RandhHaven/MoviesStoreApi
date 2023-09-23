using MediatR;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.DeletePromotion;

public class DeletePromotionCommand : IRequest<Guid?>
{
    public Guid Id { get; set; }
}
