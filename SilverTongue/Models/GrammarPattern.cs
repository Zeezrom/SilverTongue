namespace SilverTongue.Models;

/// <summary>
/// Represents a grammar pattern or rule in the Premortal language.
/// Provides structured explanations with categorized examples for teaching grammar concepts.
/// More comprehensive than the basic GrammarRule model.
/// </summary>
public class GrammarPattern
{
    /// <summary>
    /// Unique identifier for the grammar pattern.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the grammar pattern.
    /// Examples: "SVO Structure", "Particle e'", "Modifier Follows Noun", "Questions with key".
    /// </summary>
    public string PatternName { get; set; } = string.Empty;

    /// <summary>
    /// Category of grammar this pattern belongs to.
    /// Common values: "Sentence Structure", "Particles", "Modifiers", "Questions",
    /// "Negation", "Pronouns", "Prepositions", "Compound Formation".
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Detailed explanation of how the grammar pattern works.
    /// Describes the rule, its purpose, and when/how to apply it.
    /// Example: "The particle e' separates the subject from its verb in Premortal sentences."
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// List of example sentences demonstrating this grammar pattern.
    /// Each example includes Premortal sentence, English translation, and optional breakdown.
    /// Multiple examples show the pattern in various contexts.
    /// </summary>
    public List<GrammarExample> Examples { get; set; } = new();

    /// <summary>
    /// Optional lesson number where this pattern is first introduced.
    /// Supports progressive grammar teaching across the curriculum.
    /// Null if pattern hasn't been assigned to a specific lesson yet.
    /// </summary>
    public int? IntroducedInLesson { get; set; }
}
