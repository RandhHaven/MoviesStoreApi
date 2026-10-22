using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Commands.DeleteGenre;

public sealed class DeleteGenreCommandValidator : AbstractValidator<DeleteGenreCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteGenreCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Id)
            .MustAsync(NotBeInUse).WithMessage("The genre is assigned to one or more contents. Deactivate it instead.");
    }

    private async Task<bool> NotBeInUse(Guid id, CancellationToken cancellationToken)
    {
        return !await _context.ContentGenres.AnyAsync(cg => cg.GenreId == id, cancellationToken);
    }
}
