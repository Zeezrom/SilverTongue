namespace SilverTongue.Models;

/// <summary>
/// Tracks user progress through lessons, quizzes, and assessments.
/// Serialized to LocalStorage as JSON for persistence.
/// </summary>
public class ProgressData
{
    /// <summary>
    /// Schema version for future migration support.
    /// </summary>
    public int Version { get; set; } = 1;

    /// <summary>
    /// The ID of the current lesson the user is on.
    /// </summary>
    public int CurrentLesson { get; set; }

    /// <summary>
    /// List of lesson IDs that have been completed.
    /// </summary>
    public List<int> CompletedLessons { get; set; } = new();

    /// <summary>
    /// Quiz results keyed by lesson ID.
    /// </summary>
    public Dictionary<int, QuizResult> QuizResults { get; set; } = new();

    /// <summary>
    /// Assessment results keyed by assessment type ("vocabulary", "grammar").
    /// </summary>
    public Dictionary<string, Assessment> Assessments { get; set; } = new();

    /// <summary>
    /// Indicates whether the user has achieved fluency certification.
    /// </summary>
    public bool Fluent { get; set; }

    /// <summary>
    /// Timestamp of the last progress update for debugging and tracking.
    /// </summary>
    public DateTime LastUpdated { get; set; }

    /// <summary>
    /// Total time spent learning in minutes.
    /// Accumulated across all sessions.
    /// </summary>
    public int TotalMinutesSpent { get; set; }

    /// <summary>
    /// Timestamp when the current session started.
    /// Used to calculate session duration.
    /// </summary>
    public DateTime? SessionStartTime { get; set; }

    /// <summary>
    /// Timestamp when the user first started the application.
    /// Used to calculate learning streak and time since start.
    /// </summary>
    public DateTime? FirstAccessDate { get; set; }

    /// <summary>
    /// List of achievement IDs that have been unlocked.
    /// </summary>
    public List<string> UnlockedAchievements { get; set; } = new();

    /// <summary>
    /// Dictionary of passages read, keyed by passage ID.
    /// Value is the timestamp when it was read.
    /// </summary>
    public Dictionary<int, DateTime> PassagesRead { get; set; } = new();
}
