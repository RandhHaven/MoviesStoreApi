using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Common;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Common;

public class ProfileNameRulesTests : ConsumptionTestBase
{
    [Fact]
    public void IsUniqueNameViolation_ShouldRecognizeTheIndexInAnInnerException()
    {
        var exception = new DbUpdateException(
            "An error occurred while saving the entity changes. See the inner exception for details.",
            new Exception("Cannot insert duplicate key row in object 'dbo.Profiles' with unique index 'IX_Profiles_AccountId_Name'."));

        ProfileNameRules.IsUniqueNameViolation(exception).Should().BeTrue();
    }

    [Theory]
    [InlineData("Cannot insert duplicate key row in object 'dbo.Genres' with unique index 'IX_Genres_Name'.")]
    [InlineData("The INSERT statement conflicted with the FOREIGN KEY constraint \"FK_Profiles_AspNetUsers_AccountId\".")]
    public void IsUniqueNameViolation_ShouldIgnoreOtherFailures(string innerMessage)
    {
        var exception = new DbUpdateException("An error occurred while saving the entity changes.", new Exception(innerMessage));

        ProfileNameRules.IsUniqueNameViolation(exception).Should().BeFalse();
    }

    [Fact]
    public void HasValidLength_ShouldMeasureWithoutSurroundingSpaces()
    {
        ProfileNameRules.HasValidLength(" " + new string('x', ProfileNameRules.MaxNameLength) + " ").Should().BeTrue();
        ProfileNameRules.HasValidLength(new string('x', ProfileNameRules.MaxNameLength + 1)).Should().BeFalse();
    }

    [Theory]
    [InlineData("Main")]
    [InlineData("MAIN")]
    [InlineData("  main  ")]
    public async Task IsTakenAsync_ShouldIgnoreCaseAndSurroundingSpaces(string name)
    {
        await SeedProfileAsync(ConsumerId, "Main");

        (await ProfileNameRules.IsTakenAsync(Context, ConsumerId, name, excludedId: null, CancellationToken.None)).Should().BeTrue();
    }

    [Fact]
    public async Task IsTakenAsync_ShouldOnlyLookAtTheGivenAccount()
    {
        await SeedProfileAsync(OtherConsumerId, "Main");

        (await ProfileNameRules.IsTakenAsync(Context, ConsumerId, "Main", excludedId: null, CancellationToken.None)).Should().BeFalse();
    }

    [Fact]
    public async Task IsTakenAsync_ShouldIgnoreTheExcludedProfile()
    {
        var profile = await SeedProfileAsync(ConsumerId, "Main");

        (await ProfileNameRules.IsTakenAsync(Context, ConsumerId, "Main", profile.Id, CancellationToken.None)).Should().BeFalse();
    }
}
