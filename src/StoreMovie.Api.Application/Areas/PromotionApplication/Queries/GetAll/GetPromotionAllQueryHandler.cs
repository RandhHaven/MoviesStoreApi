using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAll;

public sealed class GetPromotionAllQueryHandler : IRequestHandler<GetPromotionAllQuery, GetQueryDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetPromotionAllQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GetQueryDto> Handle(GetPromotionAllQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GetQueryDto
        {
            ListPromotions = await context.Promotions
            .AsNoTracking()
            .ProjectTo<PromotionDto>(mapper.ConfigurationProvider)
            .OrderByDescending(t => t.Active)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}