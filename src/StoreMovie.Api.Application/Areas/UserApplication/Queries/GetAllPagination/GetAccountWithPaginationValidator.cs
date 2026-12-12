using FluentValidation;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAllPagination;

public sealed class GetAccountWithPaginationValidator : AbstractValidator<GetAccountWithPagination>
{
    private static readonly string[] KnownRoles = { Roles.Administrator, Roles.Consumer };

    public GetAccountWithPaginationValidator()
    {
        RuleFor(v => v.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
        RuleFor(v => v.Search).MaximumLength(200);
        RuleFor(v => v.Status).IsInEnum();
        RuleFor(v => v.Role)
            .Must(role => KnownRoles.Contains(role))
            .When(v => !string.IsNullOrWhiteSpace(v.Role))
            .WithMessage($"The role must be one of: {string.Join(", ", KnownRoles)}.");
    }
}
