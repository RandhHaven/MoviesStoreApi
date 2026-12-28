using System.Reflection;
using FluentAssertions;
using MediatR;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetRatingSummary;
using StoreMovie.Api.Application.Common.Security;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;

/// <summary>
/// Todo lo de consumo (perfiles y lo que cuelga de ellos) es de la cuenta del consumidor autenticado.
/// Las valoraciones públicas de un contenido son la excepción: se leen sin sesión, como el catálogo.
/// </summary>
public class ConsumptionAuthorizationTests
{
    private const string ConsumptionNamespace = "StoreMovie.Api.Application.Areas.ConsumptionApplication";

    private static readonly Type[] PublicRequests = { typeof(GetContentRatingWithPagination), typeof(GetRatingSummaryQuery) };

    public static IEnumerable<object[]> ConsumptionRequests() =>
        typeof(CreateProfileCommand).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.StartsWith(ConsumptionNamespace))
            .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)))
            .Where(t => !PublicRequests.Contains(t))
            .Select(t => new object[] { t });

    [Theory]
    [InlineData(typeof(GetContentRatingWithPagination))]
    [InlineData(typeof(GetRatingSummaryQuery))]
    public void PublicRatingQuery_ShouldAllowAnonymous(Type requestType)
    {
        requestType.GetCustomAttribute<AuthorizeAttribute>().Should().BeNull();
    }

    [Fact]
    public void Consumption_ShouldFindRequests()
    {
        // Evita que el [Theory] pase en vacío si cambia el namespace.
        ConsumptionRequests().Should().NotBeEmpty();
    }

    [Theory]
    [MemberData(nameof(ConsumptionRequests))]
    public void Request_ShouldRequireConsumerRole(Type requestType)
    {
        var attribute = requestType.GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull($"{requestType.Name} usa los perfiles de la cuenta autenticada");
        attribute!.Roles.Should().Be(Roles.Consumer);
    }
}
