using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;

public sealed class CreatePromotionCommandValidator : AbstractValidator<CreatePromotionCommand>
{
    private readonly IApplicationDbContext context;

    public CreatePromotionCommandValidator(IApplicationDbContext _context)
    {
        context = _context;

        RuleFor(v => v.Code)
            .GreaterThan(0)
            .MustAsync(BeUniqueCode).WithMessage("A promotion with the same code already exists.");

        RuleFor(v => v.PromotionName).NotEmpty().MaximumLength(200);

        RuleFor(v => v.EndDate)
            .GreaterThanOrEqualTo(v => v.InitDate)
            .When(v => v.InitDate.HasValue && v.EndDate.HasValue);
    }

    private async Task<bool> BeUniqueCode(int code, CancellationToken cancellationToken)
    {
        return !await context.Promotions.AnyAsync(p => p.Code == code, cancellationToken);
    }
}
