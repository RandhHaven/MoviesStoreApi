using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.BankConfiguration.Commands.UpdateBank;

public sealed class UpdateBankCommandHandler : IRequestHandler<UpdateBankCommand, BankDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateBankCommandHandler> _logger;

    public UpdateBankCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<UpdateBankCommandHandler> logger)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<BankDto> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Banks
                .FindAsync(new object[] { request.Code }, cancellationToken);

        if (Equals(entity, null))
        {
            throw new NotFoundException($"Error Modify Bank: {nameof(BankDto)}, {request.Code}");
        }

        //entity.SetValorInteresCuotas(request.ValorInteresCuotas);
        //entity.SetActivo(request.Activo);

        await _context.SaveChangesAsync(cancellationToken);
        var entityDto = _mapper.Map<BankDto>(entity);

        return entityDto;
    }
}