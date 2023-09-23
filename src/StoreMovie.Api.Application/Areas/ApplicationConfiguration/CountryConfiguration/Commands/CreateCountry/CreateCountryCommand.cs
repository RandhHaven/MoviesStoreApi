using MediatR;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Commands.CreateCountry;

public sealed class CreateCountryCommand : IRequest<Guid>
{
    public int Code { get; set; }
    public string Description { get; set; }
    public ICollection<Province> Provinces { get; set; }
}