using FluentValidation;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;

/// <summary>
/// Reglas compartidas por los validadores de alta y modificación de perfiles. La unicidad del nombre
/// la agrega cada validador, porque la modificación excluye al propio perfil.
/// </summary>
public abstract class ProfileCommandValidator<T> : AbstractValidator<T> where T : IProfileCommand
{
    /// <summary>
    /// Clasificación máxima de un perfil infantil.
    /// </summary>
    public const AgeRating KidsMaxAgeRating = AgeRating.Plus7;
    public const string KidsAgeRatingMessage = "A kids profile cannot have an age rating above Plus7.";

    protected ProfileCommandValidator(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        Context = context;
        CurrentUserService = currentUserService;

        RuleFor(v => v.Name)
            .NotEmpty()
            .Must(ProfileNameRules.HasValidLength).WithMessage(ProfileNameRules.NameTooLongMessage);

        RuleFor(v => v.AvatarUrl).MaximumLength(1000).MustBeHttpUrl().When(v => !string.IsNullOrEmpty(v.AvatarUrl));

        RuleFor(v => v.MaxAgeRating)
            .IsInEnum()
            .Must((command, rating) => !command.IsKids || rating <= KidsMaxAgeRating).WithMessage(KidsAgeRatingMessage);

        RuleFor(v => v.Language).MaximumLength(10);
    }

    protected IApplicationDbContext Context { get; }

    protected ICurrentUserService CurrentUserService { get; }
}
