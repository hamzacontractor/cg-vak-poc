using FluentAssertions;
using POC.Domain.Services;
using POC.Domain.ValueObjects;
using Xunit;

namespace POC.Domain.Tests.Services;

public class TextValidatorTests
{
    private readonly TextValidator _validator;

    public TextValidatorTests()
    {
        _validator = new TextValidator();
    }

    [Fact]
    public void IsValid_WithValidText_ReturnsTrue()
    {
        // Arrange
        var textInput = TextInput.Create("Abcd 123");

        // Act
        var result = _validator.IsValid(textInput);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WithNullTextInput_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValid(null!);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Validate_WithValidText_ReturnsSuccessResult()
    {
        // Arrange
        var textInput = TextInput.Create("Abcd 123");

        // Act
        var result = _validator.Validate(textInput);

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }
}
