using MediatR;
using Microsoft.Extensions.Logging;
using POC.Domain.Services;
using POC.Domain.ValueObjects;

namespace POC.Application.Commands.EchoText;

/// <summary>
/// Handler for EchoTextCommand - processes text echo requests
/// </summary>
public class EchoTextHandler(ITextValidator validator, ILogger<EchoTextHandler> logger) : IRequestHandler<EchoTextCommand, EchoTextResult>
{
    public async Task<EchoTextResult> Handle(EchoTextCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Processing echo request for text: {Text}", request.Text);

        // Domain validation
        var textInput = TextInput.Create(request.Text);
        if (!validator.IsValid(textInput))
        {
            throw new Exception("Text validation failed.");
        }

        // Echo the text back
        var result = new EchoTextResult
        {
            Text = textInput.Value,
            Timestamp = DateTime.UtcNow
        };

        logger.LogInformation("Echo request processed successfully");

        return await Task.FromResult(result);
    }
}
