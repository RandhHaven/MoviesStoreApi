using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.CreateContentCredit;

public sealed class CreateContentCreditCommandHandler : IRequestHandler<CreateContentCreditCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateContentCreditCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateContentCreditCommand request, CancellationToken cancellationToken)
    {
        var entity = new ContentCredit
        {
            ContentId = request.ContentId,
            PersonId = request.PersonId,
            Role = request.Role,
            CharacterName = request.CharacterName,
            Order = request.Order
        };

        _context.ContentCredits.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
