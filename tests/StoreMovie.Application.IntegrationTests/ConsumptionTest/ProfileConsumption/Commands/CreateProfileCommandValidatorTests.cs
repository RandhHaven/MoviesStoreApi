using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.Common;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Commands;

public class CreateProfileCommandValidatorTests : ConsumptionTestBase
{
    private CreateProfileCommandValidator Validator => new CreateProfileCommandValidator(Context, CurrentUserService.Object);

    [Fact]
    public async Task Validate_ShouldPass_ForAValidProfile()
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand
        {
            Name = "Main",
            AvatarUrl = "https://cdn.example/avatar.png",
            MaxAgeRating = AgeRating.Plus16,
            Language = "es"
        });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Validate_ShouldFail_WhenNameIsEmpty(string name)
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = name });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProfileCommand.Name));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameIsTooLong()
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = new string('x', ProfileNameRules.MaxNameLength + 1) });

        result.Errors.Should().Contain(e => e.ErrorMessage == ProfileNameRules.NameTooLongMessage);
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTheAccountAlreadyHasThatNameIgnoringCase()
    {
        await SeedProfileAsync(ConsumerId, "Main");

        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = " main " });

        result.Errors.Should().Contain(e => e.ErrorMessage == ProfileNameRules.DuplicateNameMessage);
    }

    [Fact]
    public async Task Validate_ShouldPass_WhenAnotherAccountHasThatName()
    {
        await SeedProfileAsync(OtherConsumerId, "Main");

        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = "Main" });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(AgeRating.AllAges)]
    [InlineData(AgeRating.Plus7)]
    public async Task Validate_ShouldPass_WhenAKidsProfileIsUpToPlus7(AgeRating rating)
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = "Kids", IsKids = true, MaxAgeRating = rating });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(AgeRating.Plus13)]
    [InlineData(AgeRating.Plus18)]
    public async Task Validate_ShouldFail_WhenAKidsProfileIsAbovePlus7(AgeRating rating)
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = "Kids", IsKids = true, MaxAgeRating = rating });

        result.Errors.Should().Contain(e => e.ErrorMessage == CreateProfileCommandValidator.KidsAgeRatingMessage);
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTheAgeRatingIsNotDefined()
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = "Main", MaxAgeRating = (AgeRating)5 });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProfileCommand.MaxAgeRating));
    }

    [Theory]
    [InlineData("ftp://cdn.example/avatar.png")]
    [InlineData("javascript:alert(1)")]
    [InlineData(" https://cdn.example/avatar.png")]
    public async Task Validate_ShouldFail_WhenTheAvatarIsNotAnHttpUrl(string avatarUrl)
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = "Main", AvatarUrl = avatarUrl });

        result.Errors.Should().Contain(e => e.ErrorMessage == UrlValidationExtensions.HttpUrlMessage);
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTheLanguageIsTooLong()
    {
        var result = await Validator.ValidateAsync(new CreateProfileCommand { Name = "Main", Language = new string('x', 11) });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProfileCommand.Language));
    }
}
