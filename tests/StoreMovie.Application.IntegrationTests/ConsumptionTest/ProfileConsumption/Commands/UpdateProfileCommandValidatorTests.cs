using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.UpdateProfile;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Commands;

public class UpdateProfileCommandValidatorTests : ConsumptionTestBase
{
    private UpdateProfileCommandValidator Validator => new UpdateProfileCommandValidator(Context, CurrentUserService.Object);

    [Fact]
    public async Task Validate_ShouldPass_WhenKeepingItsOwnName()
    {
        var profile = await SeedProfileAsync(ConsumerId, "Main");

        var result = await Validator.ValidateAsync(new UpdateProfileCommand { Id = profile.Id, Name = "MAIN" });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenNameBelongsToAnotherProfileOfTheAccount()
    {
        await SeedProfileAsync(ConsumerId, "Main");
        var profile = await SeedProfileAsync(ConsumerId, "Kids");

        var result = await Validator.ValidateAsync(new UpdateProfileCommand { Id = profile.Id, Name = "main" });

        result.Errors.Should().Contain(e => e.ErrorMessage == ProfileNameRules.DuplicateNameMessage);
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenAKidsProfileIsAbovePlus7()
    {
        var profile = await SeedProfileAsync(ConsumerId, "Kids");

        var result = await Validator.ValidateAsync(new UpdateProfileCommand { Id = profile.Id, Name = "Kids", IsKids = true, MaxAgeRating = AgeRating.Plus13 });

        result.Errors.Should().Contain(e => e.ErrorMessage == UpdateProfileCommandValidator.KidsAgeRatingMessage);
    }
}
