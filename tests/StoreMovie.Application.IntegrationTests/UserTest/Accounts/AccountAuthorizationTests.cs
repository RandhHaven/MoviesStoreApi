using System.Reflection;
using FluentAssertions;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;
using StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.UserApplication.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Security;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.UserTest.Accounts;

/// <summary>
/// La administración de cuentas es solo para administradores; la cuenta propia, para cualquier usuario autenticado.
/// </summary>
public class AccountAuthorizationTests
{
    [Theory]
    [InlineData(typeof(GetAccountWithPagination))]
    [InlineData(typeof(GetAccountByIdQuery))]
    [InlineData(typeof(UpdateAccountStatusCommand))]
    public void AdministrationRequests_ShouldRequireAdministratorRole(Type requestType)
    {
        var attribute = requestType.GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull();
        attribute!.Roles.Should().Be(Roles.Administrator);
    }

    [Fact]
    public void CurrentAccount_ShouldRequireAnAuthenticatedUserOfAnyRole()
    {
        var attribute = typeof(GetCurrentAccountQuery).GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull();
        attribute!.Roles.Should().BeEmpty();
    }
}
