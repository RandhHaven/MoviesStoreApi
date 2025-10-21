using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework;
using StoreMovie.Api.Application.Areas.UserApplication.Commands.CreateUser;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Application.IntegrationTests.UserTest;

[TestFixture]
public class CreateUserCommandHandlerTests
{
    private Mock<IIdentityService> _mockIdentityService;
    private CreateUserCommandHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _mockIdentityService = new Mock<IIdentityService>();
        _handler = new CreateUserCommandHandler(_mockIdentityService.Object);
    }

    [Test]
    public async Task Handle_ShouldReturnSuccessResult_WhenUserIsCreatedSuccessfully()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        //var expectedResult = Result.Success();
        //_mockIdentityService
        //    .Setup(service => service.CreateUserAsync(command.Email, command.Password))
        //    .ReturnsAsync(new IdentityResult { Succeeded = expectedResult });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsTrue(result.Succeeded);
        _mockIdentityService.Verify(service => service.CreateUserAsync(command.Email, command.Password), Times.Once);
    }

    [Test]
    public async Task Handle_ShouldReturnFailureResult_WhenUserCreationFails()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        //var expectedResult = Result.Failure(new[] { "User creation failed." });
        //_mockIdentityService
        //    .Setup(service => service.CreateUserAsync(command.Email, command.Password))
        //    .ReturnsAsync(new IdentityResult { Succeeded = true });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual("User creation failed.", result.Errors[0]);
        _mockIdentityService.Verify(service => service.CreateUserAsync(command.Email, command.Password), Times.Once);
    }

    [Test]
    public void Constructor_ShouldThrowArgumentNullException_WhenIdentityServiceIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new CreateUserCommandHandler(null));
    }
}