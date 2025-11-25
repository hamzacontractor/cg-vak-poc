using FluentAssertions;
using POC.Domain.Constants;
using POC.Domain.ValueObjects;
using Xunit;

namespace POC.Domain.Tests.ValueObjects;

public class TextInputTests
{
    [Theory]
    [InlineData("Hello123")]
    [InlineData("Test ABC")]
    [InlineData("a")]
    [InlineData("1234567890")]
    public void Create_WithValidText_ReturnsTextInput(string validText)
    {
        // Act
        var result = TextInput.Create(validText);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(validText);
    }

    [Fact]
    public void Create_WithTextContainingSpaces_TrimsAndReturnsTextInput()
    {
        // Arrange
        var textWithSpaces = "  Abcd 123  ";

        // Act
        var result = TextInput.Create(textWithSpaces);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be("Abcd 123");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyOrNullText_ThrowsException(string emptyText)
    {
        // Act
        Action act = () => TextInput.Create(emptyText);

        // Assert
        act.Should().Throw<Exception>()
            .WithMessage(TextValidationConstants.TextRequiredErrorMessage);
    }

    [Fact]
    public void Create_WithTextTooLong_ThrowsException()
    {
        // Arrange
        var longText = new string('a', TextValidationConstants.MaxTextLength + 1);

        // Act
        Action act = () => TextInput.Create(longText);

        // Assert
        act.Should().Throw<Exception>()
            .WithMessage(TextValidationConstants.TextLengthErrorMessage);
    }

    [Fact]
    public void Create_WithMaxLengthText_ReturnsTextInput()
    {
        // Arrange
        var maxLengthText = new string('a', TextValidationConstants.MaxTextLength);

        // Act
        var result = TextInput.Create(maxLengthText);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(maxLengthText);
    }

    [Theory]
    [InlineData("Hello@World")]
    [InlineData("Test#123")]
    [InlineData("Text!")]
    [InlineData("test-value")]
    [InlineData("hello_world")]
    public void Create_WithSpecialCharacters_ThrowsException(string invalidText)
    {
        // Act
        Action act = () => TextInput.Create(invalidText);

        // Assert
        act.Should().Throw<Exception>()
            .WithMessage(TextValidationConstants.AlphanumericPatternErrorMessage);
    }

    [Theory]
    [InlineData("abc\tdef")]
    [InlineData("abc\ndef")]
    public void Create_WithWhitespaceCharacters_Succeeds(string textWithWhitespace)
    {
        // Note: Regex \s matches all whitespace including tabs and newlines
        // Act
        Action act = () => TextInput.Create(textWithWhitespace);

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void Equals_WithSameValue_ReturnsTrue()
    {
        // Arrange
        var text1 = TextInput.Create("Abcd");
        var text2 = TextInput.Create("Abcd");

        // Act & Assert
        text1.Equals(text2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValue_ReturnsFalse()
    {
        // Arrange
        var text1 = TextInput.Create("Abcd");
        var text2 = TextInput.Create("Efgh");

        // Act & Assert
        text1.Equals(text2).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ReturnsSameHashCode()
    {
        // Arrange
        var text1 = TextInput.Create("Abcd 123");
        var text2 = TextInput.Create("Abcd 123");

        // Act & Assert
        text1.GetHashCode().Should().Be(text2.GetHashCode());
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        // Arrange
        var text = TextInput.Create("Abcd 123");

        // Act
        var result = text.ToString();

        // Assert
        result.Should().Be("Abcd 123");
    }
}

