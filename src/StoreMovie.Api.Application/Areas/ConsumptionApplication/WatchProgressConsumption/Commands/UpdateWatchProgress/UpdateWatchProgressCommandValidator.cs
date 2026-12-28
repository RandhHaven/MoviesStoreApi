using FluentValidation;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Commands.UpdateWatchProgress;

public sealed class UpdateWatchProgressCommandValidator : AbstractValidator<UpdateWatchProgressCommand>
{
    public const string OwnerMessage = "Specify either a movie (ContentId) or an episode (EpisodeId), not both.";
    public const string PositionMessage = "The position must be between 0 and the duration.";

    public UpdateWatchProgressCommandValidator()
    {
        RuleFor(v => v)
            .Must(v => v.ContentId.HasValue ^ v.EpisodeId.HasValue)
            .WithName("Owner")
            .WithMessage(OwnerMessage);

        RuleFor(v => v.DurationSeconds).GreaterThan(0);

        RuleFor(v => v.PositionSeconds)
            .Must((command, position) => position >= 0 && position <= command.DurationSeconds)
            .WithMessage(PositionMessage)
            .When(v => v.DurationSeconds > 0);
    }
}
