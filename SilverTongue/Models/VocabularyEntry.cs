namespace SilverTongue.Models;

/// <summary>
/// Represents a comprehensive vocabulary entry in the Premortal language.
/// Supports multiple meanings, cultural context, and thematic categorization.
/// This model is designed to capture the full richness of Premortal vocabulary
/// as documented in "Remembering Premortal".
/// </summary>
public class VocabularyEntry
{
    /// <summary>
    /// Unique identifier for the vocabulary entry.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The Premortal word or term.
    /// Uses apostrophe (') to represent glottal stops.
    /// Example: "Le'et" (sun/light), "Maa'ywe" (man).
    /// </summary>
    public string PremortalWord { get; set; } = string.Empty;

    /// <summary>
    /// List of English meanings/translations.
    /// Many Premortal words have multiple meanings depending on context.
    /// Example: "Kesh" can mean "darkness", "shadow", "black", or "dark" (as modifier).
    /// </summary>
    public List<string> Meanings { get; set; } = new();

    /// <summary>
    /// Part of speech classification.
    /// Common values: "Noun", "Verb", "Modifier", "Particle", "Pronoun", "Preposition".
    /// Example: "Los" is a "Noun", "Wok" can be both "Noun" and "Verb".
    /// </summary>
    public string PartOfSpeech { get; set; } = string.Empty;

    /// <summary>
    /// Pronunciation guide following Spanish vowel rules.
    /// Vowels: a=ah, e=eh, i=ee, o=oh, u=oo. Apostrophe (') indicates glottal stop.
    /// Example: "Le'et" pronounced "leh-eht" with brief throat closure.
    /// </summary>
    public string Pronunciation { get; set; } = string.Empty;

    /// <summary>
    /// Optional usage notes explaining context or special considerations.
    /// Provides guidance on when and how to use the word correctly.
    /// Example: "'Maal' can be exclaimed alone as 'Oh no!' to express frustration."
    /// </summary>
    public string? UsageNotes { get; set; }

    /// <summary>
    /// Optional cultural or spiritual significance of the word.
    /// Connects vocabulary to The Vault of Kings mythology and elemental magicks.
    /// Example: "'Kek'ek' can symbolize passion or vitality when used metaphorically."
    /// </summary>
    public string? CulturalNotes { get; set; }

    /// <summary>
    /// Thematic category this word belongs to.
    /// One of seven categories used to organize vocabulary for progressive learning.
    /// </summary>
    public ThematicCategory ThematicCategory { get; set; }

    /// <summary>
    /// List of example sentences in Premortal demonstrating usage.
    /// Shows the word in context with correct grammar and sentence structure.
    /// Example: "Mii e' wok i Los tel Wvae" (I work with you).
    /// </summary>
    public List<string> ExampleSentences { get; set; } = new();

    /// <summary>
    /// English translations of example sentences.
    /// Parallel to ExampleSentences list (same order and count).
    /// Provides meaning context for the Premortal examples.
    /// </summary>
    public List<string> ExampleTranslations { get; set; } = new();

    /// <summary>
    /// Optional lesson number where this word is first introduced in the curriculum.
    /// Supports progressive vocabulary building across 45 lessons.
    /// Null if word hasn't been assigned to a specific lesson yet.
    /// </summary>
    public int? IntroducedInLesson { get; set; }
}
