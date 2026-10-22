using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Commands.CreateBank;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration.Command;

public class CreateBankCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly CreateBankCommandHandler _handler;

    public CreateBankCommandHandlerTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
        _handler = new CreateBankCommandHandler(_mockContext.Object);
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
    public async Task Handle_ShouldAddBankWithCommandValues_AndSave()
    {
        var command = new CreateBankCommand { Code = "B1", Description = "D", Active = true };
        var banks = new List<Bank>();
        var mockSet = CreateMockDbSet(banks);
        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _handler.Handle(command, CancellationToken.None);

        banks.Should().ContainSingle();
        banks[0].Code.Should().Be("B1");
        banks[0].Description.Should().Be("D");
        banks[0].Active.Should().BeTrue();
        _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldPropagateException_WhenSaveFails()
    {
        var command = new CreateBankCommand { Code = "B1", Description = "D", Active = true };
        var mockSet = CreateMockDbSet(new List<Bank>());
        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);
        _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DbUpdateException("save fail"));

        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenContextIsNull()
    {
        Action act = () => new CreateBankCommandHandler(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
