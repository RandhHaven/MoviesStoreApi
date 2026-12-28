using FluentAssertions;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetPlanQuote;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PlanCommerce.Queries;

public class GetPlanQuoteQueryTests : CommerceTestBase
{
    private GetPlanQuoteQueryValidator Validator => new GetPlanQuoteQueryValidator(Context);
    private GetPlanQuoteQueryHandler Handler => new GetPlanQuoteQueryHandler(Context, Mapper, Clock.Object);

    [Fact]
    public async Task Validate_ShouldPass_WithAndWithoutBank()
    {
        await SeedMethodPaymentAsync("VISA");
        await SeedBankAsync("GALICIA");

        (await Validator.ValidateAsync(new GetPlanQuoteQuery { PaymentMethod = "VISA" })).IsValid.Should().BeTrue();
        (await Validator.ValidateAsync(new GetPlanQuoteQuery { PaymentMethod = " VISA ", Bank = "GALICIA" })).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", null, 1, "PaymentMethod")]
    [InlineData("OTHER", null, 1, "PaymentMethod")]
    [InlineData("VISA", "OTHER", 1, "Bank")]
    [InlineData("VISA", "CLOSED", 1, "Bank")]
    [InlineData("VISA", null, 0, "Dues")]
    public async Task Validate_ShouldFail_WhenThePaymentDataIsInvalid(string method, string? bank, int dues, string property)
    {
        await SeedMethodPaymentAsync("VISA");
        await SeedBankAsync("CLOSED", active: false);

        var result = await Validator.ValidateAsync(new GetPlanQuoteQuery { PaymentMethod = method, Bank = bank, Dues = dues });

        result.Errors.Select(e => e.PropertyName).Should().Equal(property);
    }

    [Fact]
    public async Task Handle_ShouldApplyOnlyLinesForThePaymentMethodBankAndCategory()
    {
        var visa = await SeedMethodPaymentAsync("VISA");
        var master = await SeedMethodPaymentAsync("MASTER");
        var bank = await SeedBankAsync("GALICIA");
        var category = await SeedAsync(new ProductCategory { Description = "Streaming" });
        var plan = await SeedPlanAsync(price: 1000m);

        await SeedLineAsync(5, "All");
        await SeedLineAsync(10, "Visa", l => l.MeansPaymentId = visa.Id);
        await SeedLineAsync(20, "Visa and bank", l => { l.MeansPaymentId = visa.Id; l.BankId = bank.Id; });
        await SeedLineAsync(50, "Category", l => l.ProductCategoryId = category.Id);

        (await QuoteAsync(plan.Id, master.Code)).PromotionName.Should().Be("All");
        (await QuoteAsync(plan.Id, visa.Code)).PromotionName.Should().Be("Visa");

        var quote = await QuoteAsync(plan.Id, visa.Code, bank.Code);
        quote.PromotionName.Should().Be("Visa and bank");
        quote.PromotionId.Should().NotBeNull();
        quote.PlanId.Should().Be(plan.Id);
        quote.Currency.Should().Be("ARS");
        quote.Total.Should().Be(800m);

        Context.ChangeTracker.Clear();
        plan.ProductCategoryId = category.Id;
        Context.Update(plan);
        await Context.SaveChangesAsync();
        (await QuoteAsync(plan.Id, visa.Code, bank.Code)).PromotionName.Should().Be("Category");
    }

    [Fact]
    public async Task Handle_ShouldIgnoreInactiveAndExpiredLines()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync(price: 1000m);
        await SeedAsync(NewPromotionLine(discount: 50, active: false));
        await SeedAsync(NewPromotionLine(discount: 40, endDate: Now.Date.AddDays(-1)));

        var quote = await QuoteAsync(plan.Id, "VISA");

        quote.Total.Should().Be(1000m);
        quote.PromotionId.Should().BeNull();
        quote.PromotionName.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldThrowValidationException_WhenThePlanIsInactive()
    {
        await SeedMethodPaymentAsync("VISA");
        var plan = await SeedPlanAsync(active: false);

        Func<Task> act = () => QuoteAsync(plan.Id, "VISA");

        (await act.Should().ThrowAsync<ValidationException>()).Which.Errors["PlanId"].Should().Equal(PaymentQuoteExtensions.InactivePlanMessage);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenThePlanDoesNotExist()
    {
        Func<Task> act = () => QuoteAsync(Guid.NewGuid(), "VISA");

        await act.Should().ThrowAsync<NotFoundException>();
    }

    private Task<StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto.PaymentQuoteDto> QuoteAsync(Guid planId, string method, string? bank = null)
    {
        return Handler.Handle(new GetPlanQuoteQuery { PlanId = planId, PaymentMethod = method, Bank = bank }, CancellationToken.None);
    }

    private async Task SeedLineAsync(decimal discount, string name, Action<PromotionConfigure>? restrict = null)
    {
        var line = NewPromotionLine(discount, name: name);
        restrict?.Invoke(line);
        await SeedAsync(line);
    }
}
