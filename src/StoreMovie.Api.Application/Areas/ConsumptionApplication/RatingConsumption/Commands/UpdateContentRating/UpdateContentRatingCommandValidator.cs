using FluentValidation;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Commands.UpdateContentRating;

public sealed class UpdateContentRatingCommandValidator : AbstractValidator<UpdateContentRatingCommand>
{
    public const int MinScore = 1;
    public const int MaxScore = 5;
    public const int ReviewMaxLength = 2000;

    public UpdateContentRatingCommandValidator()
    {
        RuleFor(v => v.Score).InclusiveBetween(MinScore, MaxScore);
        RuleFor(v => v.Review).MaximumLength(ReviewMaxLength);
    }
}
