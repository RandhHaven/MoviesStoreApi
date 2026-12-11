using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;

public sealed class UpdateGenreCommandValidator : AbstractValidator<UpdateGenreCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateGenreCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Name)
            .NotEmpty()
            .Must(GenreNameRules.HasValidLength).WithMessage(GenreNameRules.NameTooLongMessage)
            .MustAsync(BeUniqueName).WithMessage(GenreNameRules.DuplicateNameMessage);

        RuleFor(v => v.Description).MaximumLength(500);
    }

    private async Task<bool> BeUniqueName(UpdateGenreCommand command, string name, CancellationToken cancellationToken)
    {
        return !await GenreNameRules.IsTakenAsync(_context, name, command.Id, cancellationToken);
    }
}
