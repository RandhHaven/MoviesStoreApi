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
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;
    private readonly ILogger<CreatePromotionCommandHandler> logger;

    public DeleteBankCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<CreatePromotionCommandHandler> logger)
    {
        this.context = context;
        this.mapper = mapper;
        this.logger = logger;
    }

    async Task<Guid> IRequestHandler<DeleteBankCommand, Guid>.Handle(DeleteBankCommand request, CancellationToken cancellationToken)
    {
        var entityDelete = await this.context.Banks
               .Where(x => x.Code == request.Code)
               .SingleOrDefaultAsync(cancellationToken);


        if (Object.Equals(entityDelete, null))
        {
            throw new NotFoundException($"Error Delete Promotion { nameof(Promotion) } - { request.Code }");
        }

        this.context.Banks.Remove(entityDelete);

        await this.context.SaveChangesAsync(cancellationToken);

        return entityDelete.Id;
    }
}
