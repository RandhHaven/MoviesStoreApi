using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.CreateMovie;

public sealed class CreateMovieCommandValidator : ContentCommandValidator<CreateMovieCommand>
{
    public CreateMovieCommandValidator(IApplicationDbContext context) : base(context)
    {
        RuleFor(v => v.DurationMinutes).GreaterThan(0);
    }
}
