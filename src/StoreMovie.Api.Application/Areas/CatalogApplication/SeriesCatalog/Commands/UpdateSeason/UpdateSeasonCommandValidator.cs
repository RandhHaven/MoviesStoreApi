using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeason;

public sealed class UpdateSeasonCommandValidator : AbstractValidator<UpdateSeasonCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateSeasonCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Number)
            .GreaterThan(0)
            .MustAsync(BeUniqueNumber).WithMessage("The series already has a season with this number.");

        RuleFor(v => v.Title).MaximumLength(200);
        RuleFor(v => v.Synopsis).MaximumLength(4000);
    }

    private async Task<bool> BeUniqueNumber(UpdateSeasonCommand command, int number, CancellationToken cancellationToken)
    {
        var seriesId = _context.Seasons.Where(s => s.Id == command.Id).Select(s => s.SeriesId);

        return !await _context.Seasons.AnyAsync(
            s => s.Id != command.Id && s.Number == number && seriesId.Contains(s.SeriesId),
            cancellationToken);
    }
}
