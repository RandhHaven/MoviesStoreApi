using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using MediatR;
using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.DeleteBank;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Application.Common.Exceptions;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration.Command;

public class DeleteBankCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<DeleteBankCommandHandler>> _mockLogger;
    private readonly DeleteBankCommandHandler _handler;

    public DeleteBankCommandHandlerTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<DeleteBankCommandHandler>>();
        _handler = new DeleteBankCommandHandler(_mockContext.Object, _mockMapper.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldRemoveEntityAndReturnId_WhenFound()
    {
        var cmd = new DeleteBankCommand { Code = "X", Description = "d", Active = true };
        var banks = new List<Bank> { new Bank { Code = "X", Description = "d", Active = true } };
        // set private Id via reflection
        var idProp = typeof(Bank).GetProperty("Id");
        idProp?.SetValue(banks[0], Guid.NewGuid());
        var queryable = banks.AsQueryable();
        var mockSet = new Mock<DbSet<Bank>>();
        mockSet.As<IQueryable<Bank>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());
        mockSet.Setup(d => d.Remove(It.IsAny<Bank>())).Callback<Bank>(b => banks.Remove(b));

        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await ((IRequestHandler<DeleteBankCommand, Guid>)_handler).Handle(cmd, CancellationToken.None);

        result.Should().NotBe(Guid.Empty);
        banks.Should().NotContain(b => b.Code == "X");
        _mockContext.Verify(c => c.Banks.Remove(It.IsAny<Bank>()), Times.Once);
        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenEntityDoesNotExist()
    {
        var cmd = new DeleteBankCommand { Code = "Y", Description = "d", Active = true };
        var banks = new List<Bank>();
        var queryable = banks.AsQueryable();
        var mockSet = new Mock<DbSet<Bank>>();
        mockSet.As<IQueryable<Bank>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);

        Func<Task> act = async () => await ((IRequestHandler<DeleteBankCommand, Guid>)_handler).Handle(cmd, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>();

        _mockLogger.Verify(l => l.LogError(It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenDependenciesAreNull()
    {
        Action act = () => new DeleteBankCommandHandler(null!, null!, null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
