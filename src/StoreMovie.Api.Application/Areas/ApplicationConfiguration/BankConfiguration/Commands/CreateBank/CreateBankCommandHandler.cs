using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.BankConfiguration.Commands.CreateBank;
public class CreateBankCommandHandler : IRequestHandler<CreateBankCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateBankCommandHandler> _logger;

    /// <summary>
    /// CreateBankCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <param name="logger"></param>
    public CreateBankCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<CreateBankCommandHandler> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateBankCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entityDto = new BankDto
            {
                Description = request.Description,
                Code = request.Code,
                Active = request.Active
            };
            var bankEntity = _mapper.Map<Bank>(entityDto);
            _context.Banks.Add(bankEntity);
            await _context.SaveChangesAsync(cancellationToken);
            return bankEntity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
        }

        return Guid.Empty;

    }
}