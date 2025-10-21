using MediatR;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.ProvinceConfiguration.Commands.DeleteProvince;

public class DeleteProvinceCommand : IRequest<Guid?>
{
    public Guid Id { get; set; }
}