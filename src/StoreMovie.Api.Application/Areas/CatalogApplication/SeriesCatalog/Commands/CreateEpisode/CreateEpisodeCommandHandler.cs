using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateEpisode;

public sealed class CreateEpisodeCommandHandler : IRequestHandler<CreateEpisodeCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateEpisodeCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateEpisodeCommand request, CancellationToken cancellationToken)
    {
        var entity = new Episode
        {
            SeasonId = request.SeasonId,
            Number = request.Number,
            Title = request.Title,
            Synopsis = request.Synopsis,
            DurationMinutes = request.DurationMinutes,
            ReleaseDate = request.ReleaseDate,
            ThumbnailUrl = request.ThumbnailUrl
        };

        _context.Episodes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
