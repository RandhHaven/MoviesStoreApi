using MediatR;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;

namespace StoreMovie.Api.Application.Areas.SalesApplication.Commands.CreateSales;

public sealed class CreateSalesCommandHandler : IRequestHandler<CreateSalesCommand, Guid>
{
    public Task<Guid> Handle(CreateSalesCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
