using FluentValidation;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.UserApplication.Commands.UpdateAccountStatus;

public sealed class UpdateAccountStatusCommandValidator : AbstractValidator<UpdateAccountStatusCommand>
{
    public const int NoteMaxLength = 500;

    public UpdateAccountStatusCommandValidator()
    {
        RuleFor(v => v.Id).NotEmpty();
        RuleFor(v => v.Status).IsInEnum();
        RuleFor(v => v.Reason)
            .NotNull()
            .When(v => v.Status != AccountStatus.Active)
            .WithMessage("A reason is required to block or disable an account.");
        RuleFor(v => v.Reason).IsInEnum();
        RuleFor(v => v.Note).MaximumLength(NoteMaxLength);
    }
}
