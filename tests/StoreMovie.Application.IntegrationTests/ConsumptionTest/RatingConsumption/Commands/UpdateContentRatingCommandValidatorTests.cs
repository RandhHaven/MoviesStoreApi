using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.UpdateContentRating;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.RatingConsumption.Commands;

public class UpdateContentRatingCommandValidatorTests
{
    private readonly UpdateContentRatingCommandValidator _validator = new UpdateContentRatingCommandValidator();

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Validate_ShouldPass_WhenTheScoreIsBetween1And5(int score)
    {
        _validator.Validate(new UpdateContentRatingCommand { Score = score, Review = "Great" }).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Validate_ShouldFail_WhenTheScoreIsOutOfRange(int score)
    {
        var result = _validator.Validate(new UpdateContentRatingCommand { Score = score });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateContentRatingCommand.Score));
    }

    [Fact]
    public void Validate_ShouldFail_WhenTheReviewIsTooLong()
    {
        var result = _validator.Validate(new UpdateContentRatingCommand
        {
            Score = 4,
            Review = new string('x', UpdateContentRatingCommandValidator.ReviewMaxLength + 1)
        });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateContentRatingCommand.Review));
    }
}
