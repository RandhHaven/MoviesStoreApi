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
using FluentAssertions;
using StoreMovie.Api.Application.Areas.ApplicationConfiguration.BankConfiguration.Commands.CreateBank;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration;

public class CreateBankCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<ILogger<CreateBankCommandHandler>> _mockLogger;
    private readonly CreateBankCommandHandler _handler;

    public CreateBankCommandHandlerTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
        _mockMapper = new Mock<IMapper>();
        _mockLogger = new Mock<ILogger<CreateBankCommandHandler>>();
        _handler = new CreateBankCommandHandler(_mockContext.Object, _mockMapper.Object, _mockLogger.Object);
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(List<T> list) where T : class
    {
        var queryable = list.AsQueryable();
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());
        mockSet.Setup(d => d.Add(It.IsAny<T>())).Callback<T>(list.Add);
        return mockSet;
    }

    [Fact]
    public async Task Handle_ShouldReturnCreatedEntityId_WhenCreationSucceeds()
    {
        var command = new CreateBankCommand { Code = "B1", Description = "D", Active = true };
        var banks = new List<Bank>();
        var mockSet = CreateMockDbSet(banks);
        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        Bank created = null;
        _mockMapper.Setup(m => m.Map<Bank>(It.IsAny<BankDto>()))
            .Returns<BankDto>(dto =>
            {
                var b = new Bank { Code = dto.Code, Description = dto.Description, Active = dto.Active };
                var p = typeof(Bank).GetProperty("Id");
                p?.SetValue(b, Guid.NewGuid());
                created = b;
                return b;
            });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBe(Guid.Empty);
        created.Should().NotBeNull();
        banks.Should().Contain(created);
        _mockContext.Verify(c => c.Banks.Add(It.IsAny<Bank>()), Times.Once);
        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnEmptyGuid_WhenMapperThrowsException_AndLogsError()
    {
        var command = new CreateBankCommand { Code = "B1", Description = "D", Active = true };
        var banks = new List<Bank>();
        var mockSet = CreateMockDbSet(banks);
        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);

        _mockMapper.Setup(m => m.Map<Bank>(It.IsAny<BankDto>())).Throws(new InvalidOperationException("map fail"));

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().Be(Guid.Empty);
        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _mockLogger.Verify(
            x => x.Log(
                It.IsAny<Microsoft.Extensions.Logging.LogLevel>(),
                It.IsAny<Microsoft.Extensions.Logging.EventId>(),
                It.IsAny<object>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<object, Exception, string>>()),
            Times.AtLeastOnce);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenDependenciesAreNull()
    {
        Action act = () => new CreateBankCommandHandler(null!, null!, null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
