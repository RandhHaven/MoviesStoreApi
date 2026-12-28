using FluentAssertions;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.CreatePlan;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PlanCommerce.Commands;

public class CreatePlanCommandValidatorTests : CommerceTestBase
{
    private CreatePlanCommandValidator Validator => new CreatePlanCommandValidator(Context);

    private static CreatePlanCommand ValidCommand() => new CreatePlanCommand
    {
        Code = "BASIC",
        Name = "Basic",
        Price = 4999.99m,
        MaxQuality = MediaQuality.HD,
        MaxProfiles = 1
    };

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(12)]
    public async Task Validate_ShouldPass_ForAValidPlan(int months)
    {
        var command = ValidCommand();
        command.BillingPeriodMonths = months;

        (await Validator.ValidateAsync(command)).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(24)]
    public async Task Validate_ShouldFail_WhenTheBillingPeriodIsNotAllowed(int months)
    {
        var command = ValidCommand();
        command.BillingPeriodMonths = months;

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.ErrorMessage == CreatePlanCommandValidator.BillingPeriodMessage);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ABCDEFGHIJKLMNOPQRSTU")]
    public async Task Validate_ShouldFail_WhenTheCodeIsEmptyOrTooLong(string code)
    {
        var command = ValidCommand();
        command.Code = code;

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.PropertyName == nameof(CreatePlanCommand.Code));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTheCodeExistsIgnoringCaseAndSpaces()
    {
        await SeedPlanAsync("BASIC");
        var command = ValidCommand();
        command.Code = " basic ";

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.ErrorMessage == PlanCodeRules.DuplicateCodeMessage);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("10.999")]
    public async Task Validate_ShouldFail_WhenThePriceIsNotPositiveOrHasMoreThanTwoDecimals(string price)
    {
        var command = ValidCommand();
        command.Price = decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture);

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.PropertyName == nameof(CreatePlanCommand.Price));
    }

    [Theory]
    [InlineData("AR")]
    [InlineData("PESO")]
    [InlineData("A1S")]
    [InlineData("")]
    public async Task Validate_ShouldFail_WhenTheCurrencyIsNotAnIsoCode(string currency)
    {
        var command = ValidCommand();
        command.Currency = currency;

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.PropertyName == nameof(CreatePlanCommand.Currency));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Validate_ShouldFail_WhenTheProfilesAreOutOfRange(int maxProfiles)
    {
        var command = ValidCommand();
        command.MaxProfiles = maxProfiles;

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.PropertyName == nameof(CreatePlanCommand.MaxProfiles));
    }

    [Fact]
    public async Task Validate_ShouldFail_WhenTheQualityIsNotDefined()
    {
        var command = ValidCommand();
        command.MaxQuality = 0;

        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.PropertyName == nameof(CreatePlanCommand.MaxQuality));
    }

    [Fact]
    public async Task Validate_ShouldRequireAnExistingProductCategory()
    {
        var category = await SeedAsync(new ProductCategory { Description = "Streaming" });
        var command = ValidCommand();

        command.ProductCategoryId = category.Id;
        (await Validator.ValidateAsync(command)).IsValid.Should().BeTrue();

        command.ProductCategoryId = Guid.NewGuid();
        (await Validator.ValidateAsync(command)).Errors.Should().Contain(e => e.ErrorMessage == CreatePlanCommandValidator.ProductCategoryMessage);
    }
}
