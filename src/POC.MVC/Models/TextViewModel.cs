using System.ComponentModel.DataAnnotations;
using POC.Domain.Constants;

namespace POC.MVC.Models;

public class TextViewModel
{
    /// <summary>
    /// The text to be echoed
    /// </summary>
    [Required(ErrorMessage = TextValidationConstants.TextRequiredErrorMessage)]
    [RegularExpression(TextValidationConstants.AlphanumericPattern,
        ErrorMessage = TextValidationConstants.AlphanumericPatternErrorMessage)]
    [StringLength(TextValidationConstants.MaxTextLength, MinimumLength = 1,
        ErrorMessage = TextValidationConstants.TextLengthErrorMessage)]
    public string Text { get; set; } = string.Empty;
}
