using FluentValidation;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.WatchProgressConsumption.Queries.GetAllPagination;

public sealed class GetWatchHistoryWithPaginationValidator : AbstractValidator<GetWatchHistoryWithPagination>
{
    public GetWatchHistoryWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
    }
}
