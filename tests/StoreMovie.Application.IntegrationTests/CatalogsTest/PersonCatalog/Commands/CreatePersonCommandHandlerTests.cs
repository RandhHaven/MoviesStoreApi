using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class CreatePersonCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldPersistPerson_WithAuditData()
    {
        AsAdministrator();
        var handler = new CreatePersonCommandHandler(Context);
        var command = new CreatePersonCommand
        {
            FullName = "Keanu Reeves",
            BirthDate = new DateTime(1964, 9, 2),
            Biography = "Actor",
            PhotoUrl = "https://blob.example/keanu.jpg"
        };

        var id = await handler.Handle(command, CancellationToken.None);

        var person = await CreateContext().People.SingleAsync(p => p.Id == id);
        person.FullName.Should().Be("Keanu Reeves");
        person.BirthDate.Should().Be(new DateTime(1964, 9, 2));
        person.Biography.Should().Be("Actor");
        person.PhotoUrl.Should().Be("https://blob.example/keanu.jpg");
        person.CreatedByUserId.Should().Be("admin-1");
        person.DateCreated.Should().Be(Now);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenContextIsNull()
    {
        Action act = () => new CreatePersonCommandHandler(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
