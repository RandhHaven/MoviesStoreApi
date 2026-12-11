using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.CreateMovie;

public sealed class CreateMovieCommandValidator : ContentCommandValidator<CreateMovieCommand>
{
    public CreateMovieCommandValidator(IApplicationDbContext context, IDateTime dateTime) : base(context, dateTime)
    {
        RuleFor(v => v.DurationMinutes).GreaterThan(0);
    }
}
