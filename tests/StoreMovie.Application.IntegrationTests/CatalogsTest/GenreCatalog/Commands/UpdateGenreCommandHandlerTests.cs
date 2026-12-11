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
    public async Task Handle_ShouldStoreTheNameWithoutSurroundingSpaces()
    {
        var genre = await SeedGenreAsync("Sci-Fi");

        var dto = await new UpdateGenreCommandHandler(Context, Mapper).Handle(new UpdateGenreCommand { Id = genre.Id, Name = " Ciencia ficcion ", Active = true }, CancellationToken.None);

        dto.Name.Should().Be("Ciencia ficcion");
        (await CreateContext().Genres.SingleAsync(g => g.Id == genre.Id)).Name.Should().Be("Ciencia ficcion");
    }

    [Fact]
    public async Task Handle_ShouldReturnValidationError_WhenAConcurrentRequestTookTheName()
    {
        await SeedGenreAsync("Drama");
        var genre = await SeedGenreAsync("Comedia");
        var indexViolation = GenreNameUniqueIndexViolation();
        var context = ContextWhoseSaveFails(indexViolation);

        Func<Task> act = () => new UpdateGenreCommandHandler(context.Object, Mapper).Handle(new UpdateGenreCommand { Id = genre.Id, Name = "drama", Active = true }, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<ValidationException>()).Which;
        thrown.Errors.Should().ContainKey("Name");
        thrown.InnerException.Should().BeSameAs(indexViolation);
    }

    [Fact]
    public async Task Handle_ShouldRethrow_WhenTheSaveFailsForAnotherReason_EvenIfTheNameIsTaken()
    {
        await SeedGenreAsync("Drama");
        var genre = await SeedGenreAsync("Comedia");
        var otherFailure = new DbUpdateException("Concurrency conflict.", new Exception("Database operation expected to affect 1 row(s) but actually affected 0 row(s)."));
        var context = ContextWhoseSaveFails(otherFailure);

        Func<Task> act = () => new UpdateGenreCommandHandler(context.Object, Mapper).Handle(new UpdateGenreCommand { Id = genre.Id, Name = "drama", Active = true }, CancellationToken.None);

        (await act.Should().ThrowAsync<DbUpdateException>()).Which.Should().BeSameAs(otherFailure);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenGenreDoesNotExist()
    {
        var handler = new UpdateGenreCommandHandler(Context, Mapper);

        Func<Task> act = () => handler.Handle(new UpdateGenreCommand { Id = Guid.NewGuid(), Name = "X" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
