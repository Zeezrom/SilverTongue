namespace SilverTongue.Models;

/// <summary>
/// Represents an example of sentence construction or compound word formation.
/// Shows how individual components combine to create complex meaning.
/// </summary>
public class SentenceExample
{
    /// <summary>
    /// List of individual word components that combine together.
    /// Example for compound: ["Le'et", "kesh"] combines to mean "eclipse".
    /// Example for sentence: ["Vek", "Tiem'et nii", "Mii e' Ve"] combines to mean "At night, I sleep".
    /// </summary>
    public List<string> Components { get; set; } = new();

    /// <summary>
    /// The resulting combined phrase or sentence in Premortal.
    /// Example for compound: "Le'et kesh" (sun darkness = eclipse).
    /// Example for sentence: "Vek Tiem'et nii, Mii e' Ve" (contextual phrasing).
    /// </summary>
    public string Result { get; set; } = string.Empty;

    /// <summary>
    /// English translation or meaning of the combined result.
    /// Explains what the compound word or sentence means.
    /// Example: "Eclipse" or "At night, I sleep".
    /// </summary>
    public string EnglishMeaning { get; set; } = string.Empty;
}
