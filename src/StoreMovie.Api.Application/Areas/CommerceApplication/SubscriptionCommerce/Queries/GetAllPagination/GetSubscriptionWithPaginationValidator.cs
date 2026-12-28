using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetAllPagination;

public sealed class GetSubscriptionWithPaginationValidator : AbstractValidator<GetSubscriptionWithPagination>
{
    public GetSubscriptionWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
        RuleFor(v => v.Search).MaximumLength(200);
    }
}
