using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Commands;

public class UpdateGenreCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldUpdateGenre_AndReturnDto()
    {
        var genre = await SeedGenreAsync("Ciencia ficcion");
        var handler = new UpdateGenreCommandHandler(Context, Mapper);

        var dto = await handler.Handle(new UpdateGenreCommand { Id = genre.Id, Name = "Sci-Fi", Description = "Futuro", Active = false }, CancellationToken.None);

        dto.Id.Should().Be(genre.Id);
        dto.Name.Should().Be("Sci-Fi");
        dto.Active.Should().BeFalse();
        var stored = await CreateContext().Genres.SingleAsync(g => g.Id == genre.Id);
        stored.Name.Should().Be("Sci-Fi");
        stored.Description.Should().Be("Futuro");
        stored.Active.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenGenreDoesNotExist()
    {
        var handler = new UpdateGenreCommandHandler(Context, Mapper);

        Func<Task> act = () => handler.Handle(new UpdateGenreCommand { Id = Guid.NewGuid(), Name = "X" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
