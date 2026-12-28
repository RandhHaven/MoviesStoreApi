using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Queries.GetByFilters;

public sealed class GetMediaAssetByOwnerQueryHandler : IRequestHandler<GetMediaAssetByOwnerQuery, GenericObjectDto<MediaAssetDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetMediaAssetByOwnerQueryHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<GenericObjectDto<MediaAssetDto>> Handle(GetMediaAssetByOwnerQuery request, CancellationToken cancellationToken)
    {
        var query = _context.MediaAssets
            .AsNoTracking()
            .Where(m => m.ContentId == request.ContentId && m.EpisodeId == request.EpisodeId);

        // Fuera de la administración solo se exponen los tráileres activos de contenido publicado: el resto se
        // entrega por la reproducción, que exige una suscripción vigente.
        if (!await _identityService.IsCatalogAdministratorAsync(_currentUserService))
        {
            query = query.Where(m => m.Active && m.AssetType == MediaAssetType.Trailer
                && ((m.Content != null && m.Content.Published)
                    || (m.Episode != null && m.Episode.Season.Series.Published)));
        }
        else if (request.OnlyActive)
        {
            query = query.Where(m => m.Active);
        }

        return new GenericObjectDto<MediaAssetDto>
        {
            List = await query
                .OrderBy(m => m.AssetType)
                .ThenBy(m => m.Quality)
                .ThenBy(m => m.Language)
                .ProjectTo<MediaAssetDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
