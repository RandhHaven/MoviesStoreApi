using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.UpdatePerson;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class UpdatePersonCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldUpdatePerson_AndReturnDto()
    {
        var person = await SeedPersonAsync("Keanu");
        AsAdministrator();
        var handler = new UpdatePersonCommandHandler(Context, Mapper);

        var dto = await handler.Handle(new UpdatePersonCommand { Id = person.Id, FullName = "Keanu Reeves", Biography = "Actor" }, CancellationToken.None);

        dto.FullName.Should().Be("Keanu Reeves");
        dto.Biography.Should().Be("Actor");
        var stored = await CreateContext().People.SingleAsync(p => p.Id == person.Id);
        stored.FullName.Should().Be("Keanu Reeves");
        stored.LastModifiedByUserId.Should().Be("admin-1");
        stored.LastDateModified.Should().Be(Now);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenPersonDoesNotExist()
    {
        var handler = new UpdatePersonCommandHandler(Context, Mapper);

        Func<Task> act = () => handler.Handle(new UpdatePersonCommand { Id = Guid.NewGuid(), FullName = "X" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
