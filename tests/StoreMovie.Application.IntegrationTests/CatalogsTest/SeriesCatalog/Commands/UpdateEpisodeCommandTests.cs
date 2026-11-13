using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateEpisode;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class UpdateEpisodeCommandTests : CatalogTestBase
{
    [Fact]
    public async Task Handler_ShouldUpdateEpisode_AndReturnDto()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);
        var command = new UpdateEpisodeCommand { Id = episode.Id, Number = 1, Title = "Secrets", DurationMinutes = 52, ThumbnailUrl = "https://blob.example/e1.jpg" };

        var dto = await new UpdateEpisodeCommandHandler(Context, Mapper).Handle(command, CancellationToken.None);

        dto.Title.Should().Be("Secrets");
        dto.DurationMinutes.Should().Be(52);
        dto.ThumbnailUrl.Should().Be("https://blob.example/e1.jpg");
        dto.SeasonId.Should().Be(season.Id);
    }

    [Fact]
    public async Task Handler_ShouldThrowNotFoundException_WhenEpisodeDoesNotExist()
    {
        var command = new UpdateEpisodeCommand { Id = Guid.NewGuid(), Number = 1, Title = "X", DurationMinutes = 10 };

        Func<Task> act = () => new UpdateEpisodeCommandHandler(Context, Mapper).Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Validator_ShouldPass_WhenKeepingItsOwnNumber()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 1);

        var result = await new UpdateEpisodeCommandValidator(Context).ValidateAsync(new UpdateEpisodeCommand { Id = episode.Id, Number = 1, Title = "X", DurationMinutes = 10 });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenNumberBelongsToAnotherEpisodeOfTheSeason()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        await SeedEpisodeAsync(season.Id, 1);
        var episode = await SeedEpisodeAsync(season.Id, 2);

        var result = await new UpdateEpisodeCommandValidator(Context).ValidateAsync(new UpdateEpisodeCommand { Id = episode.Id, Number = 1, Title = "X", DurationMinutes = 10 });

        result.Errors.Should().Contain(e => e.ErrorMessage == "The season already has an episode with this number.");
    }
}
