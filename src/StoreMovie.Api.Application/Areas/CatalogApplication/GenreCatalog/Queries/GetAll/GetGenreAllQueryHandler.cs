using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Queries.GetAll;

public sealed class GetGenreAllQueryHandler : IRequestHandler<GetGenreAllQuery, GenericObjectDto<GenreDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetGenreAllQueryHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<GenericObjectDto<GenreDto>> Handle(GetGenreAllQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Genres.AsNoTracking();

        if (request.OnlyActive || !await _identityService.IsCatalogAdministratorAsync(_currentUserService))
        {
            query = query.Where(g => g.Active);
        }

        return new GenericObjectDto<GenreDto>
        {
            List = await query
                .OrderBy(g => g.Name)
                .ProjectTo<GenreDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
