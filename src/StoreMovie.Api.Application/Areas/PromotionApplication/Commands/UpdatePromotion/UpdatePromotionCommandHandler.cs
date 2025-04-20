namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotion;

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.DeletePromotion;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

internal class UpdatePromotionCommandHandler : IRequestHandler<UpdatePromotionCommand, PromotionDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdatePromotionCommandHandler> logger;

    /// <summary>
    /// UpdatePromotionCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public UpdatePromotionCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<UpdatePromotionCommandHandler> _logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        logger = _logger ?? throw new ArgumentNullException(nameof(_logger));
    }

    public async Task<PromotionDto?> Handle(UpdatePromotionCommand request, CancellationToken cancellationToken)
    {
        PromotionDto entityDto = null;
        try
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
            entityDto = _mapper.Map<PromotionDto>(entity);

            return entityDto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message, ex);
        }
        return entityDto;
        
    }
}