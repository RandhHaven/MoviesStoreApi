using Microsoft.EntityFrameworkCore;
using Moq;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.Common;

/// <summary>
/// Base de los tests de comercio. Reutiliza la de catálogo y agrega la siembra de planes y suscripciones.
/// InMemory no ejecuta el índice único de códigos de plan, las restricciones CHECK ni los FK Restrict:
/// se verificaron contra SQL Server.
/// </summary>
public abstract class CommerceTestBase : CatalogTestBase
{
    protected const string ConsumerId = "consumer-1";
    protected const string OtherConsumerId = "consumer-2";

    protected Mock<IPaymentGateway> PaymentGateway { get; } = new Mock<IPaymentGateway>();

    protected CommerceTestBase()
    {
        PaymentGatewayResponds(Result.Success(), "REF-1");
    }

    protected void PaymentGatewayResponds(Result result, string? reference)
    {
        PaymentGateway.Setup(g => g.ChargeAsync(It.IsAny<PaymentCharge>(), It.IsAny<CancellationToken>())).ReturnsAsync((result, reference));
    }

    /// <summary>
    /// El rol lo valida AuthorizationBehaviour antes del handler; aquí solo importa el Id de la cuenta.
    /// </summary>
    protected void AsConsumer(string accountId = ConsumerId)
    {
        CurrentUserService.SetupGet(c => c.UserId).Returns(accountId);
    }

    protected Task<MethodPayment> SeedMethodPaymentAsync(string code = "VISA", string description = "Visa")
    {
        return SeedAsync(With(new MethodPayment { Description = description }, nameof(MethodPayment.Code), code));
    }

    protected Task<Bank> SeedBankAsync(string code = "GALICIA", bool active = true)
    {
        return SeedAsync(new Bank { Code = code, Description = code, Active = active });
    }

    /// <summary>
    /// Línea vigente de una promoción vigente. Los valores que no se indican no restringen la línea.
    /// </summary>
    protected static PromotionConfigure NewPromotionLine(
        decimal? discount = null, int? dues = null, decimal? interest = null, string name = "Promo", bool active = true, DateTime? endDate = null)
    {
        var line = new PromotionConfigure { Active = active, Promotion = Promotion.Create(1, name, null, null, active: true) };
        With(line, nameof(PromotionConfigure.Id), Guid.NewGuid());
        With(line, nameof(PromotionConfigure.Code), name);
        With(line, nameof(PromotionConfigure.PorcentajeDeDescuento), discount);
        With(line, nameof(PromotionConfigure.DuesQuanty), dues);
        With(line, nameof(PromotionConfigure.ValorInteresCuotas), interest);
        With(line, nameof(PromotionConfigure.EndDate), endDate);
        return line;
    }

    /// <summary>
    /// Asigna una propiedad sin set público, como hace EF al leer la entidad.
    /// </summary>
    protected static T With<T>(T entity, string property, object? value) where T : class
    {
        typeof(T).GetProperty(property)!.SetValue(entity, value);
        return entity;
    }

    protected static SubscriptionPlan NewPlan(string code = "BASIC", decimal price = 1000m, bool active = true) => new SubscriptionPlan
    {
        Code = code,
        Name = $"Plan {code}",
        Price = price,
        BillingPeriodMonths = 1,
        MaxQuality = MediaQuality.HD,
        MaxProfiles = 1,
        Active = active
    };

    protected Task<SubscriptionPlan> SeedPlanAsync(string code = "BASIC", decimal price = 1000m, bool active = true)
    {
        return SeedAsync(NewPlan(code, price, active));
    }

    protected Task<Subscription> SeedSubscriptionAsync(
        Guid planId, string accountId = ConsumerId, DateTime? currentPeriodEnd = null, SubscriptionStatus status = SubscriptionStatus.Active)
    {
        return SeedAsync(new Subscription
        {
            AccountId = accountId,
            PlanId = planId,
            Status = status,
            CanceledAt = status == SubscriptionStatus.Canceled ? Now.AddDays(-1) : null,
            StartDate = Now.Date.AddMonths(-1),
            CurrentPeriodEnd = currentPeriodEnd ?? Now.Date.AddDays(10)
        });
    }

    protected Task<Payment> SeedPaymentAsync(
        Guid planId, Guid methodPaymentId, string accountId = ConsumerId, PaymentStatus status = PaymentStatus.Approved, decimal total = 1000m)
    {
        return SeedAsync(new Payment { AccountId = accountId, PlanId = planId, MethodPaymentId = methodPaymentId, Status = status, Total = total });
    }

    /// <summary>
    /// Contexto que lee los planes reales de la base InMemory pero cuyo guardado falla como lo hace SQL Server
    /// al violar el índice único de códigos.
    /// </summary>
    protected Mock<IApplicationDbContext> ContextWhoseSaveViolatesTheCodeIndex()
    {
        var context = new Mock<IApplicationDbContext>();
        context.SetupGet(c => c.SubscriptionPlans).Returns(Context.SubscriptionPlans);
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException(
            "An error occurred while saving the entity changes. See the inner exception for details.",
            new Exception("Cannot insert duplicate key row in object 'dbo.SubscriptionPlans' with unique index 'IX_SubscriptionPlans_Code'.")));
        return context;
    }

    /// <summary>
    /// Contexto cuyo primer guardado no guarda nada y lanza la excepción indicada; los siguientes funcionan.
    /// Se simula porque InMemory no tiene transacciones: un guardado que falla deja escrita una parte.
    /// </summary>
    protected Mock<IApplicationDbContext> ContextWhoseFirstSaveFails(Func<Task<DbUpdateException>> failure)
    {
        var context = new Mock<IApplicationDbContext>();
        context.SetupGet(c => c.SubscriptionPlans).Returns(Context.SubscriptionPlans);
        context.SetupGet(c => c.Subscriptions).Returns(Context.Subscriptions);
        context.SetupGet(c => c.Payments).Returns(Context.Payments);
        context.SetupGet(c => c.MethodPayments).Returns(Context.MethodPayments);
        context.SetupGet(c => c.Banks).Returns(Context.Banks);
        context.SetupGet(c => c.PromotionConfigures).Returns(Context.PromotionConfigures);

        var firstSave = true;
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(async (CancellationToken cancellationToken) =>
        {
            if (!firstSave)
            {
                return await Context.SaveChangesAsync(cancellationToken);
            }

            firstSave = false;
            throw await failure();
        });

        return context;
    }
}
