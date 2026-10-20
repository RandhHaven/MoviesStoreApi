using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

public sealed class SalesDto
{
    [Required]
    public string Code { get; set; }
    public string Description { get; set; }
    public DateTime DateInit { get; set; }
    public DateTime DateEnd { get; set; }
}
