using FluentValidation;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.UpdatePlan;

public sealed class UpdatePlanCommandValidator : PlanCommandValidator<UpdatePlanCommand>
{
    public UpdatePlanCommandValidator(IApplicationDbContext context) : base(context)
    {
        RuleFor(v => v.Code).MustAsync(BeUniqueCode).WithMessage(PlanCodeRules.DuplicateCodeMessage);
    }

    private async Task<bool> BeUniqueCode(UpdatePlanCommand command, string code, CancellationToken cancellationToken)
    {
        return !await PlanCodeRules.IsTakenAsync(Context, code, command.Id, cancellationToken);
    }
}
