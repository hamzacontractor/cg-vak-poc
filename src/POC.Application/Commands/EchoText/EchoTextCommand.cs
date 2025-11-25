using MediatR;

namespace POC.Application.Commands.EchoText;

/// <summary>
/// Command to echo text back to the caller
/// </summary>
public class EchoTextCommand : IRequest<EchoTextResult>
{
    /// <summary>
    /// The text to echo
    /// </summary>
    public string Text { get; set; } = string.Empty;
}
