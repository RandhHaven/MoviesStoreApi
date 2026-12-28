using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Commands.DeleteProfile;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Commands;

/// <summary>
/// La lista, el progreso y las valoraciones del perfil se borran en cascada en SQL Server (no en InMemory);
/// aquí se verifica lo que resuelve el handler.
/// </summary>
public class DeleteProfileCommandHandlerTests : ConsumptionTestBase
{
    [Fact]
    public async Task Handle_ShouldRemoveTheProfile_KeepingTheOthers()
    {
        var profile = await SeedProfileAsync(ConsumerId, "Main");
        var kept = await SeedProfileAsync(ConsumerId, "Kids");

        var id = await new DeleteProfileCommandHandler(Context, CurrentUserService.Object)
            .Handle(new DeleteProfileCommand { Id = profile.Id }, CancellationToken.None);

        id.Should().Be(profile.Id);
        (await CreateContext().Profiles.Select(p => p.Id).ToListAsync()).Should().Equal(kept.Id);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_AndKeepTheProfile_WhenItBelongsToAnotherAccount()
    {
        var profile = await SeedProfileAsync(OtherConsumerId, "Main");

        Func<Task> act = () => new DeleteProfileCommandHandler(Context, CurrentUserService.Object)
            .Handle(new DeleteProfileCommand { Id = profile.Id }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        (await CreateContext().Profiles.AnyAsync(p => p.Id == profile.Id)).Should().BeTrue();
    }
}
