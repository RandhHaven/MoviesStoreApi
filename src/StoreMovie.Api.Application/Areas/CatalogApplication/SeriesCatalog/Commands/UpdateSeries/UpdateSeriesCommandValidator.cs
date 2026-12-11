using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.SeriesCatalog.Commands.UpdateSeries;

public sealed class UpdateSeriesCommandValidator : ContentCommandValidator<UpdateSeriesCommand>
{
    public UpdateSeriesCommandValidator(IApplicationDbContext context, IDateTime dateTime) : base(context, dateTime)
    {
        RuleFor(v => v.EndYear)
            .GreaterThanOrEqualTo(v => v.ReleaseYear)
            .When(v => v.EndYear.HasValue);

        RuleFor(v => v.EndYear)
            .Null().WithMessage("An ongoing series cannot have an end year.")
            .When(v => v.Ongoing);
    }
}
