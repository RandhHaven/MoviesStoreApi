using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.DeletePromotion;
using FluentAssertions;
using NUnit.Framework;
using StoreMovie.Application.IntegrationTests;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Application.IntegrationTests.AreasTest.PromotionTest.Commands;

using static Testing;

public class DeletePromotionTests : TestBase
{
    [Test]
    public async Task ShouldRequireValidTodoListId()
    {
        var command = new DeletePromotionCommand { Id = Guid.NewGuid() };
        await FluentActions.Invoking(() => SendAsync(command)).Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task ShouldDeleteTodoList()
    {
        var listId = await SendAsync(new CreatePromotionCommand
        {
            Active = true
        });

        await SendAsync(new DeletePromotionCommand
        {
            Id = listId
        });

        var list = await FindAsync<Promotion>(listId);

        list.Should().BeNull();
    }
}
