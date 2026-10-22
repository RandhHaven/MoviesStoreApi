using MediatR;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.CreateBank;
public class CreateBankCommandHandler : IRequestHandler<CreateBankCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// CreateBankCommandHandler
    /// </summary>
    /// <param name="context"></param>
    public CreateBankCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateBankCommand request, CancellationToken cancellationToken)
    {
        var bankEntity = new Bank
        {
            Code = request.Code,
            Description = request.Description,
            Active = request.Active
        };

        _context.Banks.Add(bankEntity);
        await _context.SaveChangesAsync(cancellationToken);

        return bankEntity.Id;
    }
}
