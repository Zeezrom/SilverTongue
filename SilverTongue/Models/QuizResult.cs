namespace SilverTongue.Models;

/// <summary>
/// Represents the result of a quiz attempt.
/// Stored in ProgressData keyed by lesson ID.
/// </summary>
public class QuizResult
{
    /// <summary>
    /// The score achieved as a percentage (0-100).
    /// </summary>
    public int Score { get; set; }

    /// <summary>
    /// Indicates whether the quiz was passed (met the passing threshold).
    /// </summary>
    public bool Passed { get; set; }

    /// <summary>
    /// The number of attempts taken to pass the quiz.
    /// </summary>
    public int Attempts { get; set; }

    /// <summary>
    /// The date and time when the quiz was completed (nullable for in-progress).
    /// </summary>
    public DateTime? CompletedDate { get; set; }
}
