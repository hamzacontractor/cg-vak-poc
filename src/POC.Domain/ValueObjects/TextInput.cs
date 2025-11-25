using POC.Domain.Constants;

namespace POC.Domain.ValueObjects;

/// <summary>
/// Value object representing validated text input
/// </summary>
public class TextInput : ValueObject
{
    /// <summary>
    /// The validated text value
    /// </summary>
    public string Value { get; private set; }

    private TextInput(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a new TextInput instance with validation
    /// </summary>
    /// <param name="value">The text value to validate</param>
    /// <returns>A validated TextInput instance</returns>
    /// <exception cref="InvalidTextException">Thrown when validation fails</exception>
    public static TextInput Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new Exception(TextValidationConstants.TextRequiredErrorMessage);
        }

        var trimmedValue = value.Trim();

        if (trimmedValue.Length > TextValidationConstants.MaxTextLength)
        {
            throw new Exception(TextValidationConstants.TextLengthErrorMessage);
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(trimmedValue, TextValidationConstants.AlphanumericPattern))
        {
            throw new Exception(TextValidationConstants.AlphanumericPatternErrorMessage);
        }

        return new TextInput(trimmedValue);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
