using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;
using StoreMovie.Api.Application.Common.Exceptions;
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
    public async Task Handle_ShouldStoreTheNameWithoutSurroundingSpaces()
    {
        var id = await new CreateGenreCommandHandler(Context).Handle(new CreateGenreCommand { Name = "  Drama  " }, CancellationToken.None);

        (await CreateContext().Genres.SingleAsync(g => g.Id == id)).Name.Should().Be("Drama");
    }

    [Fact]
    public async Task Handle_ShouldReturnValidationError_WhenAConcurrentRequestCreatedTheSameName()
    {
        // Otra petición guardó "Drama" entre la validación y el guardado: el índice único rechaza el insert.
        await SeedGenreAsync("Drama");
        var indexViolation = GenreNameUniqueIndexViolation();
        var context = ContextWhoseSaveFails(indexViolation);

        Func<Task> act = () => new CreateGenreCommandHandler(context.Object).Handle(new CreateGenreCommand { Name = "drama" }, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<ValidationException>()).Which;
        thrown.Errors.Should().ContainKey("Name");
        thrown.InnerException.Should().BeSameAs(indexViolation, "el error original se conserva para el diagnóstico");
    }

    [Fact]
    public async Task Handle_ShouldRethrow_WhenTheSaveFailsForAnotherReason_EvenIfTheNameIsTaken()
    {
        // Otro fallo (aquí una clave foránea) no debe informarse como nombre duplicado aunque el nombre exista.
        await SeedGenreAsync("Drama");
        var otherFailure = new DbUpdateException(
            "An error occurred while saving the entity changes.",
            new Exception("The INSERT statement conflicted with the FOREIGN KEY constraint \"FK_Example\"."));
        var context = ContextWhoseSaveFails(otherFailure);

        Func<Task> act = () => new CreateGenreCommandHandler(context.Object).Handle(new CreateGenreCommand { Name = "Drama" }, CancellationToken.None);

        (await act.Should().ThrowAsync<DbUpdateException>()).Which.Should().BeSameAs(otherFailure);
    }

    [Fact]
    public async Task Handle_ShouldRethrow_WhenTheIndexRejectsButNoOtherGenreHasTheName()
    {
        var indexViolation = GenreNameUniqueIndexViolation();
        var context = ContextWhoseSaveFails(indexViolation);

        Func<Task> act = () => new CreateGenreCommandHandler(context.Object).Handle(new CreateGenreCommand { Name = "Drama" }, CancellationToken.None);

        (await act.Should().ThrowAsync<DbUpdateException>()).Which.Should().BeSameAs(indexViolation);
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
