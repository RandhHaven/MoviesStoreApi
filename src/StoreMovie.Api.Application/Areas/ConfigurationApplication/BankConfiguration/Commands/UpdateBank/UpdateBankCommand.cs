using System.ComponentModel.DataAnnotations;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.UpdateBank;

public sealed class UpdateBankCommand : IRequest<BankDto>
{
    public Guid Id { get; set; }
    [Required]
    public string Code { get; set; }
    public string Description { get; set; }
    public Boolean Active { get; set; }
}