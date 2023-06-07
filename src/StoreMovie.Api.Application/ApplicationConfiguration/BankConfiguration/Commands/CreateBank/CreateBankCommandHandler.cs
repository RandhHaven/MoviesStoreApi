using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.PromotionApplication.Commands.CreatePromotion;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.ApplicationConfiguration.BankConfiguration.Commands.CreateBank;
public class CreateBankCommandHandler : IRequestHandler<CreateBankCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreatePromotionCommandHandler> _logger;

    /// <summary>
    /// CreateBankCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <param name="logger"></param>
    public CreateBankCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<CreatePromotionCommandHandler> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateBankCommand request, CancellationToken cancellationToken)
    {
        var entityDto = new BankDto
        {
            Description = request.Description,
            Code = request.Code,
            Active = request.Active
        };
        var bankEntity = this._mapper.Map<Bank>(entityDto);
        this._context.Banks.Add(bankEntity);
        await this._context.SaveChangesAsync(cancellationToken);
        return bankEntity.Id;
    }
}
