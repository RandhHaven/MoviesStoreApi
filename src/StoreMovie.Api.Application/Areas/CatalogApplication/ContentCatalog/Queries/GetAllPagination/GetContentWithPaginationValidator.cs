using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Queries.GetAllPagination;

public sealed class GetContentWithPaginationValidator : AbstractValidator<GetContentWithPagination>
{
    public GetContentWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
        RuleFor(v => v.Search).MaximumLength(200);
        RuleFor(v => v.ContentType).IsInEnum();
    }
}
