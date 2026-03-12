using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Moq;
using FluentAssertions;
using Xunit;
using StoreMovie.Api.Application.ApplicationConfiguration.BankConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;
using NUnit.Framework;

namespace StoreMovie.Application.IntegrationTests.AreasTest.BankConfiguration;

public class GetBankAllQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetBankAllQueryHandler _handler;

    public GetBankAllQueryHandlerTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetBankAllQueryHandler(_mockContext.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnListOfBankDto()
    {
        var banks = new List<Bank>
        {
            new Bank { Code = "A", Description = "d", Active = true },
            new Bank { Code = "B", Description = "d2", Active = false }
        };
        // set private Id via reflection
        var idProp = typeof(Bank).GetProperty("Id");
        idProp?.SetValue(banks[0], Guid.NewGuid());
        idProp?.SetValue(banks[1], Guid.NewGuid());
        var queryable = banks.AsQueryable();
        var mockSet = new Mock<DbSet<Bank>>();
        mockSet.As<IQueryable<Bank>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<Bank>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

        _mockContext.SetupGet(c => c.Banks).Returns(mockSet.Object);

        // Configure mapper to provide a configuration provider
        var mapperConfig = new MapperConfiguration(cfg => { });
        _mockMapper.SetupGet(m => m.ConfigurationProvider).Returns(mapperConfig.CreateMapper().ConfigurationProvider);

        var result = await _handler.Handle(new GetBankAllQuery(), CancellationToken.None);

        result.Should().NotBeNull();
        result.Should().BeOfType<GenericObjectDto<BankDto>>();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenDependenciesAreNull()
    {
        Action act = () => new GetBankAllQueryHandler(null!, null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
