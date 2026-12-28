using System.Reflection;
using FluentAssertions;
using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetAll;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetByFilters;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetPlanQuote;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetMyPaymentsPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CancelSubscription;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CreateSubscription;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.RenewSubscription;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetCurrentSubscription;
using StoreMovie.Api.Application.Areas.ConfigurationApplication.MethodPaymentConfiguration.Queries.GetAll;
using StoreMovie.Api.Application.Common.Security;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.Common;

/// <summary>
/// Los planes se leen sin sesión y solo los modifica un administrador. La cotización, la suscripción propia y los
/// pagos propios son del consumidor. Un request nuevo que no esté en ninguna lista exige administrador.
/// </summary>
public class CommerceAuthorizationTests
{
    private const string CommerceNamespace = "StoreMovie.Api.Application.Areas.CommerceApplication";

    private static readonly Type[] PublicRequests = { typeof(GetPlanAllQuery), typeof(GetPlanByIdQuery) };

    private static readonly Type[] ConsumerRequests =
    {
        typeof(GetPlanQuoteQuery),
        typeof(CreateSubscriptionCommand),
        typeof(RenewSubscriptionCommand),
        typeof(CancelSubscriptionCommand),
        typeof(GetCurrentSubscriptionQuery),
        typeof(GetMyPaymentWithPagination)
    };

    public static IEnumerable<object[]> ConsumerRequestTypes() => ConsumerRequests.Select(t => new object[] { t });

    public static IEnumerable<object[]> AdministratorRequests() =>
        typeof(CreatePlanCommand).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.StartsWith(CommerceNamespace))
            .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)))
            .Where(t => !PublicRequests.Contains(t) && !ConsumerRequests.Contains(t))
            .Select(t => new object[] { t });

    [Fact]
    public void Commerce_ShouldFindAdministratorRequests()
    {
        // Evita que el [Theory] pase en vacío si cambia el namespace.
        AdministratorRequests().Select(r => r[0]).Should().Contain(new object[]
        {
            typeof(CreatePlanCommand), typeof(GetSubscriptionWithPagination), typeof(GetPaymentWithPagination)
        });
    }

    [Theory]
    [MemberData(nameof(AdministratorRequests))]
    public void AdministratorRequest_ShouldRequireAdministratorRole(Type requestType)
    {
        var attribute = requestType.GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull($"{requestType.Name} es de administración");
        attribute!.Roles.Should().Be(Roles.Administrator);
    }

    [Theory]
    [MemberData(nameof(ConsumerRequestTypes))]
    public void ConsumerRequest_ShouldRequireConsumerRole(Type requestType)
    {
        requestType.GetCustomAttribute<AuthorizeAttribute>()!.Roles.Should().Be(Roles.Consumer);
    }

    [Theory]
    [InlineData(typeof(GetPlanAllQuery))]
    [InlineData(typeof(GetPlanByIdQuery))]
    public void PublicPlanQuery_ShouldAllowAnonymous(Type requestType)
    {
        requestType.GetCustomAttribute<AuthorizeAttribute>().Should().BeNull();
    }

    [Fact]
    public void PaymentMethods_ShouldRequireAnyAuthenticatedUser()
    {
        var attribute = typeof(GetMethodPaymentAllQuery).GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull();
        attribute!.Roles.Should().BeEmpty();
    }
}
