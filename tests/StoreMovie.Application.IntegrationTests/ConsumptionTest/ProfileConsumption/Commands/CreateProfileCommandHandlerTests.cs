using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.CreateProfile;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Commands;

public class CreateProfileCommandHandlerTests : ConsumptionTestBase
{
    [Fact]
    public async Task Handle_ShouldPersistTheProfileInTheCurrentAccount()
    {
        var handler = new CreateProfileCommandHandler(Context, CurrentUserService.Object, Clock.Object);

        var id = await handler.Handle(new CreateProfileCommand
        {
            Name = "  Kids  ",
            AvatarUrl = "https://cdn.example/kids.png",
            IsKids = true,
            MaxAgeRating = AgeRating.Plus7,
            Language = "es"
        }, CancellationToken.None);

        var profile = await CreateContext().Profiles.SingleAsync(p => p.Id == id);
        profile.AccountId.Should().Be(ConsumerId);
        profile.Name.Should().Be("Kids", "el nombre se guarda sin los espacios de los extremos");
        profile.AvatarUrl.Should().Be("https://cdn.example/kids.png");
        profile.IsKids.Should().BeTrue();
        profile.MaxAgeRating.Should().Be(AgeRating.Plus7);
        profile.Language.Should().Be("es");
        profile.DateCreated.Should().Be(Now);
    }

    [Theory]
    [InlineData(null, 0, 1)]
    [InlineData(3, 10, 3)]
    [InlineData(3, 0, 3)]
    [InlineData(3, -1, 1)]
    public async Task Handle_ShouldLimitTheProfilesByTheCurrentPlan_OrToOneWithoutSubscription(int? planProfiles, int daysLeft, int expectedLimit)
    {
        if (planProfiles.HasValue)
        {
            await SeedCurrentPlanAsync(maxProfiles: planProfiles.Value, periodEnd: Now.Date.AddDays(daysLeft));
        }

        for (var i = 1; i < expectedLimit; i++)
        {
            await SeedProfileAsync(ConsumerId, $"Profile {i}");
        }

        var handler = new CreateProfileCommandHandler(Context, CurrentUserService.Object, Clock.Object);
        await handler.Handle(new CreateProfileCommand { Name = "Last allowed" }, CancellationToken.None);

        Func<Task> act = () => handler.Handle(new CreateProfileCommand { Name = "One more" }, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<ValidationException>()).Which;
        thrown.Errors.Values.SelectMany(m => m).Should().Contain(CreateProfileCommandHandler.ProfileLimitMessage);
        (await CreateContext().Profiles.CountAsync()).Should().Be(expectedLimit);
    }

    [Fact]
    public async Task Handle_ShouldNotCountTheProfilesNorThePlanOfOtherAccounts()
    {
        await SeedCurrentPlanAsync(OtherConsumerId, maxProfiles: 5);
        await SeedProfileAsync(OtherConsumerId, "Other");
        var handler = new CreateProfileCommandHandler(Context, CurrentUserService.Object, Clock.Object);

        var id = await handler.Handle(new CreateProfileCommand { Name = "Main" }, CancellationToken.None);

        (await CreateContext().Profiles.AnyAsync(p => p.Id == id)).Should().BeTrue();
        Func<Task> act = () => handler.Handle(new CreateProfileCommand { Name = "Second" }, CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task Handle_ShouldReturnValidationError_WhenAConcurrentRequestCreatedTheSameName()
    {
        // Otra petición guardó "Main" entre la validación y el guardado: el índice único rechaza el insert.
        await SeedCurrentPlanAsync();
        await SeedProfileAsync(ConsumerId, "Main");
        var indexViolation = new DbUpdateException(
            "An error occurred while saving the entity changes. See the inner exception for details.",
            new Exception("Cannot insert duplicate key row in object 'dbo.Profiles' with unique index 'IX_Profiles_AccountId_Name'."));
        var context = new Mock<IApplicationDbContext>();
        context.SetupGet(c => c.Profiles).Returns(Context.Profiles);
        context.SetupGet(c => c.Subscriptions).Returns(Context.Subscriptions);
        context.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(indexViolation);

        Func<Task> act = () => new CreateProfileCommandHandler(context.Object, CurrentUserService.Object, Clock.Object)
            .Handle(new CreateProfileCommand { Name = "main" }, CancellationToken.None);

        var thrown = (await act.Should().ThrowAsync<ValidationException>()).Which;
        thrown.Errors.Should().ContainKey("Name");
        thrown.InnerException.Should().BeSameAs(indexViolation, "el error original se conserva para el diagnóstico");
    }
}
