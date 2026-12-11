using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;

public sealed class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator(IDateTime dateTime)
    {
        RuleFor(v => v.FullName).NotEmpty().MaximumLength(200);
        RuleFor(v => v.Biography).MaximumLength(4000);
        RuleFor(v => v.PhotoUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.PhotoUrl));
        // "Hoy" se calcula en cada validación, no al construir el validador.
        RuleFor(v => v.BirthDate).LessThan(v => dateTime.Now.Date).When(v => v.BirthDate.HasValue);
    }
}
