using Microsoft.EntityFrameworkCore;
using Moq;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;

/// <summary>
/// Base de los tests de consumo. Reutiliza la de catálogo (contexto InMemory, AutoMapper real, mocks del usuario,
/// de Identity y del reloj, y la siembra del catálogo) y agrega el usuario consumidor.
/// Además de los límites de InMemory descritos en <see cref="CatalogTestBase"/>, aquí tampoco se ejecutan el índice
/// único de nombres de perfil por cuenta ni el borrado en cascada de lo que cuelga de un perfil: se verificaron
/// contra SQL Server.
/// </summary>
public abstract class ConsumptionTestBase : CatalogTestBase
{
    protected const string ConsumerId = "consumer-1";
    protected const string OtherConsumerId = "consumer-2";

    protected ConsumptionTestBase()
    {
        AsConsumer();
    }

    /// <summary>
    /// El rol lo valida AuthorizationBehaviour antes del handler; aquí solo importa el Id de la cuenta.
    /// </summary>
    protected void AsConsumer(string accountId = ConsumerId)
    {
        CurrentUserService.SetupGet(c => c.UserId).Returns(accountId);
    }

    /// <summary>
    /// Suscripción de la cuenta a un plan propio; vigente salvo que se indique un fin de período pasado.
    /// </summary>
    protected Task<Subscription> SeedCurrentPlanAsync(
        string accountId = ConsumerId,
        int maxProfiles = 3,
        MediaQuality maxQuality = MediaQuality.UHD4K,
        DateTime? periodEnd = null,
        SubscriptionStatus status = SubscriptionStatus.Active)
    {
        return SeedAsync(new Subscription
        {
            AccountId = accountId,
            Status = status,
            StartDate = Now.Date.AddMonths(-1),
            CurrentPeriodEnd = periodEnd ?? Now.Date.AddDays(10),
            Plan = new SubscriptionPlan { Code = $"PLAN-{Guid.NewGuid():N}", Name = "Plan", Price = 1000m, MaxProfiles = maxProfiles, MaxQuality = maxQuality }
        });
    }

    /// <summary>
    /// Contexto cuyo primer guardado falla como si otra petición hubiera guardado antes <paramref name="winner"/>
    /// (violación del índice único); los siguientes funcionan. Con null, falla por otro motivo y no hay nada guardado.
    /// </summary>
    protected Mock<IApplicationDbContext> ContextWhoseFirstSaveLosesTheRace(object? winner)
    {
        var context = new Mock<IApplicationDbContext>();
        context.SetupGet(c => c.Profiles).Returns(Context.Profiles);
        context.SetupGet(c => c.Contents).Returns(Context.Contents);
        context.SetupGet(c => c.WatchProgresses).Returns(Context.WatchProgresses);
        context.SetupGet(c => c.ContentRatings).Returns(Context.ContentRatings);

        var firstSave = true;
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(async (CancellationToken cancellationToken) =>
        {
            if (!firstSave)
            {
                return await Context.SaveChangesAsync(cancellationToken);
            }

            firstSave = false;

            if (winner is not null)
            {
                var other = CreateContext();
                other.Add(winner);
                await other.SaveChangesAsync(cancellationToken);
            }

            throw new DbUpdateException("An error occurred while saving the entity changes.");
        });

        return context;
    }
}
