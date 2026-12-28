using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

public static class SubscriptionPaymentExtensions
{
    public const string PaymentRejectedMessage = "The payment was rejected.";

    /// <summary>
    /// Cobra la cotización y agrega el pago al contexto, sin guardarlo si fue aprobado: se guarda junto con la suscripción.
    /// Si la pasarela lo rechaza, guarda el intento y responde con un error de validación (RN-18).
    /// </summary>
    /// <param name="subscription">Suscripción que se renueva; null en el alta, porque todavía no existe.</param>
    public static async Task<Payment> ChargeAsync(
        this IApplicationDbContext context,
        IPaymentGateway paymentGateway,
        PaymentQuote quote,
        string accountId,
        Subscription? subscription,
        DateTime periodStart,
        CancellationToken cancellationToken)
    {
        var (result, reference) = await paymentGateway.ChargeAsync(new PaymentCharge
        {
            AccountId = accountId,
            PaymentMethodCode = quote.MethodPayment.Code,
            BankCode = quote.Bank?.Code,
            Amount = quote.Total,
            Currency = quote.Plan.Currency,
            Dues = quote.Dues
        }, cancellationToken);

        var payment = new Payment
        {
            AccountId = accountId,
            Subscription = subscription,
            Plan = quote.Plan,
            MethodPayment = quote.MethodPayment,
            Bank = quote.Bank,
            PromotionConfigure = quote.PromotionConfigure,
            Price = quote.Price,
            DiscountPercentage = quote.DiscountPercentage,
            DiscountAmount = quote.DiscountAmount,
            Dues = quote.Dues,
            InterestPercentage = quote.InterestPercentage,
            InterestAmount = quote.InterestAmount,
            Total = quote.Total,
            Currency = quote.Plan.Currency,
            Status = result.Succeeded ? PaymentStatus.Approved : PaymentStatus.Rejected,
            GatewayReference = reference
        };
        payment.SetPeriod(periodStart, quote.Plan);
        context.Payments.Add(payment);

        if (!result.Succeeded)
        {
            // Sin el token del request: el intento ya ocurrió y queda registrado aunque el cliente se desconecte.
            await context.SaveChangesAsync(CancellationToken.None);
            throw new ValidationException(new[] { new ValidationFailure(nameof(IPaymentCommand.PaymentMethod), PaymentRejectedMessage) });
        }

        return payment;
    }

    /// <summary>
    /// Período que cubre un pago: desde la fecha indicada hasta un período de facturación del plan después.
    /// </summary>
    public static void SetPeriod(this Payment payment, DateTime periodStart, SubscriptionPlan plan)
    {
        payment.PeriodStart = periodStart;
        payment.PeriodEnd = periodStart.AddMonths(plan.BillingPeriodMonths);
    }

    /// <summary>
    /// Aplica un cambio a la suscripción y lo guarda. Si otra petición cambió antes el fin del período (token de
    /// concurrencia), vuelve a leerla y aplica el cambio sobre el valor nuevo: dos renovaciones a la vez suman dos períodos.
    /// </summary>
    public static async Task SaveSubscriptionChangeAsync(this IApplicationDbContext context, Action applyChange, CancellationToken cancellationToken)
    {
        while (true)
        {
            applyChange();

            try
            {
                await context.SaveChangesAsync(cancellationToken);
                return;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                foreach (var entry in ex.Entries)
                {
                    await entry.ReloadAsync(cancellationToken);
                }
            }
        }
    }
}
