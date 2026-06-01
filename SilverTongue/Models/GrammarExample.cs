namespace SilverTongue.Models;

/// <summary>
/// Represents a grammar example demonstrating a specific pattern or rule in Premortal.
/// Provides the Premortal sentence, English translation, and optional word-by-word breakdown.
/// </summary>
public class GrammarExample
{
    /// <summary>
    /// The Premortal sentence demonstrating the grammar pattern.
    /// Example: "Mii e' wok i yaamo" (demonstrating particle usage).
    /// </summary>
    public string PremortalSentence { get; set; } = string.Empty;

    /// <summary>
    /// English translation of the Premortal sentence.
    /// Example: "I speak a word" or "I am speaking a word".
    /// </summary>
    public string EnglishTranslation { get; set; } = string.Empty;

    /// <summary>
    /// Optional word-by-word breakdown explaining the sentence structure.
    /// Helps learners understand how each component contributes to meaning.
    /// Example: "Mii (I) e' (separator) wok (work/do) i (object marker) yaamo (word)".
    /// </summary>
    public string? Breakdown { get; set; }
}
