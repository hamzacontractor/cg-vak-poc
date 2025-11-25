using System.Text;

namespace POC.Domain.Constants;

/// <summary>
/// Contains validation constants used throughout the domain
/// </summary>
public static class TextValidationConstants
{
    /// <summary>
    /// Maximum length for text input
    /// </summary>
    public const int MaxTextLength = 500;

    /// <summary>
    /// Error message for text length violation
    /// </summary>
    public const string TextLengthErrorMessage = "Text must be between 1 and 500 characters.";

    /// <summary>
    /// Regex pattern for alphanumeric validation (letters, numbers, and spaces only)
    /// </summary>
    public const string AlphanumericPattern = @"^[a-zA-Z0-9\s]+$";

    public const string AlphanumericPatternDescription = "Only letters, numbers, and spaces allowed";

    /// <summary>
    /// Error message for alphanumeric pattern violation
    /// </summary>
    public const string AlphanumericPatternErrorMessage = "Only alphanumeric characters and spaces are allowed.";

    /// <summary>
    /// Error message for required text
    /// </summary>
    public const string TextRequiredErrorMessage = "Text is required.";
}
