using MediatR;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProvinceConfiguration.Commands.CreateProvince;

internal class CreateProvinceCommand : IRequest<Guid>
{
    public int Code { get; set; }
    public string Description { get; set; }
    public int Countrycode { get; set; }
    public Country Country { get; set; }
}
