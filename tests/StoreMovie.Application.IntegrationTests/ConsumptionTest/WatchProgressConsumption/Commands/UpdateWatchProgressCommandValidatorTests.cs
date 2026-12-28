using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Commands.UpdateWatchProgress;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.WatchProgressConsumption.Commands;

public class UpdateWatchProgressCommandValidatorTests
{
    private readonly UpdateWatchProgressCommandValidator _validator = new UpdateWatchProgressCommandValidator();

    [Theory]
    [InlineData(0)]
    [InlineData(600)]
    [InlineData(2700)]
    public void Validate_ShouldPass_WhenThePositionIsWithinTheDuration(int position)
    {
        var movie = new UpdateWatchProgressCommand { ContentId = Guid.NewGuid(), PositionSeconds = position, DurationSeconds = 2700 };
        var episode = new UpdateWatchProgressCommand { EpisodeId = Guid.NewGuid(), PositionSeconds = position, DurationSeconds = 2700 };

        _validator.Validate(movie).IsValid.Should().BeTrue();
        _validator.Validate(episode).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldFail_WhenBothOrNeitherOwnerIsGiven(bool both)
    {
        var result = _validator.Validate(new UpdateWatchProgressCommand
        {
            ContentId = both ? Guid.NewGuid() : null,
            EpisodeId = both ? Guid.NewGuid() : null,
            DurationSeconds = 2700
        });

        result.Errors.Should().Contain(e => e.ErrorMessage == UpdateWatchProgressCommandValidator.OwnerMessage);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2701)]
    public void Validate_ShouldFail_WhenThePositionIsOutOfRange(int position)
    {
        var result = _validator.Validate(new UpdateWatchProgressCommand { ContentId = Guid.NewGuid(), PositionSeconds = position, DurationSeconds = 2700 });

        result.Errors.Should().Contain(e => e.ErrorMessage == UpdateWatchProgressCommandValidator.PositionMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_ShouldFail_WhenTheDurationIsNotPositive(int duration)
    {
        var result = _validator.Validate(new UpdateWatchProgressCommand { ContentId = Guid.NewGuid(), DurationSeconds = duration });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateWatchProgressCommand.DurationSeconds));
    }
}
