using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateEpisode;

public sealed class UpdateEpisodeCommandValidator : AbstractValidator<UpdateEpisodeCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateEpisodeCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Number)
            .GreaterThan(0)
            .MustAsync(BeUniqueNumber).WithMessage("The season already has an episode with this number.");

        RuleFor(v => v.Title).NotEmpty().MaximumLength(200);
        RuleFor(v => v.Synopsis).MaximumLength(4000);
        RuleFor(v => v.DurationMinutes).GreaterThan(0);
        RuleFor(v => v.ThumbnailUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.ThumbnailUrl));
    }

    private async Task<bool> BeUniqueNumber(UpdateEpisodeCommand command, int number, CancellationToken cancellationToken)
    {
        var seasonId = _context.Episodes.Where(e => e.Id == command.Id).Select(e => e.SeasonId);

        return !await _context.Episodes.AnyAsync(
            e => e.Id != command.Id && e.Number == number && seasonId.Contains(e.SeasonId),
            cancellationToken);
    }
}
