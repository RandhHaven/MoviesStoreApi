namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotion;

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

internal class UpdatePromotionCommandHandler : IRequestHandler<UpdatePromotionCommand, PromotionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    /// <summary>
    /// UpdatePromotionCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public UpdatePromotionCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PromotionDto> Handle(UpdatePromotionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Promotions
                 .FindAsync(new object[] { request.Id }, cancellationToken);

        if (Equals(entity, null))
        {
            throw new NotFoundException($"Error Modify Promotion: {nameof(PromotionDto)}, {request.Id}");
        }

        //entity.SetValorInteresCuotas(request.ValorInteresCuotas);
        //entity.SetActivo(request.Activo);

        await _context.SaveChangesAsync(cancellationToken);
        var entityDto = _mapper.Map<PromotionDto>(entity);

        return entityDto;
    }
}