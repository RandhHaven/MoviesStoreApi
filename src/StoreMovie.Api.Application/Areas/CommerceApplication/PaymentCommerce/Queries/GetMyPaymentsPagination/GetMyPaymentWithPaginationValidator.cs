using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetMyPaymentsPagination;

public sealed class GetMyPaymentWithPaginationValidator : AbstractValidator<GetMyPaymentWithPagination>
{
    public GetMyPaymentWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
    }
}
