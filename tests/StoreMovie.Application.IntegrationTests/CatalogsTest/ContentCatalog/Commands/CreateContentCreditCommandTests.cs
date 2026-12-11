using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.CreateContentCredit;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Application.IntegrationTests.CatalogsTest.Common;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.ContentCatalog.Commands;

public class CreateContentCreditCommandTests : CatalogTestBase
{
    [Fact]
    public async Task Handler_ShouldCreateCredit()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Keanu Reeves");
        var command = new CreateContentCreditCommand { ContentId = movie.Id, PersonId = person.Id, Role = CreditRole.Actor, CharacterName = "Neo", Order = 3 };

        var id = await new CreateContentCreditCommandHandler(Context).Handle(command, CancellationToken.None);

        var credit = await CreateContext().ContentCredits.SingleAsync(c => c.Id == id);
        credit.ContentId.Should().Be(movie.Id);
        credit.PersonId.Should().Be(person.Id);
        credit.Role.Should().Be(CreditRole.Actor);
        credit.CharacterName.Should().Be("Neo");
        credit.Order.Should().Be(3);
    }

    [Fact]
    public async Task Validator_ShouldPass_ForActorWithCharacter()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Keanu Reeves");

        var result = await new CreateContentCreditCommandValidator(Context).ValidateAsync(
            new CreateContentCreditCommand { ContentId = movie.Id, PersonId = person.Id, Role = CreditRole.Actor, CharacterName = "Neo" });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldAllowSamePersonWithAnotherRole()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Clint Eastwood");
        await SeedCreditAsync(movie.Id, person.Id, CreditRole.Actor);

        var result = await new CreateContentCreditCommandValidator(Context).ValidateAsync(
            new CreateContentCreditCommand { ContentId = movie.Id, PersonId = person.Id, Role = CreditRole.Director });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenPersonAlreadyHasTheRole()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Keanu Reeves");
        await SeedCreditAsync(movie.Id, person.Id, CreditRole.Actor);

        var result = await new CreateContentCreditCommandValidator(Context).ValidateAsync(
            new CreateContentCreditCommand { ContentId = movie.Id, PersonId = person.Id, Role = CreditRole.Actor });

        result.Errors.Should().Contain(e => e.ErrorMessage == "The person already has this role in the content.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenNonActorHasCharacterName()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Lana Wachowski");

        var result = await new CreateContentCreditCommandValidator(Context).ValidateAsync(
            new CreateContentCreditCommand { ContentId = movie.Id, PersonId = person.Id, Role = CreditRole.Director, CharacterName = "Neo" });

        result.Errors.Should().Contain(e => e.ErrorMessage == "Only actors can have a character name.");
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenContentOrPersonDoNotExist()
    {
        var result = await new CreateContentCreditCommandValidator(Context).ValidateAsync(
            new CreateContentCreditCommand { ContentId = Guid.NewGuid(), PersonId = Guid.NewGuid(), Role = CreditRole.Actor });

        result.Errors.Select(e => e.ErrorMessage).Should().Contain(new[] { "The content does not exist.", "The person does not exist." });
    }

    [Fact]
    public async Task Validator_ShouldFail_WhenOrderIsNegative()
    {
        var movie = await SeedMovieAsync();
        var person = await SeedPersonAsync("Keanu Reeves");

        var result = await new CreateContentCreditCommandValidator(Context).ValidateAsync(
            new CreateContentCreditCommand { ContentId = movie.Id, PersonId = person.Id, Role = CreditRole.Actor, Order = -1 });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateContentCreditCommand.Order));
    }
}
