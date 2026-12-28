using FluentValidation.Results;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

/// <summary>
/// Cálculo del precio de un período (RN-15 a RN-17). Lo usan la cotización, el alta y la renovación, así el
/// precio cotizado y el cobrado salen del mismo código.
/// </summary>
public static class PaymentQuoteCalculator
{
    public const string DuesNotAllowedMessage = "The number of dues is not allowed for this payment method.";

    /// <param name="lines">Líneas vigentes que aplican al medio de pago, al banco y a la categoría del plan.</param>
    public static PaymentQuote Calculate(SubscriptionPlan plan, MethodPayment methodPayment, Bank? bank, IEnumerable<PromotionConfigure> lines, int dues)
    {
        // En 1 cuota no hay interés y sirve cualquier línea; para más cuotas, solo las que permiten esa cantidad.
        var line = lines
            .Where(l => dues == 1 || l.DuesQuanty >= dues)
            .OrderByDescending(l => l.PorcentajeDeDescuento ?? 0)
            .ThenBy(l => l.ValorInteresCuotas ?? 0)
            .ThenBy(l => l.Id)
            .FirstOrDefault();

        if (dues > 1 && line is null)
        {
            throw new ValidationException(new[] { new ValidationFailure(nameof(IPaymentCommand.Dues), DuesNotAllowedMessage) });
        }

        var discountPercentage = line?.PorcentajeDeDescuento ?? 0;
        var discountAmount = Round(plan.Price * discountPercentage / 100);
        var interestPercentage = dues > 1 ? line?.ValorInteresCuotas ?? 0 : 0;
        var interestAmount = Round((plan.Price - discountAmount) * interestPercentage / 100);
        var total = plan.Price - discountAmount + interestAmount;

        return new PaymentQuote
        {
            Plan = plan,
            MethodPayment = methodPayment,
            Bank = bank,
            PromotionConfigure = line,
            Price = plan.Price,
            DiscountPercentage = discountPercentage,
            DiscountAmount = discountAmount,
            Dues = dues,
            InterestPercentage = interestPercentage,
            InterestAmount = interestAmount,
            Total = total,
            DueAmount = Round(total / dues)
        };
    }

    private static decimal Round(decimal amount)
    {
        return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}
