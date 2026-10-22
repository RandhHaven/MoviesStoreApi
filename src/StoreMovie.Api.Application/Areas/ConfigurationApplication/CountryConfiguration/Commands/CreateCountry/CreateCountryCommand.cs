using MediatR;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.CountryConfiguration.Commands.CreateCountry;

public sealed class CreateCountryCommand : IRequest<Guid>
{
    public int Code { get; set; }
    public string Description { get; set; }
}