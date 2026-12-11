using System.Reflection;
using FluentAssertions;
using MediatR;
using Moq;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;
using StoreMovie.Api.Application.Common.Behaviours;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Security;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.Common;

/// <summary>
/// Las escrituras del catálogo son solo para administradores; las lecturas son públicas.
/// </summary>
public class CatalogAuthorizationTests
{
    private const string CatalogNamespace = "StoreMovie.Api.Application.Areas.CatalogApplication";

    private static IEnumerable<Type> CatalogRequests() =>
        typeof(CreateGenreCommand).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.StartsWith(CatalogNamespace))
            .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)));

    public static IEnumerable<object[]> CatalogCommands() =>
        CatalogRequests().Where(t => t.Name.EndsWith("Command")).Select(t => new object[] { t });

    public static IEnumerable<object[]> CatalogQueries() =>
        CatalogRequests().Where(t => !t.Name.EndsWith("Command")).Select(t => new object[] { t });

    [Fact]
    public void Catalog_ShouldFindCommandsAndQueries()
    {
        // Evita que los [Theory] pasen en vacío si cambia el namespace o la convención de nombres.
        CatalogCommands().Should().NotBeEmpty();
        CatalogQueries().Should().NotBeEmpty();
    }

    [Fact]
    public void CatalogRequests_ShouldFollowTheNamingConvention()
    {
        // La clasificación comando/consulta de estos tests se basa en el nombre: un request de escritura mal
        // nombrado se tomaría como consulta pública y pasaría sin [Authorize]. Esta regla lo detecta.
        var allowedSuffixes = new[] { "Command", "Query", "WithPagination" };

        CatalogRequests()
            .Where(t => !allowedSuffixes.Any(suffix => t.Name.EndsWith(suffix)))
            .Select(t => t.FullName)
            .Should().BeEmpty("todo request del catálogo debe terminar en Command (escritura) o en Query / WithPagination (lectura)");
    }

    [Theory]
    [MemberData(nameof(CatalogCommands))]
    public void Command_ShouldRequireAdministratorRole(Type commandType)
    {
        var attribute = commandType.GetCustomAttribute<AuthorizeAttribute>();

        attribute.Should().NotBeNull($"{commandType.Name} modifica el catálogo");
        attribute!.Roles.Should().Be(Roles.Administrator);
    }

    [Theory]
    [MemberData(nameof(CatalogQueries))]
    public void Query_ShouldBePublic(Type queryType)
    {
        queryType.GetCustomAttribute<AuthorizeAttribute>().Should().BeNull($"{queryType.Name} es una lectura pública");
    }

    [Fact]
    public async Task AuthorizationBehaviour_ShouldThrowUnauthorized_WhenUserIsAnonymous()
    {
        var currentUser = new Mock<ICurrentUserService>();
        var behaviour = new AuthorizationBehaviour<CreateGenreCommand, Guid>(currentUser.Object, Mock.Of<IIdentityService>());

        Func<Task> act = () => behaviour.Handle(new CreateGenreCommand(), CancellationToken.None, () => Task.FromResult(Guid.NewGuid()));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task AuthorizationBehaviour_ShouldThrowForbidden_WhenUserIsNotAdministrator()
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(c => c.UserId).Returns("viewer-1");
        var identity = new Mock<IIdentityService>();
        identity.Setup(i => i.IsInRoleAsync("viewer-1", Roles.Administrator)).ReturnsAsync(false);
        var behaviour = new AuthorizationBehaviour<CreateGenreCommand, Guid>(currentUser.Object, identity.Object);

        Func<Task> act = () => behaviour.Handle(new CreateGenreCommand(), CancellationToken.None, () => Task.FromResult(Guid.NewGuid()));

        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task AuthorizationBehaviour_ShouldContinue_WhenUserIsAdministrator()
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.SetupGet(c => c.UserId).Returns("admin-1");
        var identity = new Mock<IIdentityService>();
        identity.Setup(i => i.IsInRoleAsync("admin-1", Roles.Administrator)).ReturnsAsync(true);
        var behaviour = new AuthorizationBehaviour<CreateGenreCommand, Guid>(currentUser.Object, identity.Object);
        var expected = Guid.NewGuid();

        var result = await behaviour.Handle(new CreateGenreCommand(), CancellationToken.None, () => Task.FromResult(expected));

        result.Should().Be(expected);
    }
}
