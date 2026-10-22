using System;
using Xunit;
using FluentAssertions;
using MediatR;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.DeleteBank;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration.Command;

public class DeleteBankCommandTests
{
    [Fact]
    public void DeleteBankCommand_Should_Implement_IRequestOfGuid()
    {
        typeof(IRequest<Guid>).IsAssignableFrom(typeof(DeleteBankCommand)).Should().BeTrue();
    }

    [Fact]
    public void DeleteBankCommand_GettersAndSetters_Work()
    {
        var cmd = new DeleteBankCommand { Code = "C3", Description = "Desc", Active = true };
        cmd.Code.Should().Be("C3");
        cmd.Description.Should().Be("Desc");
        cmd.Active.Should().BeTrue();
    }
}