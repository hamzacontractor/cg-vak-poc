namespace POC.Domain.Services;

/// <summary>
/// Represents the result of a validation operation
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// Indicates whether validation passed
    /// </summary>
    public bool IsValid { get; }

    /// <summary>
    /// Collection of validation error messages
    /// </summary>
    public List<string> Errors { get; }

    public ValidationResult(bool isValid, List<string> errors)
    {
        IsValid = isValid;
        Errors = errors ?? new List<string>();
    }

    /// <summary>
    /// Creates a successful validation result
    /// </summary>
    public static ValidationResult Success() => new(true, new List<string>());

    /// <summary>
    /// Creates a failed validation result with errors
    /// </summary>
    public static ValidationResult Failure(params string[] errors) 
        => new(false, errors.ToList());
}
