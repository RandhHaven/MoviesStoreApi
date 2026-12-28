using FluentValidation;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;

public sealed class CreatePlanCommandValidator : PlanCommandValidator<CreatePlanCommand>
{
    public CreatePlanCommandValidator(IApplicationDbContext context) : base(context)
    {
        RuleFor(v => v.Code).MustAsync(BeUniqueCode).WithMessage(PlanCodeRules.DuplicateCodeMessage);
    }

    private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
    {
        return !await PlanCodeRules.IsTakenAsync(Context, code, excludedId: null, cancellationToken);
    }
}
