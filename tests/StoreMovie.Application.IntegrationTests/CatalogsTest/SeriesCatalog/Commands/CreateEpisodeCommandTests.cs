using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateEpisode;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.SeriesCatalog.Commands;

public class CreateEpisodeCommandTests : CatalogTestBase
{
    private static CreateEpisodeCommand Command(Guid seasonId, int number = 1) => new CreateEpisodeCommand
    {
        SeasonId = seasonId,
        Number = number,
        Title = "Secrets",
        DurationMinutes = 51
    };

    [Fact]
    public async Task Handler_ShouldCreateEpisode()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);

        var id = await new CreateEpisodeCommandHandler(Context).Handle(Command(season.Id), CancellationToken.None);

        var episode = await CreateContext().Episodes.SingleAsync(e => e.Id == id);
        episode.SeasonId.Should().Be(season.Id);
        episode.Title.Should().Be("Secrets");
        episode.DurationMinutes.Should().Be(51);
    }

    [Fact]
    public async Task Validator_ShouldPass_ForValidEpisode()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);

        var result = await new CreateEpisodeCommandValidator(Context).ValidateAsync(Command(season.Id));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenSeasonDoesNotExist()
    {
        var result = await new CreateEpisodeCommandValidator(Context).ValidateAsync(Command(Guid.NewGuid()));

        result.Errors.Should().Contain(e => e.ErrorMessage == "The season does not exist.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenNumberIsRepeatedInTheSeason()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        await SeedEpisodeAsync(season.Id, 1);

        var result = await new CreateEpisodeCommandValidator(Context).ValidateAsync(Command(season.Id, 1));

        result.Errors.Should().Contain(e => e.ErrorMessage == "The season already has an episode with this number.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenTitleIsEmptyOrDurationIsNotPositive()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var command = Command(season.Id);
        command.Title = "";
        command.DurationMinutes = 0;

        var result = await new CreateEpisodeCommandValidator(Context).ValidateAsync(command);

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(CreateEpisodeCommand.Title),
            nameof(CreateEpisodeCommand.DurationMinutes)
        });
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenThumbnailUrlIsNotHttp()
    {
        var series = await SeedSeriesAsync();
        var season = await SeedSeasonAsync(series.Id, 1);
        var command = Command(season.Id);
        command.ThumbnailUrl = "javascript:alert(1)";

        var result = await new CreateEpisodeCommandValidator(Context).ValidateAsync(command);

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateEpisodeCommand.ThumbnailUrl));
    }
}
