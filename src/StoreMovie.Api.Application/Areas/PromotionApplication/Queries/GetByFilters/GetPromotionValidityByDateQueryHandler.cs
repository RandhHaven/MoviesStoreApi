namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

internal class GetPromotionValidityByDateQueryHandler : IRequestHandler<GetPromotionValidityByDateQuery, GetQueryDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetPromotionValidityByDateQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper)); ;
    }

    public async Task<GetQueryDto> Handle(GetPromotionValidityByDateQuery request, CancellationToken cancellationToken)
    {
        var listEntity = await context.Promotions
            .Where(x => x.DateCreated > request.Date && x.EffectiveDate < request.Date)
            .AsNoTracking()
            .ProjectTo<PromotionDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        if (Equals(listEntity, null))
        {
            throw new NotFoundException($"Error Get By Promotion Validity by Date: {nameof(PromotionDto)}, {request.Date}");
        }
        var listVm = new GetQueryDto
        {
            ListPromotions = listEntity
        };

        return listVm;
    }
}