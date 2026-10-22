namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotionValidityDate;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

internal class UpdatePromotionValidityDateCommandHandler : IRequestHandler<UpdatePromotionValidityDateCommand, PromotionDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public UpdatePromotionValidityDateCommandHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<PromotionDto> Handle(UpdatePromotionValidityDateCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Promotions
                .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Promotion), request.Id);
        }

        entity.SetValidity(request.InitDate, request.EndDate);

        await context.SaveChangesAsync(cancellationToken);

        return await context.Promotions
            .AsNoTracking()
            .Where(p => p.Id == entity.Id)
            .ProjectTo<PromotionDto>(mapper.ConfigurationProvider)
            .SingleAsync(cancellationToken);
    }
}
