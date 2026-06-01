namespace SilverTongue.Models;

/// <summary>
/// Represents a user's submission for an exercise, including their answer,
/// correctness, attempt number, and hints used.
/// </summary>
public class ExerciseSubmission
{
    public int ExerciseId { get; set; }
    public string UserAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int AttemptNumber { get; set; }
    public DateTime SubmittedAt { get; set; }
    public List<string> HintsUsed { get; set; } = new();

    /// <summary>
    /// Number of times the Retry button was clicked for this exercise.
    /// Used for analytics to track learning patterns.
    /// </summary>
    public int RetryCount { get; set; }
}
