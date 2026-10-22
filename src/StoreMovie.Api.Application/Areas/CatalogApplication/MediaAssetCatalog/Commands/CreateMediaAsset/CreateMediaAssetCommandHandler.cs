using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.CreateMediaAsset;

public sealed class CreateMediaAssetCommandHandler : IRequestHandler<CreateMediaAssetCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateMediaAssetCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateMediaAssetCommand request, CancellationToken cancellationToken)
    {
        var entity = new MediaAsset
        {
            ContentId = request.ContentId,
            EpisodeId = request.EpisodeId,
            AssetType = request.AssetType,
            Quality = request.Quality,
            Language = request.Language,
            Url = request.Url,
            DurationSeconds = request.DurationSeconds,
            SizeBytes = request.SizeBytes,
            Active = request.Active
        };

        _context.MediaAssets.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
