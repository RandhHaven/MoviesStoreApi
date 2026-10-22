using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.CreateSeason;

public sealed class CreateSeasonCommandValidator : AbstractValidator<CreateSeasonCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateSeasonCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.SeriesId)
            .MustAsync(SeriesExists).WithMessage("The series does not exist.");

        RuleFor(v => v.Number)
            .GreaterThan(0)
            .MustAsync(BeUniqueNumber).WithMessage("The series already has a season with this number.");

        RuleFor(v => v.Title).MaximumLength(200);
        RuleFor(v => v.Synopsis).MaximumLength(4000);
    }

    private async Task<bool> SeriesExists(Guid seriesId, CancellationToken cancellationToken)
    {
        return await _context.Series.AnyAsync(s => s.Id == seriesId, cancellationToken);
    }

    private async Task<bool> BeUniqueNumber(CreateSeasonCommand command, int number, CancellationToken cancellationToken)
    {
        return !await _context.Seasons.AnyAsync(s => s.SeriesId == command.SeriesId && s.Number == number, cancellationToken);
    }
}
