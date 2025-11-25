using FluentValidation;
using POC.Domain.Constants;

namespace POC.Application.Commands.EchoText;

/// <summary>
/// FluentValidation validator for EchoTextCommand
/// </summary>
public class EchoTextValidator : AbstractValidator<EchoTextCommand>
{
    public EchoTextValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty()
            .WithMessage(TextValidationConstants.TextRequiredErrorMessage)
            .Length(1, TextValidationConstants.MaxTextLength)
            .WithMessage(TextValidationConstants.TextLengthErrorMessage)
            .Matches(TextValidationConstants.AlphanumericPattern)
            .WithMessage(TextValidationConstants.AlphanumericPatternErrorMessage);
    }
}
