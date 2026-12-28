using FluentValidation;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.RatingConsumption.Queries.GetAllPagination;

public sealed class GetContentRatingWithPaginationValidator : AbstractValidator<GetContentRatingWithPagination>
{
    public GetContentRatingWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
    }
}
