namespace SilverTongue.Models;

/// <summary>
/// Represents a reading passage in Premortal from The Vault of Kings books.
/// </summary>
public class ReadingPassage
{
    /// <summary>
    /// Unique identifier for the passage.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title or name of the passage (e.g., "Ahri's Song", "Maelos' Invocation").
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The Premortal text of the passage.
    /// Formatted with line breaks preserved for poetry/songs.
    /// </summary>
    public string PremortalText { get; set; } = string.Empty;

    /// <summary>
    /// English translation of the passage.
    /// Formatted with line breaks matching PremortalText structure.
    /// </summary>
    public string EnglishTranslation { get; set; } = string.Empty;

    /// <summary>
    /// Difficulty level for learners.
    /// </summary>
    public PassageDifficulty Difficulty { get; set; }

    /// <summary>
    /// Which book in The Vault of Kings series this passage appears in.
    /// </summary>
    public int BookNumber { get; set; }

    /// <summary>
    /// Optional chapter number where passage appears.
    /// Null if chapter not yet specified.
    /// </summary>
    public int? ChapterNumber { get; set; }

    /// <summary>
    /// Brief description or context about when/where this passage appears in the story.
    /// Example: "Sung by Ahri in the forest", "Maelos' ritual invocation".
    /// </summary>
    public string Context { get; set; } = string.Empty;

    /// <summary>
    /// Type of passage (song, dialogue, incantation, prose, etc.).
    /// </summary>
    public PassageType Type { get; set; }

    /// <summary>
    /// Cultural or linguistic notes about the passage.
    /// Explains grammar patterns, cultural significance, or translation nuances.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// List of key vocabulary words featured in this passage.
    /// Links to vocabulary IDs for reference.
    /// </summary>
    public List<int> KeyVocabularyIds { get; set; } = new();

    /// <summary>
    /// Optional comprehension questions for testing understanding.
    /// </summary>
    public List<ComprehensionQuestion> ComprehensionQuestions { get; set; } = new();
}

/// <summary>
/// Difficulty level for reading passages.
/// </summary>
public enum PassageDifficulty
{
    /// <summary>
    /// Simple phrases and greetings.
    /// Suitable for learners who completed Lessons 1-15.
    /// </summary>
    Beginner = 1,

    /// <summary>
    /// Short narratives and dialogue exchanges.
    /// Suitable for learners who completed Lessons 16-30.
    /// </summary>
    Intermediate = 2,

    /// <summary>
    /// Complex texts, songs, and spiritual language.
    /// Suitable for learners who completed Lessons 31-45.
    /// </summary>
    Advanced = 3
}

/// <summary>
/// Type of reading passage.
/// </summary>
public enum PassageType
{
    /// <summary>
    /// Traditional song with repeated verses.
    /// </summary>
    Song,

    /// <summary>
    /// Spoken dialogue between characters.
    /// </summary>
    Dialogue,

    /// <summary>
    /// Magical or spiritual invocation/ritual.
    /// </summary>
    Incantation,

    /// <summary>
    /// Narrative prose text.
    /// </summary>
    Prose,

    /// <summary>
    /// Short phrase or expression.
    /// </summary>
    Phrase,

    /// <summary>
    /// Proverb or traditional saying.
    /// </summary>
    Proverb
}

/// <summary>
/// Comprehension question for testing passage understanding.
/// </summary>
public class ComprehensionQuestion
{
    /// <summary>
    /// The question text in English.
    /// </summary>
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// Multiple choice answer options.
    /// </summary>
    public List<string> Options { get; set; } = new();

    /// <summary>
    /// Index of the correct answer in the Options list (0-based).
    /// </summary>
    public int CorrectAnswerIndex { get; set; }

    /// <summary>
    /// Explanation of why this answer is correct.
    /// </summary>
    public string Explanation { get; set; } = string.Empty;
}
