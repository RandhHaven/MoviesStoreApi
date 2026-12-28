using FluentValidation;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.PlaybackConsumption.Queries.GetPlayback;

public sealed class GetPlaybackQueryValidator : AbstractValidator<GetPlaybackQuery>
{
    public const string OwnerMessage = "Specify either a movie (ContentId) or an episode (EpisodeId), not both.";

    public GetPlaybackQueryValidator()
    {
        RuleFor(v => v)
            .Must(v => v.ContentId.HasValue ^ v.EpisodeId.HasValue)
            .WithName("Owner")
            .WithMessage(OwnerMessage);
    }
}
