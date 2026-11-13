using FluentAssertions;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class CreatePersonCommandValidatorTests
{
    private readonly CreatePersonCommandValidator _validator = new CreatePersonCommandValidator();

    [Fact]
    public void Validate_ShouldPass_WhenDataIsValid()
    {
        var result = _validator.Validate(new CreatePersonCommand { FullName = "Keanu Reeves", BirthDate = new DateTime(1964, 9, 2) });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldPass_WhenBirthDateIsMissing()
    {
        _validator.Validate(new CreatePersonCommand { FullName = "Keanu Reeves" }).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenFullNameIsEmpty()
    {
        var result = _validator.Validate(new CreatePersonCommand { FullName = "" });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePersonCommand.FullName));
    }

    [Fact]
    public void Validate_ShouldFail_WhenBirthDateIsNotInThePast()
    {
        var result = _validator.Validate(new CreatePersonCommand { FullName = "X", BirthDate = DateTime.Today.AddDays(1) });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePersonCommand.BirthDate));
    }

    [Fact]
    public void Validate_ShouldFail_WhenTextsAreTooLong()
    {
        var command = new CreatePersonCommand
        {
            FullName = new string('x', 201),
            Biography = new string('x', 4001),
            PhotoUrl = new string('x', 1001)
        };

        var result = _validator.Validate(command);

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(CreatePersonCommand.FullName),
            nameof(CreatePersonCommand.Biography),
            nameof(CreatePersonCommand.PhotoUrl)
        });
    }
}
