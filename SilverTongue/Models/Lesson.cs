namespace SilverTongue.Models;

/// <summary>
/// Represents a lesson in the Premortal language curriculum.
/// Contains vocabulary, grammar rules, and cultural context.
/// </summary>
public class Lesson
{
    /// <summary>
    /// Unique identifier for the lesson.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The title of the lesson.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The main text content of the lesson.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// List of vocabulary words introduced in this lesson.
    /// </summary>
    public List<string> VocabularyWords { get; set; } = new();

    /// <summary>
    /// List of grammar rules covered in this lesson.
    /// </summary>
    public List<string> GrammarRules { get; set; } = new();

    /// <summary>
    /// Cultural context information for the lesson (optional).
    /// </summary>
    public string? CulturalContext { get; set; }

    /// <summary>
    /// Indicates whether this lesson is locked (sequential unlocking).
    /// </summary>
    public bool IsLocked { get; set; }

    /// <summary>
    /// The order of the lesson in the curriculum sequence.
    /// </summary>
    public int OrderIndex { get; set; }

    /// <summary>
    /// Indicates whether completing this lesson is required for curriculum completion.
    /// </summary>
    public bool RequiredForCompletion { get; set; }
}
