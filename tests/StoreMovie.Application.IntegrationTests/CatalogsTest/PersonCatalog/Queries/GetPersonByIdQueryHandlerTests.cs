using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Queries;

public class GetPersonByIdQueryHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldReturnPerson()
    {
        var person = await SeedPersonAsync("Keanu Reeves");

        var dto = await new GetPersonByIdQueryHandler(Context, Mapper).Handle(new GetPersonByIdQuery { Id = person.Id }, CancellationToken.None);

        dto.Id.Should().Be(person.Id);
        dto.FullName.Should().Be("Keanu Reeves");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenPersonDoesNotExist()
    {
        Func<Task> act = () => new GetPersonByIdQueryHandler(Context, Mapper).Handle(new GetPersonByIdQuery { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
