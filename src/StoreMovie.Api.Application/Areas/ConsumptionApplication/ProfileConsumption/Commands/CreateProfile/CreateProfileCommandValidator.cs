using FluentValidation;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;

public sealed class CreateProfileCommandValidator : ProfileCommandValidator<CreateProfileCommand>
{
    public CreateProfileCommandValidator(IApplicationDbContext context, ICurrentUserService currentUserService)
        : base(context, currentUserService)
    {
        RuleFor(v => v.Name)
            .MustAsync(BeUniqueName).WithMessage(ProfileNameRules.DuplicateNameMessage);
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return !await ProfileNameRules.IsTakenAsync(Context, CurrentUserService.UserId, name, excludedId: null, cancellationToken);
    }
}
