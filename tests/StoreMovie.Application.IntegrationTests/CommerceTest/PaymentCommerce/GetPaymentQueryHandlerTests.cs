using FluentAssertions;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetAllPagination;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetMyPaymentsPagination;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CommerceTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CommerceTest.PaymentCommerce;

public class GetPaymentQueryHandlerTests : CommerceTestBase
{
    [Fact]
    public async Task GetMine_ShouldReturnOnlyTheOwnPayments_LatestFirst()
    {
        AsConsumer();
        var plan = await SeedPlanAsync("BASIC");
        var method = await SeedMethodPaymentAsync("VISA");
        var first = await SeedPaymentAsync(plan.Id, method.Id);
        Clock.SetupGet(c => c.Now).Returns(Now.AddHours(1));
        var second = await SeedPaymentAsync(plan.Id, method.Id, status: PaymentStatus.Rejected);
        await SeedPaymentAsync(plan.Id, method.Id, OtherConsumerId);

        var page = await new GetMyPaymentWithPaginationHandler(Context, Mapper, CurrentUserService.Object)
            .Handle(new GetMyPaymentWithPagination(), CancellationToken.None);

        page.Items.Select(p => p.Id).Should().Equal(second.Id, first.Id);
        page.Items[0].PlanCode.Should().Be("BASIC");
        page.Items[0].PaymentMethodCode.Should().Be("VISA");
        page.Items[0].BankCode.Should().BeNull();
        page.Items[0].PromotionName.Should().BeNull();
    }

    [Fact]
    public async Task GetAll_ShouldFilterByStatusAccountAndDates()
    {
        var plan = await SeedPlanAsync();
        var method = await SeedMethodPaymentAsync();
        var today = await SeedPaymentAsync(plan.Id, method.Id);
        Clock.SetupGet(c => c.Now).Returns(Now.AddDays(1));
        var tomorrow = await SeedPaymentAsync(plan.Id, method.Id, OtherConsumerId, PaymentStatus.Rejected);

        await ShouldReturn(new GetPaymentWithPagination(), tomorrow.Id, today.Id);
        await ShouldReturn(new GetPaymentWithPagination { Status = PaymentStatus.Rejected }, tomorrow.Id);
        await ShouldReturn(new GetPaymentWithPagination { AccountId = ConsumerId }, today.Id);
        await ShouldReturn(new GetPaymentWithPagination { From = Now.Date.AddDays(1) }, tomorrow.Id);
        await ShouldReturn(new GetPaymentWithPagination { From = Now.Date, To = Now.Date }, today.Id);
    }

    [Fact]
    public void Validate_ShouldRejectInvalidFilters()
    {
        var validator = new GetPaymentWithPaginationValidator();

        validator.Validate(new GetPaymentWithPagination { From = Now, To = Now, Status = PaymentStatus.Approved }).IsValid.Should().BeTrue();
        validator.Validate(new GetPaymentWithPagination { From = Now, To = Now.AddDays(-1) }).IsValid.Should().BeFalse();
        validator.Validate(new GetPaymentWithPagination { Status = (PaymentStatus)9 }).IsValid.Should().BeFalse();
        validator.Validate(new GetPaymentWithPagination { PageSize = 101 }).IsValid.Should().BeFalse();
        new GetMyPaymentWithPaginationValidator().Validate(new GetMyPaymentWithPagination { PageNumber = 0 }).IsValid.Should().BeFalse();
    }

    private async Task ShouldReturn(GetPaymentWithPagination query, params Guid[] expectedIds)
    {
        (await new GetPaymentWithPaginationHandler(Context, Mapper).Handle(query, CancellationToken.None))
            .Items.Select(p => p.Id).Should().Equal(expectedIds);
    }
}
