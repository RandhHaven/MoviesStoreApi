namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotionValidityDate;

using FluentValidation;

public sealed class UpdatePromotionValidityDateCommandValidator : AbstractValidator<UpdatePromotionValidityDateCommand>
{
    public UpdatePromotionValidityDateCommandValidator()
    {
        RuleFor(v => v.EndDate)
            .GreaterThanOrEqualTo(v => v.InitDate)
            .When(v => v.InitDate.HasValue && v.EndDate.HasValue);
    }
}
