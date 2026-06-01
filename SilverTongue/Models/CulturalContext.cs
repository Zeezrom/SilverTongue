namespace SilverTongue.Models;

/// <summary>
/// Represents cultural and spiritual content from The Vault of Kings mythology.
/// Includes elemental magick concepts, proverbs, blessings, and traditional phrases.
/// Connects language learning to the deeper cultural context of the story world.
/// </summary>
public class CulturalContext
{
    /// <summary>
    /// Unique identifier for the cultural context entry.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Type of cultural content.
    /// Common values: "Elemental Magick", "Proverb", "Blessing", "Battle Cry",
    /// "Traditional Saying", "Farewell", "Greeting".
    /// </summary>
    public string ContextType { get; set; } = string.Empty;

    /// <summary>
    /// Optional association with one of the six (or seven) elemental magicks.
    /// Values: "Light", "Darkness", "Fire", "Water", "Air", "Nature", "Earth".
    /// Example: "Light" for Paladin blessings, "Fire" for passion-related phrases.
    /// Null if not specifically tied to an element.
    /// </summary>
    public string? ElementAssociation { get; set; }

    /// <summary>
    /// The phrase or expression in Premortal.
    /// Example: "Vek Le'et, Mii e' wok i raast!" (For the Light, I work for good!).
    /// </summary>
    public string PremortalPhrase { get; set; } = string.Empty;

    /// <summary>
    /// English translation of the phrase.
    /// Provides literal meaning while preserving cultural nuance when possible.
    /// Example: "For the Light, I work for good!" (Paladin battle cry).
    /// </summary>
    public string EnglishTranslation { get; set; } = string.Empty;

    /// <summary>
    /// Explanation of the cultural and spiritual significance.
    /// Describes the deeper meaning, symbolism, and importance within the world.
    /// Example: "Battle cry of the Paladins who serve the element of Light,
    /// representing their dedication to purity and protection."
    /// </summary>
    public string CulturalSignificance { get; set; } = string.Empty;

    /// <summary>
    /// Context describing when and how this phrase is used.
    /// Provides practical guidance on appropriate situations and speakers.
    /// Examples: "Spoken as a farewell by Paladins", "Traditional blessing before battle",
    /// "Proverb warning about passion without wisdom".
    /// </summary>
    public string UsageContext { get; set; } = string.Empty;

    /// <summary>
    /// Optional reference to specific books, chapters, or scenes in The Vault of Kings series.
    /// Connects language to story events for deeper immersion.
    /// Example: "Sung by Ahri in Chapter 12 when calling the living wood".
    /// </summary>
    public string? SourceReference { get; set; }
}
