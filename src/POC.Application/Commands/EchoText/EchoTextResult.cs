namespace POC.Application.Commands.EchoText;

/// <summary>
/// Result returned from EchoTextCommand
/// </summary>
public class EchoTextResult
{
    /// <summary>
    /// The echoed text
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the echo was processed
    /// </summary>
    public DateTime Timestamp { get; set; }
}
