using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Queries.GetAll;

public sealed class GetBankAllQuery : IRequest<GenericObjectDto<BankDto>>
{
}