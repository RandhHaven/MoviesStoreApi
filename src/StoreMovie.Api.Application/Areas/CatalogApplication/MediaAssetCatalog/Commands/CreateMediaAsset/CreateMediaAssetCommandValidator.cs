using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.CreateMediaAsset;

public sealed class CreateMediaAssetCommandValidator : AbstractValidator<CreateMediaAssetCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateMediaAssetCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v)
            .Must(v => v.ContentId.HasValue ^ v.EpisodeId.HasValue)
            .WithName("Owner")
            .WithMessage("Specify either a movie (ContentId) or an episode (EpisodeId), not both.");

        RuleFor(v => v.ContentId)
            .MustAsync(BeAMovie).WithMessage("The content does not exist or is not a movie. Series assets belong to episodes.")
            .When(v => v.ContentId.HasValue);

        RuleFor(v => v.EpisodeId)
            .MustAsync(EpisodeExists).WithMessage("The episode does not exist.")
            .When(v => v.EpisodeId.HasValue);

        RuleFor(v => v.AssetType).IsInEnum();
        RuleFor(v => v.Quality).IsInEnum();

        RuleFor(v => v.Quality)
            .NotNull().WithMessage("Video assets require a quality.")
            .When(v => v.AssetType == MediaAssetType.Video);

        RuleFor(v => v.Language)
            .NotEmpty().WithMessage("Subtitle and audio assets require a language.")
            .When(v => v.AssetType is MediaAssetType.Subtitle or MediaAssetType.Audio);

        RuleFor(v => v.Language).MaximumLength(10);

        RuleFor(v => v.Url)
            .NotEmpty().MaximumLength(1000)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("The URL must be absolute.");

        RuleFor(v => v.DurationSeconds).GreaterThan(0).When(v => v.DurationSeconds.HasValue);
        RuleFor(v => v.SizeBytes).GreaterThan(0).When(v => v.SizeBytes.HasValue);
    }

    private async Task<bool> BeAMovie(Guid? contentId, CancellationToken cancellationToken)
    {
        return await _context.Movies.AnyAsync(m => m.Id == contentId, cancellationToken);
    }

    private async Task<bool> EpisodeExists(Guid? episodeId, CancellationToken cancellationToken)
    {
        return await _context.Episodes.AnyAsync(e => e.Id == episodeId, cancellationToken);
    }
}
