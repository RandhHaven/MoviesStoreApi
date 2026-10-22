using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.CreateGenre;

public sealed class CreateGenreCommandValidator : AbstractValidator<CreateGenreCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateGenreCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Name)
            .NotEmpty().MaximumLength(100)
            .MustAsync(BeUniqueName).WithMessage("A genre with the same name already exists.");

        RuleFor(v => v.Description).MaximumLength(500);
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return !await _context.Genres.AnyAsync(g => g.Name == name, cancellationToken);
    }
}
