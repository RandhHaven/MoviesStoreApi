using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetAllPagination;

public sealed class GetPaymentWithPaginationValidator : AbstractValidator<GetPaymentWithPagination>
{
    public GetPaymentWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
        RuleFor(v => v.Status).IsInEnum();
        RuleFor(v => v.To)
            .GreaterThanOrEqualTo(v => v.From)
            .When(v => v.From.HasValue && v.To.HasValue);
    }
}
