using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;

public sealed class UpdateGenreCommandHandler : IRequestHandler<UpdateGenreCommand, GenreDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateGenreCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<GenreDto> Handle(UpdateGenreCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Genres.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Genre), request.Id);
        }

        entity.Name = GenreNameRules.Normalize(request.Name);
        entity.Description = request.Description;
        entity.Active = request.Active;

        await GenreNameRules.SaveChangesAsync(_context, entity.Name, entity.Id, cancellationToken);

        return _mapper.Map<GenreDto>(entity);
    }
}
