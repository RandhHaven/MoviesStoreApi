using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;

public sealed class CreatePromotionCommandHandler : IRequestHandler<CreatePromotionCommand, Guid>
{
    private readonly IApplicationDbContext context;

    public CreatePromotionCommandHandler(IApplicationDbContext _context)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
    }

    public async Task<Guid> Handle(CreatePromotionCommand request, CancellationToken cancellationToken)
    {
        var entity = Promotion.Create(request.Code, request.PromotionName, request.InitDate, request.EndDate, request.Active);

        context.Promotions.Add(entity);
        await context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
