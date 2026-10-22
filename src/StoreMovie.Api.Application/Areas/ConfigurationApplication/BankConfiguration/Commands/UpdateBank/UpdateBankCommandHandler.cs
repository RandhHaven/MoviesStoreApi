using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.UpdateBank;

public sealed class UpdateBankCommandHandler : IRequestHandler<UpdateBankCommand, BankDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateBankCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<BankDto> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Banks
                .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException(nameof(Bank), request.Id);
        }

        entity.Code = request.Code;
        entity.Description = request.Description;
        entity.Active = request.Active;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BankDto>(entity);
    }
}
