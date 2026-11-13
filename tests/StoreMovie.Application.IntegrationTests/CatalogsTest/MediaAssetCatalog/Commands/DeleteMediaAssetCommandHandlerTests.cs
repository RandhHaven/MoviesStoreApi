using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.DeleteMediaAsset;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.MediaAssetCatalog.Commands;

public class DeleteMediaAssetCommandHandlerTests : CatalogTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveAsset()
    {
        var movie = await SeedMovieAsync();
        var asset = await SeedMediaAssetAsync(contentId: movie.Id);

        var id = await new DeleteMediaAssetCommandHandler(Context).Handle(new DeleteMediaAssetCommand { Id = asset.Id }, CancellationToken.None);

        id.Should().Be(asset.Id);
        (await CreateContext().MediaAssets.AnyAsync(m => m.Id == asset.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenAssetDoesNotExist()
    {
        Func<Task> act = () => new DeleteMediaAssetCommandHandler(Context).Handle(new DeleteMediaAssetCommand { Id = Guid.NewGuid() }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
