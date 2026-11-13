using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.GenreCatalog.Commands;

public class CreateGenreCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldPersistGenre_AndReturnItsId()
    {
        var handler = new CreateGenreCommandHandler(Context);

        var id = await handler.Handle(new CreateGenreCommand { Name = "Drama", Description = "Dramas", Active = true }, CancellationToken.None);

        var genre = await CreateContext().Genres.SingleAsync(g => g.Id == id);
        genre.Name.Should().Be("Drama");
        genre.Description.Should().Be("Dramas");
        genre.Active.Should().BeTrue();
    }

    [Fact]
    public void Command_ShouldBeActiveByDefault()
    {
        new CreateGenreCommand().Active.Should().BeTrue();
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenContextIsNull()
    {
        Action act = () => new CreateGenreCommandHandler(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
