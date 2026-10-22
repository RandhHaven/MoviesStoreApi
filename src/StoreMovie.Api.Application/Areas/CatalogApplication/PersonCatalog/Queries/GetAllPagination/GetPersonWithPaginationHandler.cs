using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetAllPagination;

public sealed class GetPersonWithPaginationHandler : IRequestHandler<GetPersonWithPagination, PaginatedList<PersonDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPersonWithPaginationHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PaginatedList<PersonDto>> Handle(GetPersonWithPagination request, CancellationToken cancellationToken)
    {
        var query = _context.People.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(p => p.FullName.Contains(request.Search));
        }

        return await query
            .OrderBy(p => p.FullName)
            .ProjectTo<PersonDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
