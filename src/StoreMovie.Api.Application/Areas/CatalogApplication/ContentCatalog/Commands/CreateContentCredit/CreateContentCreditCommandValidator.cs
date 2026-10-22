using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.CreateContentCredit;

public sealed class CreateContentCreditCommandValidator : AbstractValidator<CreateContentCreditCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateContentCreditCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.ContentId)
            .MustAsync(ContentExists).WithMessage("The content does not exist.");

        RuleFor(v => v.PersonId)
            .MustAsync(PersonExists).WithMessage("The person does not exist.");

        RuleFor(v => v.Role)
            .IsInEnum()
            .MustAsync(BeUniqueCredit).WithMessage("The person already has this role in the content.");

        RuleFor(v => v.CharacterName).MaximumLength(200);

        RuleFor(v => v.CharacterName)
            .Empty().WithMessage("Only actors can have a character name.")
            .When(v => v.Role != CreditRole.Actor);

        RuleFor(v => v.Order).GreaterThanOrEqualTo(0);
    }

    private async Task<bool> ContentExists(Guid contentId, CancellationToken cancellationToken)
    {
        return await _context.Contents.AnyAsync(c => c.Id == contentId, cancellationToken);
    }

    private async Task<bool> PersonExists(Guid personId, CancellationToken cancellationToken)
    {
        return await _context.People.AnyAsync(p => p.Id == personId, cancellationToken);
    }

    private async Task<bool> BeUniqueCredit(CreateContentCreditCommand command, CreditRole role, CancellationToken cancellationToken)
    {
        return !await _context.ContentCredits.AnyAsync(
            cc => cc.ContentId == command.ContentId && cc.PersonId == command.PersonId && cc.Role == role,
            cancellationToken);
    }
}
