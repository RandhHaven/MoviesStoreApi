using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.BankConfiguration.Commands.DeleteBank;

public class DeleteBankCommandHandler : IRequestHandler<DeleteBankCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<DeleteBankCommandHandler> _logger;

    public DeleteBankCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<DeleteBankCommandHandler> logger)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    async Task<Guid> IRequestHandler<DeleteBankCommand, Guid>.Handle(DeleteBankCommand request, CancellationToken cancellationToken)
    {
        var entityDelete = await this._context.Banks
               .Where(x => x.Code == request.Code)
               .SingleOrDefaultAsync(cancellationToken);


        if (Object.Equals(entityDelete, null))
        {
            var message = $"Error Delete Promotion {nameof(Promotion)} - {request.Code}";
            _logger.LogError(message);
            throw new NotFoundException(message);
        }

        this._context.Banks.Remove(entityDelete);

        await this._context.SaveChangesAsync(cancellationToken);

        return entityDelete.Id;
    }
}
