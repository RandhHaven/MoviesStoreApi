using MediatR;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.CreateBank;

public class CreateBankCommand : IRequest<Guid>
{
    public string Code { get; set; }
    public string Description { get; set; }
    public Boolean Active { get; set; }
}
