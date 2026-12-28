using FluentAssertions;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Queries.GetAll;
using StoreMovie.Application.IntegrationTests.ConsumptionTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.ConsumptionTest.ProfileConsumption.Queries;

public class GetProfileAllQueryHandlerTests : ConsumptionTestBase
{
    [Fact]
    public async Task Handle_ShouldReturnOnlyTheProfilesOfTheCurrentAccount_InCreationOrder()
    {
        Clock.SetupGet(c => c.Now).Returns(Now);
        var main = await SeedProfileAsync(ConsumerId, "Main");
        Clock.SetupGet(c => c.Now).Returns(Now.AddMinutes(1));
        var kids = await SeedProfileAsync(ConsumerId, "Kids");
        await SeedProfileAsync(OtherConsumerId, "Other");

        var result = await new GetProfileAllQueryHandler(Context, Mapper, CurrentUserService.Object)
            .Handle(new GetProfileAllQuery(), CancellationToken.None);

        result.List.Select(p => p.Id).Should().Equal(main.Id, kids.Id);
        result.List[0].Name.Should().Be("Main");
    }

    [Fact]
    public async Task Handle_ShouldReturnAnEmptyList_WhenTheAccountHasNoProfiles()
    {
        await SeedProfileAsync(OtherConsumerId, "Other");

        var result = await new GetProfileAllQueryHandler(Context, Mapper, CurrentUserService.Object)
            .Handle(new GetProfileAllQuery(), CancellationToken.None);

        result.List.Should().BeEmpty();
    }
}
