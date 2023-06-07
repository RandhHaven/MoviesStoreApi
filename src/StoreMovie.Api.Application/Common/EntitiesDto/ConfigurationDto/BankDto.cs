using System.ComponentModel.DataAnnotations;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

public sealed class BankDto : IMapFrom<Bank>
{
    [Required]
    public string Code { get; set; }
    public string Description { get; set; }
    public Boolean Active { get; set; }
}
