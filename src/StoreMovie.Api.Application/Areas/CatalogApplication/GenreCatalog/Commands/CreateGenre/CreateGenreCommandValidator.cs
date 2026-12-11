using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;

public sealed class CreateGenreCommandValidator : AbstractValidator<CreateGenreCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateGenreCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Name)
            .NotEmpty()
            .Must(GenreNameRules.HasValidLength).WithMessage(GenreNameRules.NameTooLongMessage)
            .MustAsync(BeUniqueName).WithMessage(GenreNameRules.DuplicateNameMessage);

        RuleFor(v => v.Description).MaximumLength(500);
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return !await GenreNameRules.IsTakenAsync(_context, name, excludedId: null, cancellationToken);
    }
}
