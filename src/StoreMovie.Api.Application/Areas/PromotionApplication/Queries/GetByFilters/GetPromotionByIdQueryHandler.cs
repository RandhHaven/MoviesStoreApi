namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using System.Threading;
using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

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
        var entity = await context.Promotions
               .FindAsync(new object[] { request.Id }, cancellationToken);
        if (Equals(entity, null))
        {
            throw new NotFoundException($"Error Get By Id Product: {nameof(PromotionDto)}, {request.Id}");
        }
        var entityDto = mapper.Map<PromotionDto>(entity);
        return entityDto;
    }
}