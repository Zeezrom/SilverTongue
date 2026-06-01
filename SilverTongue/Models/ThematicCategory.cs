namespace SilverTongue.Models;

/// <summary>
/// Defines the seven thematic categories for organizing Premortal vocabulary.
/// These categories align with the structure in "Remembering Premortal" and support
/// progressive curriculum design.
/// </summary>
public enum ThematicCategory
{
    /// <summary>
    /// People and living beings category.
    /// Includes: Los (person), Maa'ywe (man), Naa'ywe (woman), Raa'maa (parent),
    /// Maalaam (animal), Bik'bek (bird), Snae (reptile), Sorb'ek (insect).
    /// Approximately 15 words in this category.
    /// </summary>
    PeopleAndBeings = 1,

    /// <summary>
    /// Nature and elemental forces category.
    /// Includes: Le'et (sun/light), Waat'aa (water), Nuu've (plant/nature), Rok (rock/stone),
    /// Strae'aa (moon), Kek'ek (fire), Kesh (darkness), Aar'aa (air).
    /// Approximately 20 words in this category. Core to the six elemental magicks.
    /// </summary>
    NatureAndElements = 2,

    /// <summary>
    /// Emotions and mental concepts category.
    /// Includes: ha'et (feelings/heart), Rue (head/mind), Naa't (knowledge), Wil (desire/will),
    /// Kiki (affection/love), Vaar'aa (deep love), Maal (negativity/bad), Raast (good/positive).
    /// Approximately 15 words in this category.
    /// </summary>
    EmotionsAndMind = 3,

    /// <summary>
    /// Objects and tools category.
    /// Includes: Hu'aak (tool/device), Hu'aam (thing/object), Rob (clothing), Yuvwae (container),
    /// Yaakaa (paper/flat thing), Rosu (stick/branch), Soorii (string/hair), Suishy (paste/powder).
    /// Approximately 15 words in this category.
    /// </summary>
    ObjectsAndTools = 4,

    /// <summary>
    /// Society and cultural concepts category.
    /// Includes: Vor (group/community), Vaa'saa (home/building), Wok (work/creation),
    /// Het (language/speech), Het'kaa (way/path/doctrine), Mun (world), Maa (wealth), Saewy (sexuality).
    /// Approximately 15 words in this category.
    /// </summary>
    SocietyAndCulture = 5,

    /// <summary>
    /// Qualities and descriptive modifiers category.
    /// Includes: Raast (good), Maal (bad), Sil (small), Rey (big), Wite (white), Rev (red),
    /// Vlu (blue), Yel (yellow), Kesh (dark), Nevwae (new), Vwr (different/change).
    /// Approximately 20 words in this category.
    /// </summary>
    QualitiesAndDescriptions = 6,

    /// <summary>
    /// Numbers and quantities category.
    /// Includes: Un (one), Tut (two), Vive (five), Mune (many/much), Rae (number/count).
    /// Approximately 5 words in this category.
    /// </summary>
    NumbersAndQuantities = 7
}
