using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static Premortal grammar patterns and rules.
/// Contains all grammar patterns from "Remembering Premortal" (Chapters 2-3).
/// Organized by category for progressive curriculum design.
/// </summary>
public static class GrammarData
{
    private static readonly List<GrammarPattern> _grammarPatterns = new()
    {
        // CATEGORY 1: SENTENCE STRUCTURE

        new GrammarPattern
        {
            Id = 1,
            PatternName = "SVO Word Order",
            Category = "Sentence Structure",
            Description = "Premortal follows a Subject-Verb-Object (SVO) pattern similar to Spanish. The subject (doer) comes first, then the verb (action), then the object (receiver). Modifiers always follow the noun they describe, maintaining a rhythm from general to specific.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii e' wok i yaamo",
                    EnglishTranslation = "I make words (I speak)",
                    Breakdown = "Mii (I) + e' (separator) + wok (make/work) + i (object marker) + yaamo (words)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Los raast",
                    EnglishTranslation = "Good person",
                    Breakdown = "Los (person) + raast (good) - modifier follows noun"
                },
                new GrammarExample
                {
                    PremortalSentence = "Het e' mii",
                    EnglishTranslation = "I speak / I am speaking",
                    Breakdown = "Het (language/speech) + e' (separator) + mii (I)"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 2,
            PatternName = "Context-Derived Tense and Plurality",
            Category = "Sentence Structure",
            Description = "Premortal emphasizes simplicity and meaning through context. Tense and plurality are NOT explicitly marked in the language. Time, number, and nuance are derived from surrounding words or situational understanding. This reflects the language's philosophy of intention over explicit grammatical markers.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii e' wok",
                    EnglishTranslation = "I work / I am working / I worked / I will work",
                    Breakdown = "Context determines tense - no verb conjugation changes"
                },
                new GrammarExample
                {
                    PremortalSentence = "Los",
                    EnglishTranslation = "person / people",
                    Breakdown = "Context determines plurality - no plural markers"
                },
                new GrammarExample
                {
                    PremortalSentence = "Vek Tiem'et bor, Mii e' wok",
                    EnglishTranslation = "In the past, I worked (time derived from context phrase)",
                    Breakdown = "Vek Tiem'et bor (time below/before - past) clarifies past tense"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 2: PARTICLES

        new GrammarPattern
        {
            Id = 3,
            PatternName = "Particle e' (Subject-Verb Separator)",
            Category = "Particles",
            Description = "The particle e' separates the subject from the verb in Premortal sentences. It acts as a grammatical boundary marker that clarifies sentence structure, especially important in a language with flexible word meanings.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii e' wok",
                    EnglishTranslation = "I work",
                    Breakdown = "Mii (subject: I) + e' (separator) + wok (verb: work)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Het e' mii",
                    EnglishTranslation = "I speak",
                    Breakdown = "Het (subject: language/speech) + e' (separator) + mii (I) - unusual structure"
                },
                new GrammarExample
                {
                    PremortalSentence = "Set e' lue Vaa'saa",
                    EnglishTranslation = "He/She is in the house",
                    Breakdown = "Set (subject: he/she) + e' (separator) + lue (verb: to be located) + Vaa'saa (house)"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 4,
            PatternName = "Particle i (Direct Object Marker)",
            Category = "Particles",
            Description = "The particle i introduces the direct object in Premortal sentences. It marks the noun or phrase that receives the action of the verb, providing clarity in sentence structure.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii e' wok i yaamo",
                    EnglishTranslation = "I make words (I speak)",
                    Breakdown = "Mii (I) + e' (separator) + wok (make) + i (object marker) + yaamo (words)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Set e' wok i hu'aak",
                    EnglishTranslation = "He/She works with a tool",
                    Breakdown = "Set (he/she) + e' (separator) + wok (work) + i (object marker) + hu'aak (tool)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Mii e' Lik'ek i berii",
                    EnglishTranslation = "I eat fruit",
                    Breakdown = "Mii (I) + e' (separator) + Lik'ek (eat) + i (object marker) + berii (fruit)"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 5,
            PatternName = "Particle Vek (Contextual Marker)",
            Category = "Particles",
            Description = "The particle Vek introduces contextual or adverbial phrases that provide time, place, or purpose context to the main clause. It allows speakers to connect conditional statements or situational information to actions.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Vek Kesh'tiem, Mii e' Ve",
                    EnglishTranslation = "At night, I sleep",
                    Breakdown = "Vek (context marker) + Kesh'tiem (night) + Mii e' Ve (I sleep)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Vek Los rey, Mii e' wok i Ten",
                    EnglishTranslation = "For the great people, I work to give",
                    Breakdown = "Vek (context marker) + Los rey (great people) + Mii e' wok i Ten (I work to give)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Vek Mun nii, Vor e' wok i raast",
                    EnglishTranslation = "In the world above, society works for good",
                    Breakdown = "Vek (context marker) + Mun nii (world above) + Vor e' wok i raast (society works for good)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 3: PRONOUNS

        new GrammarPattern
        {
            Id = 6,
            PatternName = "Personal Pronouns",
            Category = "Pronouns",
            Description = "Premortal pronouns are fixed and do not inflect based on case or number. There are three primary pronouns that cover all persons and numbers through context. This simplicity reflects the language's emphasis on clarity through situational understanding rather than grammatical complexity.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii",
                    EnglishTranslation = "I, we, my, our",
                    Breakdown = "Single pronoun covers first person singular and plural, subject and possessive"
                },
                new GrammarExample
                {
                    PremortalSentence = "Set",
                    EnglishTranslation = "he, she, it, they, his, her, its, their",
                    Breakdown = "Single pronoun covers third person all genders and numbers, subject and possessive"
                },
                new GrammarExample
                {
                    PremortalSentence = "Wvae",
                    EnglishTranslation = "you, your (singular and plural)",
                    Breakdown = "Single pronoun covers second person singular and plural, subject and possessive"
                },
                new GrammarExample
                {
                    PremortalSentence = "Mii e' kiki i wvae",
                    EnglishTranslation = "I love you",
                    Breakdown = "Mii (I) + e' (separator) + kiki (love) + i (object marker) + wvae (you)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 4: QUESTIONS

        new GrammarPattern
        {
            Id = 7,
            PatternName = "Questions with 'key'",
            Category = "Questions",
            Description = "Premortal uses the word 'key' to form questions, similar to 'what' or 'which' in English. Questions can be created by including 'key' at the start or in the relevant position of a sentence. Tone and context also play important roles in how a question is interpreted.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Key wok e' set?",
                    EnglishTranslation = "What does he/she do?",
                    Breakdown = "Key (what) + wok (work/do) + e' (separator) + set (he/she)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Set e' wok i hu'aak?",
                    EnglishTranslation = "He/She works with a tool? / Is he/she working with a tool?",
                    Breakdown = "Question formed by context and tone, without 'key' marker"
                },
                new GrammarExample
                {
                    PremortalSentence = "Key yaamo e' wvae?",
                    EnglishTranslation = "What is your name?",
                    Breakdown = "Key (what) + yaamo (name/word) + e' (separator) + wvae (your)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 5: NEGATION

        new GrammarPattern
        {
            Id = 8,
            PatternName = "Negation with 'naa'",
            Category = "Negation",
            Description = "The word 'naa' is used to negate sentences in Premortal. It typically appears before the verb or predicate being negated, creating clear negative statements.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii naa wok",
                    EnglishTranslation = "I am not working / I do not work",
                    Breakdown = "Mii (I) + naa (not) + wok (work)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Naa!",
                    EnglishTranslation = "No!",
                    Breakdown = "Standalone negation interjection"
                },
                new GrammarExample
                {
                    PremortalSentence = "Set naa lue Vaa'saa",
                    EnglishTranslation = "He/She is not in the house",
                    Breakdown = "Set (he/she) + naa (not) + lue (located in) + Vaa'saa (house)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 6: MODIFIERS

        new GrammarPattern
        {
            Id = 9,
            PatternName = "Modifiers Follow Noun",
            Category = "Modifiers",
            Description = "Modifiers in Premortal always follow the noun or verb they describe. Multiple modifiers can be chained to refine meaning. This structure emphasizes simplicity and flow from general to specific, creating a natural rhythm of thought.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Los raast sil",
                    EnglishTranslation = "A good small person",
                    Breakdown = "Los (person) + raast (good) + sil (small) - modifiers follow noun"
                },
                new GrammarExample
                {
                    PremortalSentence = "Het raast",
                    EnglishTranslation = "To speak well / kindly",
                    Breakdown = "Het (speak) + raast (good) - modifier follows verb"
                },
                new GrammarExample
                {
                    PremortalSentence = "Hu'aam raast",
                    EnglishTranslation = "A good thing",
                    Breakdown = "Hu'aam (thing) + raast (good)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Vwr raast i maal",
                    EnglishTranslation = "Change good into bad",
                    Breakdown = "Vwr (change) + raast (good) + i (object marker) + maal (bad)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 7: COMPOUND FORMATION

        new GrammarPattern
        {
            Id = 10,
            PatternName = "Compound Word Formation",
            Category = "Compound Formation",
            Description = "Words in Premortal can be combined to form compound meanings, expressing complex ideas with elegance. The order of words determines the relationship, with the first term acting as the main concept and the second refining or modifying it.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Le'et kesh",
                    EnglishTranslation = "Eclipse (Darkness of the sun)",
                    Breakdown = "Le'et (sun/light) + kesh (darkness) = sun darkness (eclipse)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Hu'aak wok",
                    EnglishTranslation = "Machine (Work-tool)",
                    Breakdown = "Hu'aak (tool) + wok (work) = work-tool (machine)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Het los",
                    EnglishTranslation = "Language (Human speech)",
                    Breakdown = "Het (speech/language) + los (person/human) = human speech (language)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 8: PREPOSITIONS

        new GrammarPattern
        {
            Id = 11,
            PatternName = "Preposition 'tel' (with, beside)",
            Category = "Prepositions",
            Description = "The preposition 'tel' expresses relationships of accompaniment and proximity. It means 'with', 'next to', or 'beside'. It is used before the noun it relates to and clarifies spatial or social relationships.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Mii e' wok i Los tel Wvae",
                    EnglishTranslation = "I work with you",
                    Breakdown = "Mii (I) + e' (separator) + wok (work) + i (object marker) + Los (person) + tel (with) + Wvae (you)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Set lue tel mii",
                    EnglishTranslation = "He/She is beside me",
                    Breakdown = "Set (he/she) + lue (located) + tel (beside) + mii (me)"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 12,
            PatternName = "Preposition 'bor' (under, below)",
            Category = "Prepositions",
            Description = "The preposition 'bor' expresses spatial relationships of lower position. It means 'under', 'below', or 'beneath'. Used before the noun to indicate something is positioned lower.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Hu'aam lue bor Suvwey",
                    EnglishTranslation = "The thing is under the table",
                    Breakdown = "Hu'aam (thing) + lue (located) + bor (under) + Suvwey (table/furniture)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Los bor",
                    EnglishTranslation = "Person below / lower person",
                    Breakdown = "Los (person) + bor (below) - can be used as modifier"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 13,
            PatternName = "Preposition 'nii' (above, on)",
            Category = "Prepositions",
            Description = "The preposition 'nii' expresses spatial relationships of higher position. It means 'above', 'on top', or 'on'. Used before the noun to indicate something is positioned higher or on something.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Le'et lue Nii",
                    EnglishTranslation = "The sun is above",
                    Breakdown = "Le'et (sun) + lue (located) + Nii (above)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Hu'aam lue nii Suvwey",
                    EnglishTranslation = "The thing is on the table",
                    Breakdown = "Hu'aam (thing) + lue (located) + nii (on) + Suvwey (table)"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 14,
            PatternName = "Preposition 'aat' (from, by)",
            Category = "Prepositions",
            Description = "The preposition 'aat' expresses relationships of origin, source, or causation. It means 'from', 'by', or 'because of'. Used to indicate where something comes from or what caused it.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Hu'aak aat mii",
                    EnglishTranslation = "A tool from me",
                    Breakdown = "Hu'aak (tool) + aat (from) + mii (me)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Yaakaa aat Wvae",
                    EnglishTranslation = "The paper is from you",
                    Breakdown = "Yaakaa (paper) + aat (from) + Wvae (you)"
                }
            },
            IntroducedInLesson = null
        },

        new GrammarPattern
        {
            Id = 15,
            PatternName = "Preposition 'lue' (in, at, on)",
            Category = "Prepositions",
            Description = "The preposition 'lue' is also used as a verb meaning 'to be located in/at/on'. It expresses spatial relationships of containment or position. It can mean 'in', 'at', or 'on' depending on context.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Set lue Vaa'saa",
                    EnglishTranslation = "He/She is in the house",
                    Breakdown = "Set (he/she) + lue (located in) + Vaa'saa (house)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Mii lue Mun",
                    EnglishTranslation = "I am in the world",
                    Breakdown = "Mii (I) + lue (located in) + Mun (world)"
                }
            },
            IntroducedInLesson = null
        },

        // CATEGORY 9: EMPHASIS

        new GrammarPattern
        {
            Id = 16,
            PatternName = "Emphasis and Emotion",
            Category = "Emphasis",
            Description = "Emotion is an essential part of Premortal's identity. Repetition and interjections are used to add emphasis or express feeling. This mirrors the spiritual and emotional core of the language, reminding speakers of its divine origins.",
            Examples = new List<GrammarExample>
            {
                new GrammarExample
                {
                    PremortalSentence = "Aaw!",
                    EnglishTranslation = "Ah! / Oh! / Wow!",
                    Breakdown = "Interjection expressing emotion or surprise"
                },
                new GrammarExample
                {
                    PremortalSentence = "Mii kiki kiki!",
                    EnglishTranslation = "I really love! / I love so much!",
                    Breakdown = "Mii (I) + kiki kiki (love repeated for emphasis)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Raast tu!",
                    EnglishTranslation = "So good! / Really good!",
                    Breakdown = "Raast (good) + tu (also/too - used for emphasis)"
                },
                new GrammarExample
                {
                    PremortalSentence = "Mune kiki",
                    EnglishTranslation = "Much love / Abundant love",
                    Breakdown = "Mune (many/much) + kiki (love) - quantifier for emotional intensity"
                }
            },
            IntroducedInLesson = null
        }
    };

    /// <summary>
    /// Gets all grammar patterns.
    /// Returns patterns ordered alphabetically by PatternName for easy reference.
    /// </summary>
    public static List<GrammarPattern> GetAllGrammarPatterns()
    {
        return _grammarPatterns.OrderBy(p => p.PatternName).ToList();
    }

    /// <summary>
    /// Gets grammar patterns for a specific lesson.
    /// Filters by IntroducedInLesson field to support progressive grammar teaching.
    /// </summary>
    /// <param name="lessonId">The lesson ID to filter by</param>
    /// <returns>List of grammar patterns introduced in the specified lesson</returns>
    public static List<GrammarPattern> GetGrammarPatternsForLesson(int lessonId)
    {
        return _grammarPatterns
            .Where(p => p.IntroducedInLesson == lessonId)
            .OrderBy(p => p.Id)
            .ToList();
    }

    /// <summary>
    /// Gets grammar patterns by category.
    /// Categories include: Sentence Structure, Particles, Pronouns, Questions, Negation,
    /// Modifiers, Compound Formation, Prepositions, Emphasis.
    /// </summary>
    /// <param name="category">The category name to filter by</param>
    /// <returns>List of grammar patterns in the specified category</returns>
    public static List<GrammarPattern> GetGrammarPatternsByCategory(string category)
    {
        return _grammarPatterns
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.Id)
            .ToList();
    }

    /// <summary>
    /// Gets a specific grammar pattern by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the grammar pattern</param>
    /// <returns>The grammar pattern with the specified ID, or null if not found</returns>
    public static GrammarPattern? GetGrammarPattern(int id)
    {
        return _grammarPatterns.FirstOrDefault(p => p.Id == id);
    }

    /// <summary>
    /// Searches grammar patterns by pattern name or description.
    /// Performs case-insensitive search on both PatternName and Description fields.
    /// </summary>
    /// <param name="searchTerm">The term to search for</param>
    /// <returns>List of grammar patterns matching the search term</returns>
    public static List<GrammarPattern> SearchGrammarPatterns(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return new List<GrammarPattern>();
        }

        var term = searchTerm.ToLowerInvariant();
        return _grammarPatterns
            .Where(p =>
                p.PatternName.ToLowerInvariant().Contains(term) ||
                p.Description.ToLowerInvariant().Contains(term) ||
                p.Category.ToLowerInvariant().Contains(term))
            .OrderBy(p => p.PatternName)
            .ToList();
    }

    /// <summary>
    /// Gets a list of all unique grammar categories.
    /// Useful for building category navigation or filtering interfaces.
    /// </summary>
    /// <returns>List of unique category names</returns>
    public static List<string> GetAllCategories()
    {
        return _grammarPatterns
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
    }
}
