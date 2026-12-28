using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.MethodPaymentConfiguration.Queries.GetAll;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.MethodPaymentConfiguration;

public class GetMethodPaymentAllQueryHandlerTests : CommerceTestBase
{
    [Fact]
    public async Task Handle_ShouldReturnThePaymentMethods_OrderedByDescription()
    {
        var transfer = await SeedMethodPaymentAsync("TRF", "Transferencia");
        var card = await SeedMethodPaymentAsync("TC", "Tarjeta de crédito");

        var result = await new GetMethodPaymentAllQueryHandler(Context, Mapper).Handle(new GetMethodPaymentAllQuery(), CancellationToken.None);

        result.List.Select(m => m.Id).Should().Equal(card.Id, transfer.Id);
        result.List[0].Code.Should().Be("TC");
        result.List[0].Description.Should().Be("Tarjeta de crédito");
    }
}
