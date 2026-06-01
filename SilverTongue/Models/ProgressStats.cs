namespace SilverTongue.Models;

/// <summary>
/// Calculated statistics for the progress dashboard.
/// Computed from ProgressData and LessonData.
/// </summary>
public class ProgressStats
{
    // Overview Statistics
    public int TotalLessons { get; set; }
    public int CompletedLessonsCount { get; set; }
    public int CurrentLessonNumber { get; set; }
    public double CompletionPercentage { get; set; }
    public bool IsFluent { get; set; }

    // Lesson Progress
    public int LessonsInProgress { get; set; }
    public int LessonsLocked { get; set; }
    public int LessonsCompleted { get; set; }

    // Vocabulary Mastery
    public int TotalVocabularyWords { get; set; }
    public Dictionary<ThematicCategory, int> WordsByCategory { get; set; } = new();
    public Dictionary<ThematicCategory, int> MasteredByCategory { get; set; } = new();

    // Assessment History
    public int QuizzesPassed { get; set; }
    public int QuizzesFailed { get; set; }
    public double AverageQuizScore { get; set; }
    public List<QuizAttempt> RecentQuizzes { get; set; } = new();
    public bool VocabularyAssessmentCompleted { get; set; }
    public int? VocabularyAssessmentScore { get; set; }
    public bool GrammarAssessmentCompleted { get; set; }
    public int? GrammarAssessmentScore { get; set; }

    // Learning Stats
    public int TotalMinutesSpent { get; set; }
    public int DaysSinceStart { get; set; }
    public double AverageMinutesPerSession { get; set; }
    public int CurrentSessionMinutes { get; set; }

    // Achievements
    public List<Achievement> UnlockedAchievements { get; set; } = new();
    public List<Achievement> LockedAchievements { get; set; } = new();
    public int TotalAchievements { get; set; }

    // Passages Read
    public int PassagesRead { get; set; }
    public int TotalPassages { get; set; }
}

/// <summary>
/// Represents a quiz attempt for history tracking.
/// </summary>
public class QuizAttempt
{
    public int LessonId { get; set; }
    public string LessonTitle { get; set; } = string.Empty;
    public int Score { get; set; }
    public bool Passed { get; set; }
    public DateTime CompletedDate { get; set; }
}

/// <summary>
/// Represents an achievement/milestone.
/// </summary>
public class Achievement
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public bool IsUnlocked { get; set; }
    public DateTime? UnlockedDate { get; set; }
    public string Category { get; set; } = string.Empty;
}
