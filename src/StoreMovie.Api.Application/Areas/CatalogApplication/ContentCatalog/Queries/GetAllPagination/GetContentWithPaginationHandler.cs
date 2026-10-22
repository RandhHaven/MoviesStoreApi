using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;

public sealed class GetContentWithPaginationHandler : IRequestHandler<GetContentWithPagination, PaginatedList<ContentSummaryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetContentWithPaginationHandler(IApplicationDbContext context, IMapper mapper, IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<PaginatedList<ContentSummaryDto>> Handle(GetContentWithPagination request, CancellationToken cancellationToken)
    {
        var query = _context.Contents.AsNoTracking();

        if (!await _identityService.IsCatalogAdministratorAsync(_currentUserService))
        {
            query = query.Where(c => c.Published);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(c => c.Title.Contains(request.Search)
                || (c.OriginalTitle != null && c.OriginalTitle.Contains(request.Search)));
        }

        if (request.ContentType.HasValue)
        {
            query = query.Where(c => c.ContentType == request.ContentType.Value);
        }

        if (request.GenreId.HasValue)
        {
            query = query.Where(c => c.Genres.Any(g => g.GenreId == request.GenreId.Value));
        }

        if (request.Published.HasValue)
        {
            query = query.Where(c => c.Published == request.Published.Value);
        }

        return await query
            .OrderByDescending(c => c.ReleaseYear)
            .ThenBy(c => c.Title)
            .ProjectTo<ContentSummaryDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
