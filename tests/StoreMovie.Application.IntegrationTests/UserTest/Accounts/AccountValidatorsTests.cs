using FluentAssertions;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;
using StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAllPagination;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.UserTest.Accounts;

public class AccountValidatorsTests
{
    private readonly UpdateAccountStatusCommandValidator _statusValidator = new UpdateAccountStatusCommandValidator();
    private readonly GetAccountWithPaginationValidator _listValidator = new GetAccountWithPaginationValidator();

    [Theory]
    [InlineData(AccountStatus.Blocked)]
    [InlineData(AccountStatus.Disabled)]
    public void Status_ShouldRequireReason_WhenAccountIsNotActive(AccountStatus status)
    {
        var result = _statusValidator.Validate(new UpdateAccountStatusCommand { Id = "consumer-1", Status = status });

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateAccountStatusCommand.Reason));
    }

    [Fact]
    public void Status_ShouldNotRequireReason_WhenReactivating()
    {
        var result = _statusValidator.Validate(new UpdateAccountStatusCommand { Id = "consumer-1", Status = AccountStatus.Active });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Status_ShouldRejectUnknownValues()
    {
        var result = _statusValidator.Validate(new UpdateAccountStatusCommand
        {
            Id = "consumer-1",
            Status = (AccountStatus)42,
            Reason = (AccountStatusReason)42,
        });

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(UpdateAccountStatusCommand.Status),
            nameof(UpdateAccountStatusCommand.Reason),
        });
    }

    [Fact]
    public void Status_ShouldLimitTheNoteLength()
    {
        var result = _statusValidator.Validate(new UpdateAccountStatusCommand
        {
            Id = "consumer-1",
            Status = AccountStatus.Blocked,
            Reason = AccountStatusReason.NonPayment,
            Note = new string('x', UpdateAccountStatusCommandValidator.NoteMaxLength + 1),
        });

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateAccountStatusCommand.Note));
    }

    [Fact]
    public void Status_ShouldRequireId()
    {
        var result = _statusValidator.Validate(new UpdateAccountStatusCommand { Status = AccountStatus.Active });

        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateAccountStatusCommand.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(Roles.Administrator)]
    [InlineData(Roles.Consumer)]
    public void List_ShouldAcceptKnownRoles(string? role)
    {
        _listValidator.Validate(new GetAccountWithPagination { Role = role }).IsValid.Should().BeTrue();
    }

    [Fact]
    public void List_ShouldRejectUnknownRoleAndPaging()
    {
        var result = _listValidator.Validate(new GetAccountWithPagination { Role = "Guest", PageNumber = 0, PageSize = 101 });

        result.Errors.Select(e => e.PropertyName).Should().BeEquivalentTo(new[]
        {
            nameof(GetAccountWithPagination.Role),
            nameof(GetAccountWithPagination.PageNumber),
            nameof(GetAccountWithPagination.PageSize),
        });
    }
}
