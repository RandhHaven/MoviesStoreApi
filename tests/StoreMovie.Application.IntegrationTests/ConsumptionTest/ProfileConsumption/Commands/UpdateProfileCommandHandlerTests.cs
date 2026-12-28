using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.UpdateProfile;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Commands;

public class UpdateProfileCommandHandlerTests : ConsumptionTestBase
{
    [Fact]
    public async Task Handle_ShouldUpdateTheProfile_AndReturnIt()
    {
        var profile = await SeedProfileAsync(ConsumerId, "Main");
        var handler = new UpdateProfileCommandHandler(Context, CurrentUserService.Object, Mapper);

        var dto = await handler.Handle(new UpdateProfileCommand
        {
            Id = profile.Id,
            Name = " Kids ",
            AvatarUrl = "https://cdn.example/kids.png",
            IsKids = true,
            MaxAgeRating = AgeRating.AllAges,
            Language = "en"
        }, CancellationToken.None);

        dto.Id.Should().Be(profile.Id);
        dto.Name.Should().Be("Kids");
        dto.IsKids.Should().BeTrue();
        dto.MaxAgeRating.Should().Be(AgeRating.AllAges);
        var stored = await CreateContext().Profiles.SingleAsync(p => p.Id == profile.Id);
        stored.Name.Should().Be("Kids");
        stored.AvatarUrl.Should().Be("https://cdn.example/kids.png");
        stored.Language.Should().Be("en");
        stored.AccountId.Should().Be(ConsumerId, "la cuenta del perfil no cambia");
        stored.LastDateModified.Should().Be(Now);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId, "Main");

        Func<Task> act = () => new UpdateProfileCommandHandler(Context, CurrentUserService.Object, Mapper)
            .Handle(new UpdateProfileCommand { Id = profile.Id, Name = "Mine now" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        (await CreateContext().Profiles.SingleAsync(p => p.Id == profile.Id)).Name.Should().Be("Main");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTheProfileDoesNotExist()
    {
        Func<Task> act = () => new UpdateProfileCommandHandler(Context, CurrentUserService.Object, Mapper)
            .Handle(new UpdateProfileCommand { Id = Guid.NewGuid(), Name = "Main" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
