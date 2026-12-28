using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetPlanQuote;

public sealed class GetPlanQuoteQueryValidator : PaymentCommandValidator<GetPlanQuoteQuery>
{
    public GetPlanQuoteQueryValidator(IApplicationDbContext context) : base(context)
    {
    }
}
