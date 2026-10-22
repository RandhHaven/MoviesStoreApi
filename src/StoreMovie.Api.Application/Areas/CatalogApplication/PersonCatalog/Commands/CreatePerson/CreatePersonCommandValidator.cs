using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;

public sealed class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator()
    {
        RuleFor(v => v.FullName).NotEmpty().MaximumLength(200);
        RuleFor(v => v.Biography).MaximumLength(4000);
        RuleFor(v => v.PhotoUrl).MaximumLength(1000);
        RuleFor(v => v.BirthDate).LessThan(DateTime.Today).When(v => v.BirthDate.HasValue);
    }
}
