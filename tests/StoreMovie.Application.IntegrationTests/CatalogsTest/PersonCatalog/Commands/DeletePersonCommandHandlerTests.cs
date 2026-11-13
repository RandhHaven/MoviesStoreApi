using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.DeletePerson;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class DeletePersonCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemovePerson()
    {
        var person = await SeedPersonAsync("Keanu Reeves");

        var id = await new DeletePersonCommandHandler(Context).Handle(new DeletePersonCommand { Id = person.Id }, CancellationToken.None);

        id.Should().Be(person.Id);
        (await CreateContext().People.AnyAsync(p => p.Id == person.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenPersonDoesNotExist()
    {
        Func<Task> act = () => new DeletePersonCommandHandler(Context).Handle(new DeletePersonCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
