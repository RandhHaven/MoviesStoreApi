using FluentAssertions;
using Moq;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.CreatePerson;
using StoreMovie.Api.Application.Common.Interfaces;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class CreatePersonCommandValidatorTests
{
    private static readonly DateTime Today = new DateTime(2026, 10, 24);

    private readonly Mock<IDateTime> _clock = new Mock<IDateTime>();
    private readonly CreatePersonCommandValidator _validator;

    public CreatePersonCommandValidatorTests()
    {
        _clock.SetupGet(c => c.Now).Returns(Today.AddHours(10));
        _validator = new CreatePersonCommandValidator(_clock.Object);
    }

    [Fact]
    public void Validate_ShouldReadTheClockWhenValidating_NotWhenConstructed()
    {
        // Al día siguiente, la fecha que era "hoy" al construir el validador ya es válida.
        _clock.SetupGet(c => c.Now).Returns(Today.AddDays(1).AddHours(10));

        _validator.Validate(new CreatePersonCommand { FullName = "X", BirthDate = Today }).IsValid.Should().BeTrue();
    }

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
    public void Validate_ShouldPass_WhenBirthDateIsYesterday()
    {
        _validator.Validate(new CreatePersonCommand { FullName = "X", BirthDate = Today.AddDays(-1) }).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)] // hoy no se admite
    [InlineData(1)]
    public void Validate_ShouldFail_WhenBirthDateIsNotInThePast(int daysFromToday)
    {
        var result = _validator.Validate(new CreatePersonCommand { FullName = "X", BirthDate = Today.AddDays(daysFromToday) });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePersonCommand.BirthDate));
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://blob.example/keanu.jpg")]
    public void Validate_ShouldFail_WhenPhotoUrlIsNotHttp(string photoUrl)
    {
        var result = _validator.Validate(new CreatePersonCommand { FullName = "X", PhotoUrl = photoUrl });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePersonCommand.PhotoUrl));
    }

    [Fact]
    public void Validate_ShouldFail_WhenFullNameIsEmpty()
    {
        var result = _validator.Validate(new CreatePersonCommand { FullName = "" });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePersonCommand.FullName));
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
