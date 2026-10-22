namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotion;

using FluentValidation;

public sealed class UpdatePromotionCommandValidator : AbstractValidator<UpdatePromotionCommand>
{
    public UpdatePromotionCommandValidator()
    {
        RuleFor(v => v.EndDate)
            .GreaterThanOrEqualTo(v => v.InitDate)
            .When(v => v.InitDate.HasValue && v.EndDate.HasValue);
    }
}
