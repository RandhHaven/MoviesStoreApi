using System;
using Xunit;
using FluentAssertions;
using MediatR;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration.Queries;

public class GetBankAllQueryTests
{
    [Fact]
    public void GetBankAllQuery_Should_Implement_IRequestOfGenericObjectOfBankDto()
    {
        typeof(IRequest<GenericObjectDto<BankDto>>).IsAssignableFrom(typeof(GetBankAllQuery)).Should().BeTrue();
    }
}
