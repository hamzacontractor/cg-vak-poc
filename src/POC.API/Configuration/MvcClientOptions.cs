namespace POC.API.Configuration;

/// <summary>
/// Configuration options for MVC client
/// </summary>
public class MvcClientOptions
{
    /// <summary>
    /// Configuration section name
    /// </summary>
    public const string SectionName = "MvcClient";

    /// <summary>
    /// Base URL of the MVC client application
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
}
