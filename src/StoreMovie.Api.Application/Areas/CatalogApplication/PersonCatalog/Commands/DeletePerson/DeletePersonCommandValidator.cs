using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.DeletePerson;

public sealed class DeletePersonCommandValidator : AbstractValidator<DeletePersonCommand>
{
    private readonly IApplicationDbContext _context;

    public DeletePersonCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Id)
            .MustAsync(NotHaveCredits).WithMessage("The person has credits in one or more contents. Remove the credits first.");
    }

    private async Task<bool> NotHaveCredits(Guid id, CancellationToken cancellationToken)
    {
        return !await _context.ContentCredits.AnyAsync(cc => cc.PersonId == id, cancellationToken);
    }
}
