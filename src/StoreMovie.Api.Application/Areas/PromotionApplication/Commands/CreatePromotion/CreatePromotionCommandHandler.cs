using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;

public sealed class CreatePromotionCommandHandler : IRequestHandler<CreatePromotionCommand, Guid>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;
    private readonly ILogger<CreatePromotionCommandHandler> logger;

    public CreatePromotionCommandHandler(IApplicationDbContext _context, IMapper _mapper, ILogger<CreatePromotionCommandHandler> _logger)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
        logger = _logger ?? throw new ArgumentNullException(nameof(_logger));
    }

    public async Task<Guid> Handle(CreatePromotionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entityDto = new PromotionDto
            {
                Code = request.Code,
                CreateDate = request.CreateDate,
                Activo = request.Active
                //BookAuthorGuid = Convert.ToString(Guid.NewGuid())
            };
            var entity = mapper.Map<Promotion>(entityDto);
            context.Promotions.Add(entity);
            await context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message, ex);
        }
        return Guid.Empty;
    }
}