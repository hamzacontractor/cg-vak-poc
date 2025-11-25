namespace POC.API.Models.Responses;

/// <summary>
/// Response model for echo text endpoint
/// </summary>
public class EchoTextResponse
{
    /// <summary>
    /// The echoed text
    /// </summary>
    public string EchoedText { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the text was echoed
    /// </summary>
    public DateTime Timestamp { get; set; }
}
