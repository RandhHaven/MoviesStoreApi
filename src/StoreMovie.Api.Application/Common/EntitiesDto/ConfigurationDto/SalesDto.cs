using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

public sealed class SalesDto
{
    public int Code { get; set; }
    public string Description { get; set; }
    public int CountryCode { get; set; }
    public Country Country { get; set; }
}
