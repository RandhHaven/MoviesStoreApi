namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotionValidityDate;

using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities;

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
                .FindAsync(new object[] { request.Id, request.FechaInicio.Value, request.FechaFin.Value }, cancellationToken);

        if (Equals(entity, null))
        {
            throw new NotFoundException($"Error Modify Promotion: {nameof(PromotionDto)}, {request.Id}");
        }
        //entity.SetActivo(true);

        await context.SaveChangesAsync(cancellationToken);
        var entityDto = mapper.Map<PromotionDto>(entity);

        return entityDto;
    }
}
