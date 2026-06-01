namespace SilverTongue.Models;

/// <summary>
/// Defines the severity levels for application errors.
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// Non-blocking warning that allows the user to continue.
    /// </summary>
    Warning,

    /// <summary>
    /// Blocking error that must be resolved before proceeding.
    /// </summary>
    Error,

    /// <summary>
    /// Critical error with risk of data loss (e.g., LocalStorage failure).
    /// </summary>
    Critical
}
