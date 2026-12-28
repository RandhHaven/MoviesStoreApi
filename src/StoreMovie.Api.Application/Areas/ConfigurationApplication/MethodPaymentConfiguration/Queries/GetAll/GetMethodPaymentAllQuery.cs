using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.MethodPaymentConfiguration.Queries.GetAll;

/// <summary>
/// Medios de pago, para cualquier usuario autenticado.
/// </summary>
[Authorize]
public sealed class GetMethodPaymentAllQuery : IRequest<GenericObjectDto<MethodPaymentDto>>
{
}
