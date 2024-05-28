namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAll;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Interfaces;

internal class GetPromotionValiditysQueryHandler : IRequestHandler<GetPromotionValiditysQuery, GetQueryDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetPromotionValiditysQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GetQueryDto> Handle(GetPromotionValiditysQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GetQueryDto
        {
            ListPromotions = await context.Promotions
            .AsNoTracking()
            .Where(t => t.Active)
            .ProjectTo<PromotionDto>(mapper.ConfigurationProvider)
            .OrderBy(t => t.Activo)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}