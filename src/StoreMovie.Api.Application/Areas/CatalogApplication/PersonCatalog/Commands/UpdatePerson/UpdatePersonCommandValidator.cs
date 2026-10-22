using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.UpdatePerson;

public sealed class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator()
    {
        RuleFor(v => v.FullName).NotEmpty().MaximumLength(200);
        RuleFor(v => v.Biography).MaximumLength(4000);
        RuleFor(v => v.PhotoUrl).MaximumLength(1000);
        RuleFor(v => v.BirthDate).LessThan(DateTime.Today).When(v => v.BirthDate.HasValue);
    }
}
