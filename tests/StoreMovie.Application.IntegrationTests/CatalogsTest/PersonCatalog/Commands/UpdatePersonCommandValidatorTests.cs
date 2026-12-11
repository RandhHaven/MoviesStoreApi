using FluentAssertions;
using Moq;
using StoreMovie.Api.Application.Areas.CatalogApplication.PersonCatalog.Commands.UpdatePerson;
using StoreMovie.Api.Application.Common.Interfaces;
using Xunit;

namespace StoreMovie.Application.IntegrationTests.CatalogsTest.PersonCatalog.Commands;

public class UpdatePersonCommandValidatorTests
{
    private static readonly DateTime Today = new DateTime(2026, 10, 24);

    private readonly Mock<IDateTime> _clock = new Mock<IDateTime>();
    private readonly UpdatePersonCommandValidator _validator;

    public UpdatePersonCommandValidatorTests()
    {
        _clock.SetupGet(c => c.Now).Returns(Today.AddHours(10));
        _validator = new UpdatePersonCommandValidator(_clock.Object);
    }

    [Fact]
    public void Validate_ShouldReadTheClockWhenValidating_NotWhenConstructed()
    {
        // Al día siguiente, la fecha que era "hoy" al construir el validador ya es válida.
        _clock.SetupGet(c => c.Now).Returns(Today.AddDays(1).AddHours(10));

        _validator.Validate(new UpdatePersonCommand { Id = Guid.NewGuid(), FullName = "X", BirthDate = Today }).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///fotos/keanu.jpg")]
    public void Validate_ShouldFail_WhenPhotoUrlIsNotHttp(string photoUrl)
    {
        var result = _validator.Validate(new UpdatePersonCommand { Id = Guid.NewGuid(), FullName = "X", PhotoUrl = photoUrl });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdatePersonCommand.PhotoUrl));
    }

    [Fact]
    public void Validate_ShouldPass_WhenDataIsValid()
    {
        var result = _validator.Validate(new UpdatePersonCommand { Id = Guid.NewGuid(), FullName = "Keanu Reeves", BirthDate = Today.AddDays(-1) });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenBirthDateIsToday()
    {
        var result = _validator.Validate(new UpdatePersonCommand { Id = Guid.NewGuid(), FullName = "X", BirthDate = Today });

        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdatePersonCommand.BirthDate));
    }

    [Fact]
    public void Validate_ShouldFail_WhenFullNameIsEmptyOrTextsTooLong()
    {
        var command = new UpdatePersonCommand { Id = Guid.NewGuid(), FullName = "", Biography = new string('x', 4001) };

        var result = _validator.Validate(command);

        result.Errors.Select(e => e.PropertyName).Should().Contain(new[]
        {
            nameof(UpdatePersonCommand.FullName),
            nameof(UpdatePersonCommand.Biography)
        });
    }
}
