using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;

public sealed class CreateGenreCommandHandler : IRequestHandler<CreateGenreCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateGenreCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateGenreCommand request, CancellationToken cancellationToken)
    {
        var entity = new Genre
        {
            Name = GenreNameRules.Normalize(request.Name),
            Description = request.Description,
            Active = request.Active
        };

        _context.Genres.Add(entity);
        await GenreNameRules.SaveChangesAsync(_context, entity.Name, entity.Id, cancellationToken);

        return entity.Id;
    }
}
