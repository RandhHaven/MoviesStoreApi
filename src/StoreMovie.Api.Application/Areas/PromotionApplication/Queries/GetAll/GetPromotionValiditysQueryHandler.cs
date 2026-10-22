namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAll;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.PromotionApplication.Common;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Interfaces;

/// <summary>
/// Promociones vigentes hoy.
/// </summary>
internal class GetPromotionValiditysQueryHandler : IRequestHandler<GetPromotionValiditysQuery, GetQueryDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;
    private readonly IDateTime dateTime;

    public GetPromotionValiditysQueryHandler(IApplicationDbContext _context, IMapper _mapper, IDateTime _dateTime)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
        dateTime = _dateTime ?? throw new ArgumentNullException(nameof(_dateTime));
    }

    public async Task<GetQueryDto> Handle(GetPromotionValiditysQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GetQueryDto
        {
            ListPromotions = await context.Promotions
            .AsNoTracking()
            .ValidOn(dateTime.Now)
            .OrderBy(t => t.EndDate)
            .ProjectTo<PromotionDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}
