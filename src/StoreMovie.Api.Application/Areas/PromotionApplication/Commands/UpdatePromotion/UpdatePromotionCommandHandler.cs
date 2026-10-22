namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotion;

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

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

        if (entity is null)
        {
            throw new NotFoundException(nameof(Promotion), request.Id);
        }

        // Medios de pago, bancos, categorías, cuotas y descuentos pertenecen a PromotionConfigure
        // y todavía no se actualizan desde este comando.
        entity.SetValidity(request.InitDate, request.EndDate);
        entity.Active = request.Active;

        await _context.SaveChangesAsync(cancellationToken);

        return await _context.Promotions
            .AsNoTracking()
            .Where(p => p.Id == entity.Id)
            .ProjectTo<PromotionDto>(_mapper.ConfigurationProvider)
            .SingleAsync(cancellationToken);
    }
}
