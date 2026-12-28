using FluentAssertions;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Configuration;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.Common;

public class PaymentQuoteCalculatorTests : CommerceTestBase
{
    private static PaymentQuote Calculate(decimal price, int dues, params PromotionConfigure[] lines)
    {
        return PaymentQuoteCalculator.Calculate(NewPlan(price: price), new MethodPayment(), null, lines, dues);
    }

    [Fact]
    public void Calculate_ShouldReturnThePlanPrice_WhenThereAreNoPromotions()
    {
        var quote = Calculate(1000m, 1);

        quote.Total.Should().Be(1000m);
        quote.DueAmount.Should().Be(1000m);
        quote.DiscountAmount.Should().Be(0);
        quote.InterestAmount.Should().Be(0);
        quote.PromotionConfigure.Should().BeNull();
    }

    [Fact]
    public void Calculate_ShouldApplyTheHighestDiscount()
    {
        var best = NewPromotionLine(discount: 20);

        var quote = Calculate(1000m, 1, NewPromotionLine(discount: 10), best, NewPromotionLine());

        quote.PromotionConfigure.Should().BeSameAs(best);
        quote.DiscountPercentage.Should().Be(20);
        quote.DiscountAmount.Should().Be(200m);
        quote.Total.Should().Be(800m);
    }

    [Fact]
    public void Calculate_ShouldChooseTheLowestInterest_WhenDiscountsTie()
    {
        var best = NewPromotionLine(discount: 10, dues: 3, interest: 5);

        var quote = Calculate(1000m, 3, NewPromotionLine(discount: 10, dues: 6, interest: 15), best);

        quote.PromotionConfigure.Should().BeSameAs(best);
    }

    [Fact]
    public void Calculate_ShouldAddTheInterestOverTheDiscountedPrice()
    {
        var quote = Calculate(1000m, 3, NewPromotionLine(discount: 10, dues: 3, interest: 20));

        quote.InterestPercentage.Should().Be(20);
        quote.InterestAmount.Should().Be(180m);
        quote.Total.Should().Be(1080m);
        quote.DueAmount.Should().Be(360m);
    }

    [Fact]
    public void Calculate_ShouldNotChargeInterest_InOneDue()
    {
        var quote = Calculate(1000m, 1, NewPromotionLine(discount: 10, dues: 3, interest: 20));

        quote.InterestPercentage.Should().Be(0);
        quote.Total.Should().Be(900m);
    }

    [Fact]
    public void Calculate_ShouldSkipABetterLine_WhenItDoesNotAllowTheDues()
    {
        var allowed = NewPromotionLine(discount: 10, dues: 6);

        var quote = Calculate(1000m, 6, NewPromotionLine(discount: 30, dues: 3), NewPromotionLine(discount: 40), allowed);

        quote.PromotionConfigure.Should().BeSameAs(allowed);
    }

    [Fact]
    public void Calculate_ShouldThrowValidationException_WhenNoLineAllowsTheDues()
    {
        Action act = () => Calculate(1000m, 4, NewPromotionLine(discount: 30, dues: 3));

        act.Should().Throw<ValidationException>().Which.Errors["Dues"].Should().Equal(PaymentQuoteCalculator.DuesNotAllowedMessage);
    }

    [Fact]
    public void Calculate_ShouldRoundHalfAwayFromZero()
    {
        // 10 % de 0,25 = 0,025: con el redondeo bancario por defecto daría 0,02.
        Calculate(0.25m, 1, NewPromotionLine(discount: 10)).DiscountAmount.Should().Be(0.03m);
        Calculate(100m, 3, NewPromotionLine(dues: 3)).DueAmount.Should().Be(33.33m);
    }
}
