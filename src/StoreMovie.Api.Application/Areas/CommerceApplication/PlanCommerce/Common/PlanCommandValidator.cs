using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;

/// <summary>
/// Reglas compartidas por los validadores de alta y modificación de planes (RN-12). La unicidad del código
/// la agrega cada validador, porque la modificación excluye al propio plan.
/// </summary>
public abstract class PlanCommandValidator<T> : AbstractValidator<T> where T : IPlanCommand
{
    public const int MaxProfilesLimit = 5;
    public const string BillingPeriodMessage = "The billing period must be 1, 3, 6 or 12 months.";
    public const string CurrencyMessage = "The currency must be a three-letter ISO 4217 code.";
    public const string ProductCategoryMessage = "The product category does not exist.";

    private static readonly int[] BillingPeriods = { 1, 3, 6, 12 };

    protected PlanCommandValidator(IApplicationDbContext context)
    {
        Context = context;

        RuleFor(v => v.Code)
            .NotEmpty()
            .Must(PlanCodeRules.HasValidLength).WithMessage(PlanCodeRules.CodeTooLongMessage);

        RuleFor(v => v.Name).NotEmpty().MaximumLength(100);
        RuleFor(v => v.Description).MaximumLength(500);
        RuleFor(v => v.Price).GreaterThan(0).ScalePrecision(2, 18);
        RuleFor(v => v.Currency).NotEmpty().Matches("^[A-Za-z]{3}\\z").WithMessage(CurrencyMessage);
        RuleFor(v => v.BillingPeriodMonths).Must(months => BillingPeriods.Contains(months)).WithMessage(BillingPeriodMessage);
        RuleFor(v => v.MaxQuality).IsInEnum();
        RuleFor(v => v.MaxProfiles).InclusiveBetween(1, MaxProfilesLimit);

        RuleFor(v => v.ProductCategoryId)
            .MustAsync(ProductCategoryExists).WithMessage(ProductCategoryMessage)
            .When(v => v.ProductCategoryId.HasValue);
    }

    protected IApplicationDbContext Context { get; }

    private async Task<bool> ProductCategoryExists(Guid? productCategoryId, CancellationToken cancellationToken)
    {
        return await Context.ProductCategories.AnyAsync(c => c.Id == productCategoryId, cancellationToken);
    }
}
