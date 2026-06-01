namespace SilverTongue.Models;

/// <summary>
/// Types of exercises available in the application.
/// </summary>
public enum ExerciseType
{
    /// <summary>
    /// Translate text between English and Premortal.
    /// </summary>
    Translation,

    /// <summary>
    /// Write original text in Premortal.
    /// </summary>
    Writing,

    /// <summary>
    /// Construct sentences from provided words.
    /// </summary>
    SentenceConstruction,

    /// <summary>
    /// Apply grammar rules to complete exercises.
    /// </summary>
    Grammar
}

/// <summary>
/// Represents a practice exercise for the user to complete.
/// Contains multiple variations for retry scenarios.
/// </summary>
public class Exercise
{
    /// <summary>
    /// Unique identifier for the exercise.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The lesson this exercise belongs to.
    /// </summary>
    public int LessonId { get; set; }

    /// <summary>
    /// The type of exercise (Translation, Writing, etc.).
    /// </summary>
    public ExerciseType Type { get; set; }

    /// <summary>
    /// The question or prompt for the exercise.
    /// </summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>
    /// The question or prompt for the exercise (legacy property).
    /// </summary>
    [Obsolete("Use Prompt instead")]
    public string Question
    {
        get => Prompt;
        set => Prompt = value;
    }

    /// <summary>
    /// The correct answer for the exercise.
    /// </summary>
    public string CorrectAnswer { get; set; } = string.Empty;

    /// <summary>
    /// List of hints to help the user complete the exercise.
    /// </summary>
    public List<string> Hints { get; set; } = new();

    /// <summary>
    /// List of exercise variations for retry scenarios (3-5 pre-generated).
    /// </summary>
    public List<string> Variations { get; set; } = new();

    /// <summary>
    /// Optional explanation of the correct answer.
    /// </summary>
    public string? Explanation { get; set; }

    /// <summary>
    /// List of grammar options for Grammar exercises (dropdown choices).
    /// Used only for ExerciseType.Grammar exercises.
    /// </summary>
    public List<string>? GrammarOptions { get; set; }
}
