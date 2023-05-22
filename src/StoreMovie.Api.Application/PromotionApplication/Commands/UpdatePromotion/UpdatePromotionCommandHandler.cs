namespace StoreMovie.Api.Application.PromotionApplication.Commands.UpdatePromotion;

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

internal class UpdatePromotionCommandHandler : IRequestHandler<UpdatePromotionCommand, PromotionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdatePromotionCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PromotionDto> Handle(UpdatePromotionCommand request, CancellationToken cancellationToken)
    {
        var entity = await this._context.Promotions
                 .FindAsync(new object[] { request.Id }, cancellationToken);

        if (Object.Equals(entity, null))
        {
            throw new NotFoundException($"Error Modify Promotion: {nameof(PromotionDto)}, {request.Id}");
        }

        //entity.SetValorInteresCuotas(request.ValorInteresCuotas);
        //entity.SetActivo(request.Activo);

        await this._context.SaveChangesAsync(cancellationToken);
        var entityDto = this._mapper.Map<PromotionDto>(entity);

        return entityDto;
    }
}