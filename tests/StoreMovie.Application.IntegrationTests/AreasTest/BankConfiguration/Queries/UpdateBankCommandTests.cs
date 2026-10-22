using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;
using FluentAssertions;
using MediatR;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.UpdateBank;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration.Queries;

public class UpdateBankCommandTests
{
    [Fact]
    public void UpdateBankCommand_Should_Implement_IRequestOfBankDto()
    {
        typeof(IRequest<BankDto>).IsAssignableFrom(typeof(UpdateBankCommand)).Should().BeTrue();
    }

    [Fact]
    public void UpdateBankCommand_Should_FailValidation_When_CodeIsNullOrEmpty()
    {
        var cmd = new UpdateBankCommand { Code = null, Description = "d", Active = true };
        var context = new ValidationContext(cmd);
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(cmd, context, results, true);
        valid.Should().BeFalse();
        results.Should().NotBeEmpty();
    }

    [Fact]
    public void UpdateBankCommand_GettersAndSetters_Work()
    {
        var cmd = new UpdateBankCommand { Code = "C2", Description = "Desc", Active = false };
        cmd.Code.Should().Be("C2");
        cmd.Description.Should().Be("Desc");
        cmd.Active.Should().BeFalse();
    }
}
