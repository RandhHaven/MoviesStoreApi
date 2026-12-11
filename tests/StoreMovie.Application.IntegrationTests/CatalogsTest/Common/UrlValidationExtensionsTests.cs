using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

public class UrlValidationExtensionsTests
{
    [Theory]
    [InlineData("http://blob.example/poster.jpg")]
    [InlineData("https://blob.example/poster.jpg")]
    [InlineData("HTTPS://BLOB.EXAMPLE/POSTER.JPG")]
    public void IsHttpUrl_ShouldAcceptAbsoluteHttpUrls(string url)
    {
        UrlValidationExtensions.IsHttpUrl(url).Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("poster.jpg")]
    [InlineData("/img/poster.jpg")]
    [InlineData("file:///img/poster.jpg")]
    [InlineData("ftp://blob.example/poster.jpg")]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:text/html,<script>alert(1)</script>")]
    [InlineData("   ")]
    [InlineData(" https://blob.example/poster.jpg")]
    [InlineData("https://blob.example/poster.jpg ")]
    [InlineData("https://blob.example/poster.jpg\n")]
    public void IsHttpUrl_ShouldRejectOtherSchemesAndRelativePaths(string? url)
    {
        UrlValidationExtensions.IsHttpUrl(url).Should().BeFalse();
    }
}
