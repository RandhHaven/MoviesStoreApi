using FluentValidation;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.UpdateProfile;

public sealed class UpdateProfileCommandValidator : ProfileCommandValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator(IApplicationDbContext context, ICurrentUserService currentUserService)
        : base(context, currentUserService)
    {
        RuleFor(v => v.Name)
            .MustAsync(BeUniqueName).WithMessage(ProfileNameRules.DuplicateNameMessage);
    }

    private async Task<bool> BeUniqueName(UpdateProfileCommand command, string name, CancellationToken cancellationToken)
    {
        return !await ProfileNameRules.IsTakenAsync(Context, CurrentUserService.UserId, name, command.Id, cancellationToken);
    }
}
