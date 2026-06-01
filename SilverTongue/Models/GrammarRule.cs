namespace SilverTongue.Models;

/// <summary>
/// Represents a grammar rule in the Premortal language curriculum.
/// </summary>
public class GrammarRule
{
    /// <summary>
    /// Unique identifier for the grammar rule.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The title or name of the grammar rule.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed explanation of the grammar rule.
    /// </summary>
    public string Explanation { get; set; } = string.Empty;

    /// <summary>
    /// List of example sentences demonstrating the rule.
    /// </summary>
    public List<string> Examples { get; set; } = new();

    /// <summary>
    /// The lesson this grammar rule belongs to.
    /// </summary>
    public int LessonId { get; set; }
}
