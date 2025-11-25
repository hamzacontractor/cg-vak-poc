using FluentValidation.TestHelper;
using POC.Application.Commands.EchoText;
using POC.Domain.Constants;
using Xunit;

namespace POC.Application.Tests.Commands.EchoText;

public class EchoTextValidatorTests
{
    private readonly EchoTextValidator _validator;

    public EchoTextValidatorTests()
    {
        _validator = new EchoTextValidator();
    }

    [Theory]
    [InlineData("Hello World")]
    [InlineData("Test123")]
    public void Validate_WithValidText_PassesValidation(string validText)
    {
        // Arrange
        var command = new EchoTextCommand { Text = validText };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_WithEmptyOrNullText_FailsValidation(string? emptyText)
    {
        // Arrange
        var command = new EchoTextCommand { Text = emptyText! };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Text);
    }

    [Fact]
    public void Validate_WithTextTooLong_FailsValidation()
    {
        // Arrange
        var longText = new string('a', TextValidationConstants.MaxTextLength + 1);
        var command = new EchoTextCommand { Text = longText };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Text);
    }

    [Theory]
    [InlineData("Hello@World")]
    [InlineData("Test#123")]
    public void Validate_WithSpecialCharacters_FailsValidation(string invalidText)
    {
        // Arrange
        var command = new EchoTextCommand { Text = invalidText };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Text);
    }
}
