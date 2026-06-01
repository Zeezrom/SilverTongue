namespace SilverTongue.Models;

/// <summary>
/// Represents a pattern for constructing complex sentences or compound words in Premortal.
/// Teaches how to combine simple elements to express more sophisticated concepts.
/// </summary>
public class SentencePattern
{
    /// <summary>
    /// Unique identifier for the sentence pattern.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Type of pattern being described.
    /// Common values: "Compound Word", "Prepositional Phrase", "Complex Sentence",
    /// "Contextual Phrasing", "Repeated Emphasis".
    /// </summary>
    public string PatternType { get; set; } = string.Empty;

    /// <summary>
    /// Formula or template showing how components combine.
    /// Provides a generalized structure learners can follow.
    /// Examples:
    /// - "Noun1 + Noun2 = Compound Noun" (Le'et + kesh = eclipse)
    /// - "Vek + Context + Sentence" (contextual phrasing structure)
    /// - "Word + Word + Word + !" (repetition for emphasis: "Mii kiki kiki!")
    /// </summary>
    public string Formula { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the pattern and when to use it.
    /// Explains the purpose, effect, and appropriate contexts for this construction.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// List of concrete examples demonstrating the pattern.
    /// Each example shows components, the result, and English meaning.
    /// Multiple examples illustrate pattern flexibility and various applications.
    /// </summary>
    public List<SentenceExample> Examples { get; set; } = new();
}
