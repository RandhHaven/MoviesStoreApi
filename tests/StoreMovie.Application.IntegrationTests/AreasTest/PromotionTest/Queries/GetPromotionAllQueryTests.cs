using StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetAll;
using FluentAssertions;
using NUnit.Framework;
using StoreMovie.Application.IntegrationTests;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Application.IntegrationTests.AreasTest.PromotionTest.Queries;

using static Testing;

public class GetPromotionAllQueryTests : TestBase
{
    [Test]
    public async Task ShouldReturnAllListsPromotions()
    {
        await AddAsync(new Promotion
        {

        });

        var query = new GetPromotionAllQuery();

        var result = await SendAsync(query);

        result.ListPromotions.Should().HaveCount(5);
    }
}
