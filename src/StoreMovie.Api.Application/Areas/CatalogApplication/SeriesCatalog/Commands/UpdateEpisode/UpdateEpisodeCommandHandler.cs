using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateEpisode;

public sealed class UpdateEpisodeCommandHandler : IRequestHandler<UpdateEpisodeCommand, EpisodeDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateEpisodeCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<EpisodeDto> Handle(UpdateEpisodeCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Episodes.FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Episode), request.Id);
        }

        entity.Number = request.Number;
        entity.Title = request.Title;
        entity.Synopsis = request.Synopsis;
        entity.DurationMinutes = request.DurationMinutes;
        entity.ReleaseDate = request.ReleaseDate;
        entity.ThumbnailUrl = request.ThumbnailUrl;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<EpisodeDto>(entity);
    }
}
