using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.CountryConfiguration.Commands.CreateCountry;

public sealed class CreateCountryCommandValidator : AbstractValidator<CreateCountryCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateCountryCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Code)
            .GreaterThan(0)
            .MustAsync(BeUniqueCode).WithMessage("A country with the same code already exists.");

        RuleFor(v => v.Description).NotEmpty();
    }

    private async Task<bool> BeUniqueCode(int code, CancellationToken cancellationToken)
    {
        return !await _context.Countries.AnyAsync(c => c.Code == code, cancellationToken);
    }
}
