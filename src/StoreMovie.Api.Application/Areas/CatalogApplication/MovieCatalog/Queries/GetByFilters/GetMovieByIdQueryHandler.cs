using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Queries.GetByFilters;

public sealed class GetMovieByIdQueryHandler : IRequestHandler<GetMovieByIdQuery, MovieDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetMovieByIdQueryHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<MovieDto> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
    {
        var isAdministrator = await _identityService.IsCatalogAdministratorAsync(_currentUserService);

        var entityDto = await _context.Movies
            .AsNoTracking()
            .Where(m => m.Id == request.Id && (isAdministrator || m.Published))
            .ProjectTo<MovieDto>(_mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(cancellationToken);

        if (entityDto is null)
        {
            throw new NotFoundException(nameof(Movie), request.Id);
        }

        if (!isAdministrator)
        {
            // Los demás archivos se entregan por la reproducción, que exige una suscripción vigente.
            entityDto.MediaAssets = entityDto.MediaAssets.Where(a => a.Active && a.AssetType == MediaAssetType.Trailer).ToList();
        }

        return entityDto;
    }
}
