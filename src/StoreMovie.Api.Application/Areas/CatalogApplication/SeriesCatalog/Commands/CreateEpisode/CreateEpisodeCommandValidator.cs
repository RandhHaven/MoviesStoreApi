using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateEpisode;

public sealed class CreateEpisodeCommandValidator : AbstractValidator<CreateEpisodeCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateEpisodeCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.SeasonId)
            .MustAsync(SeasonExists).WithMessage("The season does not exist.");

        RuleFor(v => v.Number)
            .GreaterThan(0)
            .MustAsync(BeUniqueNumber).WithMessage("The season already has an episode with this number.");

        RuleFor(v => v.Title).NotEmpty().MaximumLength(200);
        RuleFor(v => v.Synopsis).MaximumLength(4000);
        RuleFor(v => v.DurationMinutes).GreaterThan(0);
        RuleFor(v => v.ThumbnailUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.ThumbnailUrl));
    }

    private async Task<bool> SeasonExists(Guid seasonId, CancellationToken cancellationToken)
    {
        return await _context.Seasons.AnyAsync(s => s.Id == seasonId, cancellationToken);
    }

    private async Task<bool> BeUniqueNumber(CreateEpisodeCommand command, int number, CancellationToken cancellationToken)
    {
        return !await _context.Episodes.AnyAsync(e => e.SeasonId == command.SeasonId && e.Number == number, cancellationToken);
    }
}
