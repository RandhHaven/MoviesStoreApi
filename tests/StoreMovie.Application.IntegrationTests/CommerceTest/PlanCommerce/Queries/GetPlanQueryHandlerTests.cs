using FluentAssertions;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetAll;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetByFilters;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PlanCommerce.Queries;

public class GetPlanQueryHandlerTests : CommerceTestBase
{
    private GetPlanAllQueryHandler AllHandler => new GetPlanAllQueryHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);
    private GetPlanByIdQueryHandler ByIdHandler => new GetPlanByIdQueryHandler(Context, Mapper, IdentityService.Object, CurrentUserService.Object);

    [Theory]
    [InlineData(false, false, "BASIC,PREMIUM")]
    [InlineData(true, false, "BASIC,OLD,PREMIUM")]
    [InlineData(true, true, "BASIC,PREMIUM")]
    public async Task GetAll_ShouldShowInactivePlansOnlyToAdministrators_CheapestFirst(bool asAdministrator, bool onlyActive, string expected)
    {
        await SeedPlanAsync("PREMIUM", 3000m);
        await SeedPlanAsync("OLD", 2000m, active: false);
        await SeedPlanAsync("BASIC", 1000m);
        if (asAdministrator)
        {
            AsAdministrator();
        }

        var result = await AllHandler.Handle(new GetPlanAllQuery { OnlyActive = onlyActive }, CancellationToken.None);

        result.List.Select(p => p.Code).Should().Equal(expected.Split(','));
    }

    [Fact]
    public async Task GetById_ShouldReturnAnActivePlanToAnonymous()
    {
        var plan = await SeedPlanAsync("BASIC", 1000m);

        var dto = await ByIdHandler.Handle(new GetPlanByIdQuery { Id = plan.Id }, CancellationToken.None);

        dto.Code.Should().Be("BASIC");
        dto.Price.Should().Be(1000m);
        dto.Currency.Should().Be("ARS");
    }

    [Fact]
    public async Task GetById_ShouldHideAnInactivePlan_ExceptToAdministrators()
    {
        var plan = await SeedPlanAsync(active: false);
        AsViewer();

        Func<Task> act = () => ByIdHandler.Handle(new GetPlanByIdQuery { Id = plan.Id }, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>();

        AsAdministrator();
        (await ByIdHandler.Handle(new GetPlanByIdQuery { Id = plan.Id }, CancellationToken.None)).Active.Should().BeFalse();
    }
}
