namespace SilverTongue.Models;

/// <summary>
/// Represents a vocabulary word in the Premortal language curriculum.
/// </summary>
public class VocabularyWord
{
    /// <summary>
    /// Unique identifier for the vocabulary word.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The Premortal term/word.
    /// </summary>
    public string PremortalTerm { get; set; } = string.Empty;

    /// <summary>
    /// The English translation of the term.
    /// </summary>
    public string EnglishTranslation { get; set; } = string.Empty;

    /// <summary>
    /// Pronunciation guide for the Premortal term.
    /// </summary>
    public string Pronunciation { get; set; } = string.Empty;

    /// <summary>
    /// Definition or explanation of the term.
    /// </summary>
    public string Definition { get; set; } = string.Empty;

    /// <summary>
    /// Example sentence demonstrating usage of the term.
    /// </summary>
    public string ExampleSentence { get; set; } = string.Empty;

    /// <summary>
    /// The lesson this vocabulary word belongs to.
    /// </summary>
    public int LessonId { get; set; }
}
