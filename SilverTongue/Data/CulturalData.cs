using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static Premortal cultural context and spiritual content.
/// Contains elemental magick information, proverbs, blessings, battle cries,
/// and traditional sayings from "Remembering Premortal" and The Vault of Kings mythology.
/// Connects language learning to the deeper cultural context of the story world.
/// </summary>
public static class CulturalData
{
    private static readonly List<CulturalContext> _culturalContexts = new()
    {
        // ELEMENTAL MAGICKS - The Six Primary Elements

        new CulturalContext
        {
            Id = 1,
            ContextType = "Elemental Magick",
            ElementAssociation = "Light",
            PremortalPhrase = "Le'et",
            EnglishTranslation = "Light, Sun",
            CulturalSignificance = "One of the six primary elemental magicks. Represents purity, protection, and divine illumination. The element of Paladins who serve as protectors and healers. Symbolizes hope and righteousness. Light is not merely brightness but the manifestation of divine goodness and protection against darkness.",
            UsageContext = "Invoked in blessings, battle cries, and protective rituals by those who serve the Light. Paladins draw upon Light magick for healing and defense."
        },

        new CulturalContext
        {
            Id = 2,
            ContextType = "Elemental Magick",
            ElementAssociation = "Darkness",
            PremortalPhrase = "Kesh",
            EnglishTranslation = "Darkness, Shadow",
            CulturalSignificance = "One of the six primary elemental magicks. Represents mystery, the unknown, and hidden wisdom. Not inherently evil—darkness is balance to light, rest to action. Embraced by those who seek secrets and practice subtle magicks. Darkness is the void from which understanding emerges, the shadow that defines the light.",
            UsageContext = "Used in meditation, introspection, and spells of concealment or revelation. Shadow mages walk between worlds, seeking wisdom in the unknown."
        },

        new CulturalContext
        {
            Id = 3,
            ContextType = "Elemental Magick",
            ElementAssociation = "Nature",
            PremortalPhrase = "Nuu've",
            EnglishTranslation = "Nature, Plant, Tree, Wood",
            CulturalSignificance = "One of the six primary elemental magicks. Represents growth, life, connection to the living world. Commands plants, animals, and the cycles of growth and decay. Nature magick is the breath of the wild, the whisper of leaves, and the strength of ancient forests. Ahri's primary element.",
            UsageContext = "Invoked when calling upon living creatures, encouraging growth, or connecting with natural spirits. Druids and nature mages draw upon this element to heal and to call the wild.",
            SourceReference = "Ahri's Song prominently features Nature magick"
        },

        new CulturalContext
        {
            Id = 4,
            ContextType = "Elemental Magick",
            ElementAssociation = "Air",
            PremortalPhrase = "Aar'aa",
            EnglishTranslation = "Air, Wind, Smell, Soul",
            CulturalSignificance = "One of the six primary elemental magicks. Represents freedom, breath, life force, and the soul's connection to the divine. Air mages command winds, storms, and the very essence of being. Air is the carrier of scent and soul, the invisible force that connects all living things.",
            UsageContext = "Invoked for travel, freedom, spiritual connection, and weather manipulation. Wind walkers use Air magick to soar and to commune with the divine."
        },

        new CulturalContext
        {
            Id = 5,
            ContextType = "Elemental Magick",
            ElementAssociation = "Fire",
            PremortalPhrase = "Kek'ek",
            EnglishTranslation = "Fire, Warmth, Heat",
            CulturalSignificance = "One of the six primary elemental magicks. Represents passion, vitality, transformation, and destruction. Fire symbolizes both the forge of creation and the blaze of war. Can represent emotional intensity and the burning desire to change the world. Fire is both creator and destroyer, the spark of life and the flame of fury.",
            UsageContext = "Invoked in battle, transformation rituals, and expressions of passionate emotion. Used metaphorically for intensity of feeling. Fire mages channel passion into power."
        },

        new CulturalContext
        {
            Id = 6,
            ContextType = "Elemental Magick",
            ElementAssociation = "Water",
            PremortalPhrase = "Waat'aa",
            EnglishTranslation = "Water, Liquid, Juice",
            CulturalSignificance = "One of the six primary elemental magicks. Represents adaptability, emotion, cleansing, and the flow of time. Water mages command rivers, seas, and the emotional currents of the heart. Water flows around obstacles, yet shapes stone with patience. It is both gentle rain and raging storm.",
            UsageContext = "Invoked for healing, cleansing, adaptation, and emotional work. Water mages understand that true strength lies in flexibility and persistence."
        },

        // ELEMENTAL MAGICKS - The Seventh Element

        new CulturalContext
        {
            Id = 7,
            ContextType = "Elemental Magick",
            ElementAssociation = "Earth",
            PremortalPhrase = "Ert",
            EnglishTranslation = "Land, Earth, Country, Outdoor Area",
            CulturalSignificance = "The seventh element, sometimes grouped with the six primary magicks. Represents stability, endurance, foundation, and connection to the physical world. Earth magick is grounding and solid, the bones of the world itself. Where the six elements flow, Earth remains—the unchanging foundation upon which all else is built.",
            UsageContext = "Invoked for strength, endurance, building, and connection to the physical realm. Stone shapers and earth mages draw power from the land itself."
        },

        // BATTLE CRIES

        new CulturalContext
        {
            Id = 8,
            ContextType = "Battle Cry",
            ElementAssociation = "Light",
            PremortalPhrase = "Vek Le'et, Mii e' wok i raast!",
            EnglishTranslation = "For the Light, I work for good!",
            CulturalSignificance = "Battle cry of the Paladins who serve the element of Light. Declares their dedication to purity, protection, and righteous action. Spoken before combat or when facing great evil, this cry serves as both declaration and invocation—calling upon the Light to empower their righteous cause.",
            UsageContext = "Shouted by Paladins before battle, when invoking Light magick, or as a declaration of purpose. Often accompanied by a raised weapon or holy symbol."
        },

        // BLESSINGS

        new CulturalContext
        {
            Id = 9,
            ContextType = "Blessing",
            ElementAssociation = "Light",
            PremortalPhrase = "Le'et lue set",
            EnglishTranslation = "May the Light be with you",
            CulturalSignificance = "Common farewell or blessing among Paladins, invoking protection and purity. Expresses hope that the Light will guide and protect the recipient on their journey. This blessing is both a wish and a prayer, calling upon divine protection for those who venture into danger or darkness.",
            UsageContext = "Spoken as a farewell, blessing before travel, or protective blessing. Common among Paladins and those who venerate the Light. Often spoken with a hand over the heart."
        },

        // TRADITIONAL SAYINGS

        new CulturalContext
        {
            Id = 10,
            ContextType = "Traditional Saying",
            ElementAssociation = null,
            PremortalPhrase = "Het'kaa raast, lue Rue",
            EnglishTranslation = "Walk the good path, and lead with mind",
            CulturalSignificance = "Traditional saying reminding one to act with both kindness and wisdom. Emphasizes that moral action (the good path) must be guided by thoughtful leadership (leading with mind). Balance between heart and head. This saying teaches that goodness without wisdom is naivety, while wisdom without goodness is mere cleverness.",
            UsageContext = "Spoken as advice to leaders, young people learning responsibility, or anyone facing difficult moral choices. Often quoted by mentors and elders."
        },

        // PROVERBS

        new CulturalContext
        {
            Id = 11,
            ContextType = "Proverb",
            ElementAssociation = "Fire",
            PremortalPhrase = "Kek'ek lue ha'et, Kesh lue Rue",
            EnglishTranslation = "Fire in the heart, shadow in the mind",
            CulturalSignificance = "Proverb about passion and balance. Warns that wisdom (shadow/darkness in the mind) must temper emotion (fire in the heart). Passion without thought is dangerous; thought without passion is empty. A call for balanced living. This proverb teaches that the greatest warriors and mages are those who balance fierce passion with cool wisdom.",
            UsageContext = "Spoken as a cautionary reminder when someone acts on pure emotion, or when someone overthinks without feeling. Teaching about balance between passion and wisdom."
        }
    };

    /// <summary>
    /// Gets all cultural contexts.
    /// Returns contexts ordered alphabetically by PremortalPhrase for easy reference.
    /// </summary>
    /// <returns>List of all cultural context entries</returns>
    public static List<CulturalContext> GetAllCulturalContexts()
    {
        return _culturalContexts.OrderBy(c => c.PremortalPhrase).ToList();
    }

    /// <summary>
    /// Gets cultural contexts filtered by context type.
    /// Common types: "Elemental Magick", "Battle Cry", "Blessing", "Proverb", "Traditional Saying".
    /// </summary>
    /// <param name="contextType">The context type to filter by</param>
    /// <returns>List of cultural contexts matching the specified type</returns>
    public static List<CulturalContext> GetCulturalContextsByType(string contextType)
    {
        return _culturalContexts
            .Where(c => c.ContextType.Equals(contextType, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Id)
            .ToList();
    }

    /// <summary>
    /// Gets cultural contexts filtered by element association.
    /// Valid elements: "Light", "Darkness", "Nature", "Air", "Fire", "Water", "Earth".
    /// Returns contexts where ElementAssociation matches the specified element.
    /// </summary>
    /// <param name="element">The element to filter by</param>
    /// <returns>List of cultural contexts associated with the specified element</returns>
    public static List<CulturalContext> GetCulturalContextsByElement(string element)
    {
        return _culturalContexts
            .Where(c => c.ElementAssociation != null &&
                       c.ElementAssociation.Equals(element, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Id)
            .ToList();
    }

    /// <summary>
    /// Gets only the elemental magick entries (the 6-7 primary elements).
    /// Returns Light, Darkness, Nature, Air, Fire, Water, and Earth elemental magicks.
    /// </summary>
    /// <returns>List of elemental magick cultural contexts</returns>
    public static List<CulturalContext> GetElementalMagicks()
    {
        return _culturalContexts
            .Where(c => c.ContextType.Equals("Elemental Magick", StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Id)
            .ToList();
    }

    /// <summary>
    /// Searches cultural contexts by term appearing in PremortalPhrase, EnglishTranslation,
    /// or CulturalSignificance.
    /// Performs case-insensitive search across all text fields.
    /// </summary>
    /// <param name="searchTerm">The term to search for</param>
    /// <returns>List of cultural contexts matching the search term</returns>
    public static List<CulturalContext> SearchCulturalContexts(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return new List<CulturalContext>();
        }

        var term = searchTerm.ToLowerInvariant();
        return _culturalContexts
            .Where(c =>
                c.PremortalPhrase.ToLowerInvariant().Contains(term) ||
                c.EnglishTranslation.ToLowerInvariant().Contains(term) ||
                c.CulturalSignificance.ToLowerInvariant().Contains(term))
            .OrderBy(c => c.PremortalPhrase)
            .ToList();
    }

    /// <summary>
    /// Gets a specific cultural context by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the cultural context</param>
    /// <returns>The cultural context with the specified ID, or null if not found</returns>
    public static CulturalContext? GetCulturalContext(int id)
    {
        return _culturalContexts.FirstOrDefault(c => c.Id == id);
    }

    /// <summary>
    /// Gets a list of all unique element associations.
    /// Useful for building element navigation or filtering interfaces.
    /// Returns only non-null element associations.
    /// </summary>
    /// <returns>List of unique element names</returns>
    public static List<string> GetAllElements()
    {
        return _culturalContexts
            .Where(c => c.ElementAssociation != null)
            .Select(c => c.ElementAssociation!)
            .Distinct()
            .OrderBy(e => e)
            .ToList();
    }
}
