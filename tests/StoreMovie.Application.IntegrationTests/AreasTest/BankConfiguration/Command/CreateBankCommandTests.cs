using System;
using MediatR;
using Xunit;
using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.CreateBank;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration.Command;

public class CreateBankCommandTests
{
    [Fact]
    public void CreateBankCommand_Should_Implement_IRequestOfGuid()
    {
        typeof(IRequest<Guid>).IsAssignableFrom(typeof(CreateBankCommand)).Should().BeTrue();
    }

    [Fact]
    public void CreateBankCommand_GettersAndSetters_Work()
    {
        var cmd = new CreateBankCommand { Code = "C1", Description = "Desc", Active = true };
        cmd.Code.Should().Be("C1");
        cmd.Description.Should().Be("Desc");
        cmd.Active.Should().BeTrue();
    }
}
