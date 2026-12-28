using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetAllPagination;

public sealed class GetContentRatingWithPaginationHandler : IRequestHandler<GetContentRatingWithPagination, PaginatedList<ContentRatingDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetContentRatingWithPaginationHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PaginatedList<ContentRatingDto>> Handle(GetContentRatingWithPagination request, CancellationToken cancellationToken)
    {
        if (!await _context.Contents.AnyAsync(c => c.Id == request.ContentId && c.Published, cancellationToken))
        {
            throw new NotFoundException(ContentAvailabilityExtensions.ContentEntityName, request.ContentId);
        }

        return await _context.ContentRatings
            .AsNoTracking()
            .Where(r => r.ContentId == request.ContentId)
            .OrderByDescending(r => r.LastDateModified ?? r.DateCreated)
            .ThenBy(r => r.Id)
            .ProjectTo<ContentRatingDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
