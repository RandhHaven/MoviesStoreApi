using FluentAssertions;
using Moq;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.UserTest.Accounts;

public class UpdateAccountStatusCommandHandlerTests
{
    private const string AdministratorId = "admin-1";
    private const string ConsumerId = "consumer-1";

    private readonly Mock<IIdentityService> _identityService = new Mock<IIdentityService>();
    private readonly Mock<ICurrentUserService> _currentUserService = new Mock<ICurrentUserService>();
    private readonly UpdateAccountStatusCommandHandler _handler;

    public UpdateAccountStatusCommandHandlerTests()
    {
        _currentUserService.SetupGet(c => c.UserId).Returns(AdministratorId);
        _handler = new UpdateAccountStatusCommandHandler(_identityService.Object, _currentUserService.Object);
    }

    [Fact]
    public async Task Handle_ShouldBlockConsumer_AndRecordTheAdministrator()
    {
        GivenAccount(ConsumerId, Roles.Consumer);
        var updated = new AccountDto { Id = ConsumerId, Status = AccountStatus.Blocked, StatusReason = AccountStatusReason.NonPayment };
        _identityService
            .Setup(i => i.UpdateAccountStatusAsync(ConsumerId, AccountStatus.Blocked, AccountStatusReason.NonPayment, "Factura vencida", AdministratorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updated);

        var result = await _handler.Handle(
            new UpdateAccountStatusCommand { Id = ConsumerId, Status = AccountStatus.Blocked, Reason = AccountStatusReason.NonPayment, Note = "Factura vencida" },
            CancellationToken.None);

        result.Should().BeSameAs(updated);
    }

    [Fact]
    public async Task Handle_ShouldDropTheReason_WhenReactivating()
    {
        GivenAccount(ConsumerId, Roles.Consumer);

        await _handler.Handle(
            new UpdateAccountStatusCommand { Id = ConsumerId, Status = AccountStatus.Active, Reason = AccountStatusReason.NonPayment },
            CancellationToken.None);

        _identityService.Verify(i => i.UpdateAccountStatusAsync(
            ConsumerId, AccountStatus.Active, null, null, AdministratorId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenAccountDoesNotExist()
    {
        Func<Task> act = () => _handler.Handle(
            new UpdateAccountStatusCommand { Id = "missing", Status = AccountStatus.Blocked, Reason = AccountStatusReason.Other },
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        VerifyNoUpdate();
    }

    [Fact]
    public async Task Handle_ShouldReject_WhenAdministratorChangesOwnAccount()
    {
        GivenAccount(AdministratorId, Roles.Administrator, Roles.Consumer);

        Func<Task> act = () => _handler.Handle(
            new UpdateAccountStatusCommand { Id = AdministratorId, Status = AccountStatus.Disabled, Reason = AccountStatusReason.Other },
            CancellationToken.None);

        (await act.Should().ThrowAsync<ValidationException>())
            .Which.Errors[nameof(UpdateAccountStatusCommand.Id)].Should().Contain(UpdateAccountStatusCommandHandler.OwnAccountMessage);
        VerifyNoUpdate();
    }

    public static IEnumerable<object[]> NonConsumerRoles() => new[]
    {
        new object[] { new[] { Roles.Administrator } },
        new object[] { new[] { Roles.Administrator, Roles.Consumer } },
        new object[] { Array.Empty<string>() },
    };

    [Theory]
    [MemberData(nameof(NonConsumerRoles))]
    public async Task Handle_ShouldReject_WhenAccountIsNotOnlyConsumer(string[] roles)
    {
        GivenAccount("other-1", roles);

        Func<Task> act = () => _handler.Handle(
            new UpdateAccountStatusCommand { Id = "other-1", Status = AccountStatus.Blocked, Reason = AccountStatusReason.Fraud },
            CancellationToken.None);

        (await act.Should().ThrowAsync<ValidationException>())
            .Which.Errors[nameof(UpdateAccountStatusCommand.Id)].Should().Contain(UpdateAccountStatusCommandHandler.NotConsumerMessage);
        VerifyNoUpdate();
    }

    private void GivenAccount(string id, params string[] roles)
    {
        _identityService
            .Setup(i => i.GetAccountAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccountDto { Id = id, Roles = roles.ToList(), Status = AccountStatus.Active });
    }

    private void VerifyNoUpdate()
    {
        _identityService.Verify(i => i.UpdateAccountStatusAsync(
            It.IsAny<string>(), It.IsAny<AccountStatus>(), It.IsAny<AccountStatusReason?>(), It.IsAny<string?>(),
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
