using MediatR;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.BankConfiguration.Commands.DeleteBank;

public sealed class DeleteBankCommand : IRequest<Guid>
{
    public string Code { get; set; }
    public string Description { get; set; }
    public bool Active { get; set; }
}
