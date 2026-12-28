using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Infrastructure.Persistence;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.Common;

public class SeedMethodPaymentsTests : CommerceTestBase
{
    /// <summary>
    /// Lee la configuración igual que Program: Code no tiene set público y sin esa opción quedaría vacío.
    /// </summary>
    private static List<MethodPayment> FromConfiguration() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string>
        {
            ["Seed:MethodPayments:0:Code"] = "VISA",
            ["Seed:MethodPayments:0:Description"] = "Visa"
        })
        .Build()
        .GetSection("Seed:MethodPayments")
        .Get<List<MethodPayment>>(options => options.BindNonPublicProperties = true);

    [Fact]
    public async Task SeedMethodPaymentsAsync_ShouldCreateTheConfiguredMethods_WhenThereAreNone()
    {
        await ApplicationDbContextSeed.SeedMethodPaymentsAsync(Context, FromConfiguration());

        var method = await CreateContext().MethodPayments.SingleAsync();
        method.Code.Should().Be("VISA");
        method.Description.Should().Be("Visa");
    }

    [Fact]
    public async Task SeedMethodPaymentsAsync_ShouldDoNothing_WhenThereIsAlreadyAMethod()
    {
        await SeedMethodPaymentAsync("TRANSFER");

        await ApplicationDbContextSeed.SeedMethodPaymentsAsync(Context, FromConfiguration());

        (await CreateContext().MethodPayments.Select(m => m.Code).ToListAsync()).Should().Equal("TRANSFER");
    }

    [Fact]
    public async Task SeedMethodPaymentsAsync_ShouldDoNothing_WhenNoMethodsAreConfigured()
    {
        await ApplicationDbContextSeed.SeedMethodPaymentsAsync(Context, null);

        (await CreateContext().MethodPayments.AnyAsync()).Should().BeFalse();
    }
}
