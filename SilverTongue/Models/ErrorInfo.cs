namespace SilverTongue.Models;

/// <summary>
/// Contains information about an error that occurred in the application.
/// Used with tuple return pattern for explicit error handling.
/// </summary>
public class ErrorInfo
{
    /// <summary>
    /// The error message to display to the user.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The severity level of the error.
    /// </summary>
    public ErrorType Type { get; set; }

    /// <summary>
    /// Optional text for an action button the user can take (e.g., "Retry", "Clear Data").
    /// </summary>
    public string? ActionText { get; set; }

    /// <summary>
    /// Optional hint text to help the user understand what the action will do.
    /// </summary>
    public string? ActionHint { get; set; }
}
