using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.DeleteGenre;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Commands;

public class DeleteGenreCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveGenre_AndReturnItsId()
    {
        var genre = await SeedGenreAsync("Drama");
        var handler = new DeleteGenreCommandHandler(Context);

        var id = await handler.Handle(new DeleteGenreCommand { Id = genre.Id }, CancellationToken.None);

        id.Should().Be(genre.Id);
        (await CreateContext().Genres.AnyAsync(g => g.Id == genre.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenGenreDoesNotExist()
    {
        var handler = new DeleteGenreCommandHandler(Context);

        Func<Task> act = () => handler.Handle(new DeleteGenreCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
