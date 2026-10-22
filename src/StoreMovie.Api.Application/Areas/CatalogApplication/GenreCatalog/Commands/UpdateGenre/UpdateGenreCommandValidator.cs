using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.UpdateGenre;

public sealed class UpdateGenreCommandValidator : AbstractValidator<UpdateGenreCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateGenreCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Name)
            .NotEmpty().MaximumLength(100)
            .MustAsync(BeUniqueName).WithMessage("A genre with the same name already exists.");

        RuleFor(v => v.Description).MaximumLength(500);
    }

    private async Task<bool> BeUniqueName(UpdateGenreCommand command, string name, CancellationToken cancellationToken)
    {
        return !await _context.Genres.AnyAsync(g => g.Id != command.Id && g.Name == name, cancellationToken);
    }
}
