using FluentAssertions;
using Moq;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Security;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

public class CatalogAccessExtensionsTests
{
    private readonly Mock<IIdentityService> _identityService = new Mock<IIdentityService>();
    private readonly Mock<ICurrentUserService> _currentUserService = new Mock<ICurrentUserService>();

    [Fact]
    public async Task IsCatalogAdministratorAsync_ShouldBeFalse_WithoutCallingIdentity_WhenUserIsAnonymous()
    {
        var result = await _identityService.Object.IsCatalogAdministratorAsync(_currentUserService.Object);

        result.Should().BeFalse();
        _identityService.Verify(i => i.IsInRoleAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task IsCatalogAdministratorAsync_ShouldReturnTheRoleCheck_WhenUserIsAuthenticated(bool isAdministrator)
    {
        _currentUserService.SetupGet(c => c.UserId).Returns("user-1");
        _identityService.Setup(i => i.IsInRoleAsync("user-1", Roles.Administrator)).ReturnsAsync(isAdministrator);

        var result = await _identityService.Object.IsCatalogAdministratorAsync(_currentUserService.Object);

        result.Should().Be(isAdministrator);
    }
}
