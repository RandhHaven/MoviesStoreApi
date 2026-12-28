using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.PromotionApplication.Common;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

public static class PaymentQuoteExtensions
{
    public const string InactivePlanMessage = "The plan is not active.";

    /// <summary>
    /// Cotiza un plan con las promociones vigentes en la fecha. Un plan inactivo no admite altas ni renovaciones (RN-13).
    /// </summary>
    public static async Task<PaymentQuote> GetPaymentQuoteAsync(
        this IApplicationDbContext context,
        SubscriptionPlan plan,
        IPaymentCommand payment,
        DateTime date,
        CancellationToken cancellationToken)
    {
        if (!plan.Active)
        {
            throw new ValidationException(new[] { new ValidationFailure("PlanId", InactivePlanMessage) });
        }

        var methodPaymentCode = payment.PaymentMethod.Trim();
        var methodPayment = await context.MethodPayments.FirstOrDefaultAsync(m => m.Code == methodPaymentCode, cancellationToken)
            ?? throw new NotFoundException(nameof(MethodPayment), methodPaymentCode);

        Bank? bank = null;
        if (!string.IsNullOrWhiteSpace(payment.Bank))
        {
            var bankCode = payment.Bank.Trim();
            bank = await context.Banks.FirstOrDefaultAsync(b => b.Code == bankCode && b.Active, cancellationToken)
                ?? throw new NotFoundException(nameof(Bank), bankCode);
        }

        var bankId = bank?.Id;
        var lines = await context.PromotionConfigures
            .Include(pc => pc.Promotion)
            .ValidOn(date)
            .Where(pc => (pc.MeansPaymentId == null || pc.MeansPaymentId == methodPayment.Id)
                && (pc.BankId == null || pc.BankId == bankId)
                && (pc.ProductCategoryId == null || pc.ProductCategoryId == plan.ProductCategoryId))
            .ToListAsync(cancellationToken);

        return PaymentQuoteCalculator.Calculate(plan, methodPayment, bank, lines, payment.Dues);
    }
}
