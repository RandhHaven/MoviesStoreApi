namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using System.Threading;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

public sealed class GetPromotionByIdQueryHandler : IRequestHandler<GetPromotionByIdQuery, PromotionDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetPromotionByIdQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper)); ;
    }

    public async Task<PromotionDto> Handle(GetPromotionByIdQuery request, CancellationToken cancellationToken)
    {
        var entityDto = await context.Promotions
               .AsNoTracking()
               .Where(p => p.Id == request.Id)
               .ProjectTo<PromotionDto>(mapper.ConfigurationProvider)
               .SingleOrDefaultAsync(cancellationToken);

        return entityDto ?? throw new NotFoundException(nameof(Promotion), request.Id);
    }
}