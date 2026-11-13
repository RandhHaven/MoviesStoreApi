using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContentCredit;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.ContentCatalog.Commands;

public class DeleteContentCreditCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveCredit_WhenItBelongsToTheContent()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Keanu Reeves");
        var credit = await SeedCreditAsync(movie.Id, person.Id);

        var id = await new DeleteContentCreditCommandHandler(Context).Handle(new DeleteContentCreditCommand { ContentId = movie.Id, Id = credit.Id }, CancellationToken.None);

        id.Should().Be(credit.Id);
        (await CreateContext().ContentCredits.AnyAsync(c => c.Id == credit.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenCreditBelongsToAnotherContent()
    {
        var movie = await SeedMovieAsync();
        var otherMovie = await SeedMovieAsync("Other");
        var person = await SeedPersonAsync("Keanu Reeves");
        var credit = await SeedCreditAsync(movie.Id, person.Id);

        Func<Task> act = () => new DeleteContentCreditCommandHandler(Context).Handle(new DeleteContentCreditCommand { ContentId = otherMovie.Id, Id = credit.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        (await CreateContext().ContentCredits.AnyAsync(c => c.Id == credit.Id)).Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenCreditDoesNotExist()
    {
        Func<Task> act = () => new DeleteContentCreditCommandHandler(Context).Handle(new DeleteContentCreditCommand { ContentId = Guid.NewGuid(), Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
