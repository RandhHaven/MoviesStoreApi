using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeason;

public sealed class UpdateSeasonCommandHandler : IRequestHandler<UpdateSeasonCommand, SeasonDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateSeasonCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<SeasonDto> Handle(UpdateSeasonCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Seasons.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Season), request.Id);
        }

        entity.Number = request.Number;
        entity.Title = request.Title;
        entity.Synopsis = request.Synopsis;
        entity.ReleaseDate = request.ReleaseDate;

        await _context.SaveChangesAsync(cancellationToken);

        return await _context.Seasons
            .AsNoTracking()
            .Where(s => s.Id == entity.Id)
            .ProjectTo<SeasonDto>(_mapper.ConfigurationProvider)
            .SingleAsync(cancellationToken);
    }
}
