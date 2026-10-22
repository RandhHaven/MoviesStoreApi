using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MovieCatalog.Commands.UpdateMovie;

public sealed class UpdateMovieCommandValidator : ContentCommandValidator<UpdateMovieCommand>
{
    public UpdateMovieCommandValidator(IApplicationDbContext context) : base(context)
    {
        RuleFor(v => v.DurationMinutes).GreaterThan(0);
    }
}
