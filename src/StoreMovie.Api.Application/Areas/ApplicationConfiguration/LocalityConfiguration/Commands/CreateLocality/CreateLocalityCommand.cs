using MediatR;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.LocalityConfiguration.Commands.CreateLocality;

public sealed class CreateLocalityCommand : IRequest<Guid>
{
    public int Code { get; private set; }
    public string Description { get; set; }
    public int CountryCode { get; set; }
    public Country Country { get; set; }
    public int ProvinceCode { get; set; }
}
