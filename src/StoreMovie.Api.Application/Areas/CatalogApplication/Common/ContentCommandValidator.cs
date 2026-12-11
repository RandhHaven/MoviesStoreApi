using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.Common;

/// <summary>
/// Reglas compartidas por los validadores de películas y series.
/// </summary>
public abstract class ContentCommandValidator<T> : AbstractValidator<T> where T : IContentCommand
{
    private const int FirstReleaseYear = 1888;

    private readonly IApplicationDbContext _context;

    protected ContentCommandValidator(IApplicationDbContext context, IDateTime dateTime)
    {
        _context = context;

        RuleFor(v => v.Title).NotEmpty().MaximumLength(200);
        RuleFor(v => v.OriginalTitle).MaximumLength(200);
        RuleFor(v => v.Synopsis).MaximumLength(4000);
        // El límite superior se calcula en cada validación, no al construir el validador.
        RuleFor(v => v.ReleaseYear)
            .GreaterThanOrEqualTo(FirstReleaseYear)
            .LessThanOrEqualTo(v => dateTime.Now.Year + 5);
        RuleFor(v => v.AgeRating).IsInEnum();
        RuleFor(v => v.OriginalLanguage).MaximumLength(10);
        RuleFor(v => v.PosterUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.PosterUrl));
        RuleFor(v => v.BackdropUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.BackdropUrl));
        RuleFor(v => v.TrailerUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.TrailerUrl));

        RuleFor(v => v.CountryId)
            .MustAsync(CountryExists).WithMessage("The country does not exist.")
            .When(v => v.CountryId.HasValue);

        RuleFor(v => v.GenreIds)
            .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Genres must not be repeated.")
            .MustAsync(GenresExist).WithMessage("One or more genres do not exist or are inactive.");
    }

    private async Task<bool> CountryExists(Guid? countryId, CancellationToken cancellationToken)
    {
        return await _context.Countries.AnyAsync(c => c.Id == countryId, cancellationToken);
    }

    private async Task<bool> GenresExist(IList<Guid> genreIds, CancellationToken cancellationToken)
    {
        var ids = genreIds.Distinct().ToList();
        var found = await _context.Genres.CountAsync(g => ids.Contains(g.Id) && g.Active, cancellationToken);
        return found == ids.Count;
    }
}
