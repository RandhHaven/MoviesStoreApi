using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeries;

public sealed class UpdateSeriesCommandHandler : IRequestHandler<UpdateSeriesCommand, SeriesDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateSeriesCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<SeriesDto> Handle(UpdateSeriesCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Series
            .Include(s => s.Genres)
            .SingleOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Series), request.Id);
        }

        request.ApplyTo(entity);
        entity.EndYear = request.EndYear;
        entity.Ongoing = request.Ongoing;

        await _context.SaveChangesAsync(cancellationToken);

        return await _context.Series
            .AsNoTracking()
            .Where(s => s.Id == entity.Id)
            .ProjectTo<SeriesDto>(_mapper.ConfigurationProvider)
            .SingleAsync(cancellationToken);
    }
}
