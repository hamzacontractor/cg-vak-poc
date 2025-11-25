using POC.Domain.Constants;
using POC.Domain.ValueObjects;

namespace POC.Domain.Services;

/// <summary>
/// Interface for text validation service
/// </summary>
public interface ITextValidator
{
    /// <summary>
    /// Validates a TextInput object
    /// </summary>
    bool IsValid(TextInput textInput);

    /// <summary>
    /// Validates a TextInput object and returns detailed validation result
    /// </summary>
    ValidationResult Validate(TextInput textInput);
}

/// <summary>
/// Domain service for validating text input
/// </summary>
public class TextValidator : ITextValidator
{
    public bool IsValid(TextInput textInput)
    {
        if (textInput == null) return false;
        if (string.IsNullOrWhiteSpace(textInput.Value)) return false;
        if (textInput.Value.Length > TextValidationConstants.MaxTextLength) return false;
        if (!System.Text.RegularExpressions.Regex.IsMatch(textInput.Value, TextValidationConstants.AlphanumericPattern)) return false;

        return true;
    }

    public ValidationResult Validate(TextInput textInput)
    {
        var errors = new List<string>();

        if (textInput == null || string.IsNullOrWhiteSpace(textInput.Value))
        {
            errors.Add(TextValidationConstants.TextRequiredErrorMessage);
        }
        else
        {
            if (textInput.Value.Length > TextValidationConstants.MaxTextLength)
            {
                errors.Add(TextValidationConstants.TextLengthErrorMessage);
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(textInput.Value, TextValidationConstants.AlphanumericPattern))
            {
                errors.Add(TextValidationConstants.AlphanumericPatternErrorMessage);
            }
        }

        return new ValidationResult(errors.Count == 0, errors);
    }
}
