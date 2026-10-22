using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProvinceConfiguration.Commands.UpdateProvince;
internal class UpdateProvinceCommand : IRequest<ProvinceDto>
{
    public int Code { get; set; }
    public string Description { get; set; }
    public int Countrycode { get; set; }
}
