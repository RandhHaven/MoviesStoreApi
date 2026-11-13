using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;
using StoreMovie.Api.Domain.Enums;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.ContentCatalog.Queries;

public class GetContentWithPaginationValidatorTests
{
    private readonly GetContentWithPaginationValidator _validator = new GetContentWithPaginationValidator();

    [Fact]
    public void Validate_ShouldPass_WithDefaults()
    {
        _validator.Validate(new GetContentWithPagination()).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 10, nameof(GetContentWithPagination.PageNumber))]
    [InlineData(1, 0, nameof(GetContentWithPagination.PageSize))]
    [InlineData(1, 101, nameof(GetContentWithPagination.PageSize))]
    public void Validate_ShouldFail_WhenPagingIsOutOfRange(int pageNumber, int pageSize, string property)
    {
        var result = _validator.Validate(new GetContentWithPagination { PageNumber = pageNumber, PageSize = pageSize });

        result.Errors.Should().Contain(e => e.PropertyName == property);
    }

    [Fact]
    public void Validate_ShouldFail_WhenContentTypeIsNotDefined()
    {
        var result = _validator.Validate(new GetContentWithPagination { ContentType = (ContentType)9 });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(GetContentWithPagination.ContentType));
    }
}
