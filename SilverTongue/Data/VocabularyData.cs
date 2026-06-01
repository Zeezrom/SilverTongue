using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static Premortal vocabulary content.
/// Contains 300 Premortal words - minimalist vocabulary designed for compositional expression.
/// Original 125 words from "Remembering Premortal" dictionary (Appendix II).
/// Expanded systematically with high-frequency practical vocabulary while maintaining compositional philosophy.
/// Organized by seven thematic categories for progressive curriculum design.
/// </summary>
public static class VocabularyData
{
    private static readonly List<VocabularyEntry> _vocabulary = new()
    {
        // CATEGORY 1: PEOPLE & BEINGS (Pronouns, People, Animals)

        new VocabularyEntry
        {
            Id = 1,
            PremortalWord = "Mii",
            Meanings = new List<string> { "I", "we", "my", "our" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "mee",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "First person pronoun, covers singular and plural, subject and possessive.",
            ExampleSentences = new List<string>
            {
                "Mii e' wok i yaamo",
                "Mii e' het i yaamo mii Matthew",
                "Mii e' ha'et i kiki"
            },
            ExampleTranslations = new List<string>
            {
                "I make words (I speak)",
                "I speak my name: Matthew",
                "I feel love"
            }
        },
        new VocabularyEntry
        {
            Id = 2,
            PremortalWord = "Set",
            Meanings = new List<string> { "she", "he", "it", "they", "her", "his", "its", "their" },
            PartOfSpeech = "Pronoun, Modifier",
            Pronunciation = "seht",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Third person pronoun, covers all genders, singular and plural.",
            ExampleSentences = new List<string>
            {
                "Set e' ha'et i raast?",
                "Set e' lik'ek i berii",
                "Set e' wil i ve"
            },
            ExampleTranslations = new List<string>
            {
                "Are you feeling good? / How are you?",
                "He eats fruit",
                "They want to rest"
            }
        },
        new VocabularyEntry
        {
            Id = 3,
            PremortalWord = "Wvae",
            Meanings = new List<string> { "you", "your" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "wvah-eh",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Second person pronoun, covers singular and plural.",
            ExampleSentences = new List<string>
            {
                "Wvae e' Los raast",
                "Mii e' wok i Los tel Wvae"
            },
            ExampleTranslations = new List<string>
            {
                "You are a good person",
                "I work with you"
            }
        },
        new VocabularyEntry
        {
            Id = 4,
            PremortalWord = "Los",
            Meanings = new List<string> { "person", "people", "human", "being", "somebody", "anybody" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "lohs",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "As verb: to personify, humanize, personalize. As modifier: human, somebody's, personal, of people.",
            ExampleSentences = new List<string>
            {
                "Wvae e' Los raast",
                "Mii e' wok i Los tel Wvae"
            },
            ExampleTranslations = new List<string>
            {
                "You are a good person",
                "I work with you (person)"
            }
        },
        new VocabularyEntry
        {
            Id = 5,
            PremortalWord = "Maa'ywe",
            Meanings = new List<string> { "man", "male", "husband", "boyfriend" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "mah-ee-weh",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Respectful way to call someone who is male. As modifier: male, masculine, manly."
        },
        new VocabularyEntry
        {
            Id = 6,
            PremortalWord = "Naa'ywe",
            Meanings = new List<string> { "woman", "female", "girl", "wife", "girlfriend" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "nah-ee-weh",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Respectful way to call someone who is female. As modifier: female, feminine, womanly."
        },
        new VocabularyEntry
        {
            Id = 7,
            PremortalWord = "Raa'maa",
            Meanings = new List<string> { "parent", "mother", "father" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "rah-mah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "As modifier: of the parent, parental, maternal, fatherly."
        },
        new VocabularyEntry
        {
            Id = 8,
            PremortalWord = "Maalaam",
            Meanings = new List<string> { "animal", "land mammal" },
            PartOfSpeech = "Noun",
            Pronunciation = "mah-lahm",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 9,
            PremortalWord = "Bik'bek",
            Meanings = new List<string> { "bird", "winged animal" },
            PartOfSpeech = "Noun",
            Pronunciation = "beek-behk",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 10,
            PremortalWord = "Tss",
            Meanings = new List<string> { "fish", "sea creature" },
            PartOfSpeech = "Noun",
            Pronunciation = "tss",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 11,
            PremortalWord = "Snae",
            Meanings = new List<string> { "non-cute animal", "reptile", "amphibian" },
            PartOfSpeech = "Noun",
            Pronunciation = "snah-eh",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 12,
            PremortalWord = "Sorb'ek",
            Meanings = new List<string> { "bug", "insect", "spider" },
            PartOfSpeech = "Noun",
            Pronunciation = "sohrb-ehk",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 13,
            PremortalWord = "Baam",
            Meanings = new List<string> { "hand", "arm" },
            PartOfSpeech = "Noun",
            Pronunciation = "bahm",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 14,
            PremortalWord = "Raam",
            Meanings = new List<string> { "leg", "foot" },
            PartOfSpeech = "Noun",
            Pronunciation = "rahm",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 15,
            PremortalWord = "Mot",
            Meanings = new List<string> { "mouth", "oral" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "moht",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 16,
            PremortalWord = "Vet",
            Meanings = new List<string> { "body", "physical state" },
            PartOfSpeech = "Noun",
            Pronunciation = "veht",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 17,
            PremortalWord = "Lirmaa",
            Meanings = new List<string> { "front", "chest", "torso", "face", "wall" },
            PartOfSpeech = "Noun",
            Pronunciation = "leer-mah",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 18,
            PremortalWord = "Simaa",
            Meanings = new List<string> { "back", "rear end", "butt", "behind" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "see-mah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "As modifier: back, rear."
        },

        // CATEGORY 2: NATURE & ELEMENTS

        new VocabularyEntry
        {
            Id = 19,
            PremortalWord = "Le'et",
            Meanings = new List<string> { "sun", "light" },
            PartOfSpeech = "Noun",
            Pronunciation = "leh-eht",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "One of the six elemental magicks. Represents purity and protection. Primary element of Paladins.",
            ExampleSentences = new List<string>
            {
                "Le'et e' rey",
                "Vek Le'et, Mii e' wok i raast!",
                "Le'et lue set"
            },
            ExampleTranslations = new List<string>
            {
                "The sun is big",
                "For the Light, I work for good!",
                "May the Light be with you"
            }
        },
        new VocabularyEntry
        {
            Id = 20,
            PremortalWord = "Kesh",
            Meanings = new List<string> { "darkness", "shadows", "black", "dark" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "kesh",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "One of the six elemental magicks. Represents shadows and mystery.",
            UsageNotes = "As verb: to darken. As modifier: black, dark.",
            ExampleSentences = new List<string>
            {
                "Kek'ek lue ha'et, Kesh lue Rue"
            },
            ExampleTranslations = new List<string>
            {
                "Fire in the heart, shadow in the mind"
            }
        },
        new VocabularyEntry
        {
            Id = 21,
            PremortalWord = "Nuu've",
            Meanings = new List<string> { "plant", "leaf", "herb", "tree", "wood", "nature" },
            PartOfSpeech = "Noun",
            Pronunciation = "noo-veh",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "One of the six elemental magicks. Represents living things and growth.",
            ExampleSentences = new List<string>
            {
                "Nuu've raast"
            },
            ExampleTranslations = new List<string>
            {
                "The tree is good / healthy"
            }
        },
        new VocabularyEntry
        {
            Id = 22,
            PremortalWord = "Aar'aa",
            Meanings = new List<string> { "air", "wind", "smell", "soul" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "ahr-ah",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "One of the six elemental magicks. Represents wind, soul, and the ethereal.",
            UsageNotes = "As modifier: air-like, ethereal, gaseous.",
            ExampleSentences = new List<string>
            {
                "Aar'aa e' krii en rey"
            },
            ExampleTranslations = new List<string>
            {
                "The air is cold and big (strong)"
            }
        },
        new VocabularyEntry
        {
            Id = 23,
            PremortalWord = "Kek'ek",
            Meanings = new List<string> { "fire", "warmth", "heat" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "kehk-ehk",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "One of the six elemental magicks. Represents passion, warmth, and vitality.",
            UsageNotes = "As verb: to heat, to warm up, to cook. As modifier: hot, warm, cooked.",
            ExampleSentences = new List<string>
            {
                "Kek'ek krii",
                "Kek'ek lue ha'et, Kesh lue Rue"
            },
            ExampleTranslations = new List<string>
            {
                "The fire is cold (passion has faded)",
                "Fire in the heart, shadow in the mind"
            }
        },
        new VocabularyEntry
        {
            Id = 24,
            PremortalWord = "Waat'aa",
            Meanings = new List<string> { "water", "liquid", "juice", "sauce" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "waht-ah",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "One of the six elemental magicks. Represents liquids and cleansing.",
            UsageNotes = "As verb: to water, to wash with water.",
            ExampleSentences = new List<string>
            {
                "Mii e' ten i Waat'aa"
            },
            ExampleTranslations = new List<string>
            {
                "I have water"
            }
        },
        new VocabularyEntry
        {
            Id = 25,
            PremortalWord = "Ert",
            Meanings = new List<string> { "land", "earth", "country", "outdoor area" },
            PartOfSpeech = "Noun",
            Pronunciation = "ehrt",
            ThematicCategory = ThematicCategory.NatureAndElements,
            CulturalNotes = "While earth/land appears in nature vocabulary, it is not one of the Six Elements. The six sacred elements are: Light, Darkness, Fire, Water, Nature, and Air.",
            ExampleSentences = new List<string>
            {
                "Ert e' raast"
            },
            ExampleTranslations = new List<string>
            {
                "The land is good"
            }
        },
        new VocabularyEntry
        {
            Id = 26,
            PremortalWord = "Strae'aa",
            Meanings = new List<string> { "moon" },
            PartOfSpeech = "Noun",
            Pronunciation = "strah-eh-ah",
            ThematicCategory = ThematicCategory.NatureAndElements
        },
        new VocabularyEntry
        {
            Id = 27,
            PremortalWord = "Selest",
            Meanings = new List<string> { "celestial", "heavenly", "godly", "stars", "planets", "heavenly bodies" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "seh-lehst",
            ThematicCategory = ThematicCategory.NatureAndElements
        },
        new VocabularyEntry
        {
            Id = 28,
            PremortalWord = "Rok",
            Meanings = new List<string> { "hard thing", "rock", "stone", "metal", "mineral", "clay" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "rohk",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "As modifier: hard, solid, stone-like, made of stone or metal."
        },
        new VocabularyEntry
        {
            Id = 29,
            PremortalWord = "Titaa",
            Meanings = new List<string> { "bump", "nose", "hill", "mountain", "button" },
            PartOfSpeech = "Noun",
            Pronunciation = "tee-tah",
            ThematicCategory = ThematicCategory.NatureAndElements
        },
        new VocabularyEntry
        {
            Id = 30,
            PremortalWord = "Tiem'et",
            Meanings = new List<string> { "time", "period of time", "moment", "duration", "situation" },
            PartOfSpeech = "Noun",
            Pronunciation = "tee-ehm-eht",
            ThematicCategory = ThematicCategory.NatureAndElements
        },
        new VocabularyEntry
        {
            Id = 31,
            PremortalWord = "Berrii",
            Meanings = new List<string> { "fruit", "pulpy vegetable", "mushroom" },
            PartOfSpeech = "Noun",
            Pronunciation = "beh-ree",
            ThematicCategory = ThematicCategory.NatureAndElements,
            ExampleSentences = new List<string>
            {
                "Set e' lik'ek i berii"
            },
            ExampleTranslations = new List<string>
            {
                "He eats fruit"
            }
        },
        new VocabularyEntry
        {
            Id = 32,
            PremortalWord = "Taa'aal",
            Meanings = new List<string> { "dirt", "pollution", "garbage", "filth" },
            PartOfSpeech = "Noun, Verb, Modifier, Interjection",
            Pronunciation = "tah-ahl",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "As verb: to pollute, to dirty. As modifier: dirty, gross, filthy. Interjection: Ew! Yuck!"
        },
        new VocabularyEntry
        {
            Id = 33,
            PremortalWord = "Krii",
            Meanings = new List<string> { "cold" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "kree",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "As verb: to cool down, to chill. As modifier: cold, uncooked.",
            ExampleSentences = new List<string>
            {
                "Kek'ek krii"
            },
            ExampleTranslations = new List<string>
            {
                "The fire is cold (passion has faded)"
            }
        },
        new VocabularyEntry
        {
            Id = 34,
            PremortalWord = "Elem",
            Meanings = new List<string> { "magic", "mystic", "mystical", "mysterious" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "eh-lehm",
            ThematicCategory = ThematicCategory.NatureAndElements
        },

        // CATEGORY 3: EMOTIONS & MIND

        new VocabularyEntry
        {
            Id = 35,
            PremortalWord = "ha'et",
            Meanings = new List<string> { "feelings", "emotions", "heart" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "hah-eht",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to feel.",
            ExampleSentences = new List<string>
            {
                "Set e' ha'et i raast?",
                "Mii e' ha'et i kiki",
                "Kek'ek lue ha'et, Kesh lue Rue"
            },
            ExampleTranslations = new List<string>
            {
                "Are you feeling good? / How are you?",
                "I feel love",
                "Fire in the heart, shadow in the mind"
            }
        },
        new VocabularyEntry
        {
            Id = 36,
            PremortalWord = "Rue",
            Meanings = new List<string> { "head", "mind" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "roo-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to lead, to control, to rule, to steer. As modifier: main, leading, in charge.",
            ExampleSentences = new List<string>
            {
                "Het'kaa raast, lue Rue",
                "Kek'ek lue ha'et, Kesh lue Rue"
            },
            ExampleTranslations = new List<string>
            {
                "Walk the good path, and lead with mind",
                "Fire in the heart, shadow in the mind"
            }
        },
        new VocabularyEntry
        {
            Id = 37,
            PremortalWord = "Naa't",
            Meanings = new List<string> { "knowledge", "wisdom", "intelligence", "understanding" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "naht",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to know, to understand, to know how to, learn, study."
        },
        new VocabularyEntry
        {
            Id = 38,
            PremortalWord = "Wil",
            Meanings = new List<string> { "desire", "need", "will" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "weel",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to want, need, to wish, to have to, must, will, should. As modifier: necessary.",
            ExampleSentences = new List<string>
            {
                "Set e' wil i ve"
            },
            ExampleTranslations = new List<string>
            {
                "They want to rest"
            }
        },
        new VocabularyEntry
        {
            Id = 39,
            PremortalWord = "Kiki",
            Meanings = new List<string> { "affection", "love", "kis" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "kee-kee",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to show affection towards, to kiss.",
            ExampleSentences = new List<string>
            {
                "Mii e' ha'et i kiki",
                "Mii kiki kiki!"
            },
            ExampleTranslations = new List<string>
            {
                "I feel love",
                "I really love!"
            }
        },
        new VocabularyEntry
        {
            Id = 40,
            PremortalWord = "Vaar'aa",
            Meanings = new List<string> { "love" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "vahr-ah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Deeper, more profound love than 'kiki'. As verb: to love."
        },
        new VocabularyEntry
        {
            Id = 41,
            PremortalWord = "Raast",
            Meanings = new List<string> { "good", "simplicity", "positivity" },
            PartOfSpeech = "Noun, Verb, Modifier, Interjection",
            Pronunciation = "rahst",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As modifier: good, simple, positive, nice, correct, right. Interjection: great! Good! Nice! Okay!",
            ExampleSentences = new List<string>
            {
                "Set e' ha'et i raast?",
                "Wvae e' Los raast",
                "Vek Le'et, Mii e' wok i raast!"
            },
            ExampleTranslations = new List<string>
            {
                "Are you feeling good? / How are you?",
                "You are a good person",
                "For the Light, I work for good!"
            }
        },
        new VocabularyEntry
        {
            Id = 42,
            PremortalWord = "Maal",
            Meanings = new List<string> { "negativity", "bad", "evil" },
            PartOfSpeech = "Noun, Verb, Modifier, Interjection",
            Pronunciation = "mahl",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to make bad, to worsen, to have a negative effect upon, to be bad, to suck. As modifier: bad, negative, wrong, evil, overly complex, unhealthy. Interjection: oh no!",
            ExampleSentences = new List<string>
            {
                "Aaw, set e' maal"
            },
            ExampleTranslations = new List<string>
            {
                "Oh, they are sad"
            }
        },
        new VocabularyEntry
        {
            Id = 43,
            PremortalWord = "Innaar",
            Meanings = new List<string> { "energy", "strength", "power" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "een-ahr",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to strengthen, to energize, to empower. As modifier: energetic, strong, fierce, intense, sure, confident."
        },
        new VocabularyEntry
        {
            Id = 44,
            PremortalWord = "Maa'taa",
            Meanings = new List<string> { "death" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "mah-tah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to kill, to die, to be dead. As modifier: dead, deadly, fatal."
        },
        new VocabularyEntry
        {
            Id = 45,
            PremortalWord = "Kill'en",
            Meanings = new List<string> { "conflict", "disharmony", "competition", "fight", "war", "battle", "attack", "blow", "argument", "physical or verbal violence" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "keel-ehn",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to hit, to strike, to attack, to compete against."
        },
        new VocabularyEntry
        {
            Id = 46,
            PremortalWord = "Monor'aast",
            Meanings = new List<string> { "fun", "playing", "game", "recreation", "art", "entertainment" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "moh-nohr-ahst",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to play, to have fun, to amuse, to entertain. As modifier: artful, fun, recreational."
        },
        new VocabularyEntry
        {
            Id = 47,
            PremortalWord = "Waa'saa",
            Meanings = new List<string> { "silly", "crazy", "foolish", "drunk", "strange", "stupid", "weird" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "wah-sah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to drive crazy, to make weird."
        },
        new VocabularyEntry
        {
            Id = 48,
            PremortalWord = "Mae",
            Meanings = new List<string> { "chosen", "called", "exclusive", "selected", "elect" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "mah-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to choose, to select, to pick."
        },

        // CATEGORY 4: OBJECTS & TOOLS

        new VocabularyEntry
        {
            Id = 49,
            PremortalWord = "Hu'aak",
            Meanings = new List<string> { "tool", "device", "machine", "thing used for a specific purpose" },
            PartOfSpeech = "Noun",
            Pronunciation = "hoo-ahk",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 50,
            PremortalWord = "Hu'aam",
            Meanings = new List<string> { "thing", "something", "stuff", "anything", "object" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "hoo-ahm",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "As verb: to objectify. As modifier: of something."
        },
        new VocabularyEntry
        {
            Id = 51,
            PremortalWord = "Rob",
            Meanings = new List<string> { "clothing", "cloth", "fabric" },
            PartOfSpeech = "Noun",
            Pronunciation = "rohb",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 52,
            PremortalWord = "Yuvwae",
            Meanings = new List<string> { "container", "box", "bowl", "cup", "glass" },
            PartOfSpeech = "Noun",
            Pronunciation = "yoov-wah-eh",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 53,
            PremortalWord = "Yaakaa",
            Meanings = new List<string> { "flat and bendable thing", "paper", "card", "ticket" },
            PartOfSpeech = "Noun",
            Pronunciation = "yah-kah",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 54,
            PremortalWord = "Rosu",
            Meanings = new List<string> { "long, mostly hard object", "rod", "stick", "branch" },
            PartOfSpeech = "Noun",
            Pronunciation = "roh-soo",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 55,
            PremortalWord = "Soorii",
            Meanings = new List<string> { "long, very thin, floppy thing", "string", "rope", "hair", "thread", "cord", "chain" },
            PartOfSpeech = "Noun",
            Pronunciation = "soh-ree",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 56,
            PremortalWord = "Suishy",
            Meanings = new List<string> { "semi-solid or squishy substance", "paste", "powder", "gum" },
            PartOfSpeech = "Noun",
            Pronunciation = "swee-shee",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 57,
            PremortalWord = "Mir'aat",
            Meanings = new List<string> { "mirror", "reflection" },
            PartOfSpeech = "Noun",
            Pronunciation = "meer-aht",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 58,
            PremortalWord = "Im'tae",
            Meanings = new List<string> { "picture", "image" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "eem-tah-eh",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "As verb: to draw, to write."
        },
        new VocabularyEntry
        {
            Id = 59,
            PremortalWord = "Lik'ek",
            Meanings = new List<string> { "food", "meal" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "leek-ehk",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "As verb: to eat, to drink, to swallow, to ingest, to consume.",
            ExampleSentences = new List<string>
            {
                "Set e' lik'ek i berii"
            },
            ExampleTranslations = new List<string>
            {
                "He eats fruit"
            }
        },
        new VocabularyEntry
        {
            Id = 60,
            PremortalWord = "Swi'ii",
            Meanings = new List<string> { "candy", "sweet food" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "swee-ee",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "As verb: to sweeten. As modifier: sweet, cute."
        },
        new VocabularyEntry
        {
            Id = 61,
            PremortalWord = "Suvwey",
            Meanings = new List<string> { "horizontal surface", "furniture", "table", "chair", "pillow", "floor" },
            PartOfSpeech = "Noun",
            Pronunciation = "soov-way",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },
        new VocabularyEntry
        {
            Id = 62,
            PremortalWord = "Silae",
            Meanings = new List<string> { "circle", "wheel", "sphere", "ball", "cycle" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "see-lah-eh",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "As modifier: round, cylindrical."
        },
        new VocabularyEntry
        {
            Id = 63,
            PremortalWord = "Kol",
            Meanings = new List<string> { "color", "paint" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "kohl",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "As verb: to color, to paint. As modifier: colorful."
        },
        new VocabularyEntry
        {
            Id = 64,
            PremortalWord = "oorolo",
            Meanings = new List<string> { "hole", "window", "door" },
            PartOfSpeech = "Noun",
            Pronunciation = "oh-roh-loh",
            ThematicCategory = ThematicCategory.ObjectsAndTools
        },

        // CATEGORY 5: SOCIETY & CULTURE

        new VocabularyEntry
        {
            Id = 65,
            PremortalWord = "Vor",
            Meanings = new List<string> { "group", "community", "society", "company", "people" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "vohr",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As modifier: communal, shared, public, of the society."
        },
        new VocabularyEntry
        {
            Id = 66,
            PremortalWord = "Vaa'saa",
            Meanings = new List<string> { "indoor", "constructed space", "house", "home", "room", "building" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "vah-sah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As modifier: urban, domestic, household.",
            ExampleSentences = new List<string>
            {
                "Mii e' ve lue Vaa'saa"
            },
            ExampleTranslations = new List<string>
            {
                "I sleep in the house"
            }
        },
        new VocabularyEntry
        {
            Id = 67,
            PremortalWord = "Wok",
            Meanings = new List<string> { "activity", "work", "deed", "project" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "wohk",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As verb: to do, to make, to build, to create, to act, to work, to function. As modifier: active, work-related, operating, working.",
            ExampleSentences = new List<string>
            {
                "Mii e' wok i yaamo",
                "Mii e' wok i Los tel Wvae",
                "Vek Le'et, Mii e' wok i raast!"
            },
            ExampleTranslations = new List<string>
            {
                "I make words (I speak)",
                "I work with you",
                "For the Light, I work for good!"
            }
        },
        new VocabularyEntry
        {
            Id = 68,
            PremortalWord = "Het",
            Meanings = new List<string> { "language", "talking", "speech", "communication" },
            PartOfSpeech = "Noun, Verb, Modifier, Interjection",
            Pronunciation = "heht",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As verb: to say, to talk, to chat, to communicate. As modifier: talking. Interjection: Hello, hi!",
            ExampleSentences = new List<string>
            {
                "Het!",
                "Mii e' het i yaamo mii Matthew"
            },
            ExampleTranslations = new List<string>
            {
                "Hello! / Hi!",
                "I speak my name: Matthew"
            }
        },
        new VocabularyEntry
        {
            Id = 69,
            PremortalWord = "Het'kaa",
            Meanings = new List<string> { "away", "manner", "custom", "road", "path", "doctrine", "system", "method" },
            PartOfSpeech = "Noun",
            Pronunciation = "heht-kah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            ExampleSentences = new List<string>
            {
                "Het'kaa raast, lue Rue"
            },
            ExampleTranslations = new List<string>
            {
                "Walk the good path, and lead with mind"
            }
        },
        new VocabularyEntry
        {
            Id = 70,
            PremortalWord = "Mun",
            Meanings = new List<string> { "world" },
            PartOfSpeech = "Noun",
            Pronunciation = "moon",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 71,
            PremortalWord = "Maa",
            Meanings = new List<string> { "money", "material wealth", "currency", "capital" },
            PartOfSpeech = "Noun",
            Pronunciation = "mah",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 72,
            PremortalWord = "Saewy",
            Meanings = new List<string> { "sex", "sexuality" },
            PartOfSpeech = "Noun",
            Pronunciation = "sah-eh-wee",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 73,
            PremortalWord = "Yaamo",
            Meanings = new List<string> { "word", "name" },
            PartOfSpeech = "Noun",
            Pronunciation = "yah-moh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            ExampleSentences = new List<string>
            {
                "Mii e' wok i yaamo",
                "Mii e' het i yaamo mii Matthew"
            },
            ExampleTranslations = new List<string>
            {
                "I make words (I speak)",
                "I speak my name: Matthew"
            }
        },
        new VocabularyEntry
        {
            Id = 74,
            PremortalWord = "Nae",
            Meanings = new List<string> { "sound", "noise", "voice" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "nah-eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As verb: to make noise, to sound, to ring, to play an instrument."
        },
        new VocabularyEntry
        {
            Id = 75,
            PremortalWord = "Mow",
            Meanings = new List<string> { "woof", "meow", "moo", "cute animal noise" },
            PartOfSpeech = "Noun, Interjection",
            Pronunciation = "mow",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },

        // CATEGORY 6: QUALITIES & DESCRIPTIONS

        new VocabularyEntry
        {
            Id = 76,
            PremortalWord = "Sil",
            Meanings = new List<string> { "small", "little", "young", "a bit", "short", "few", "less" },
            PartOfSpeech = "Verb, Modifier",
            Pronunciation = "seel",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As verb: to reduce, to shorten, to shrink, to lessen.",
            ExampleSentences = new List<string>
            {
                "Berii sil"
            },
            ExampleTranslations = new List<string>
            {
                "Small fruit"
            }
        },
        new VocabularyEntry
        {
            Id = 77,
            PremortalWord = "Rey",
            Meanings = new List<string> { "big", "tall", "long", "adult", "important", "size" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "ray",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As verb: to enlarge, to lengthen.",
            ExampleSentences = new List<string>
            {
                "Le'et e' rey"
            },
            ExampleTranslations = new List<string>
            {
                "The sun is big"
            }
        },
        new VocabularyEntry
        {
            Id = 78,
            PremortalWord = "Nii",
            Meanings = new List<string> { "high up", "above", "top", "over", "on" },
            PartOfSpeech = "Noun, Modifier, Preposition",
            Pronunciation = "nee",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: superior, elevated, religious, formal."
        },
        new VocabularyEntry
        {
            Id = 79,
            PremortalWord = "Bor",
            Meanings = new List<string> { "bottom", "lower part", "under", "below", "floor", "beneath" },
            PartOfSpeech = "Noun, Modifier, Preposition",
            Pronunciation = "bohr",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: low, lower, bottom, down."
        },
        new VocabularyEntry
        {
            Id = 80,
            PremortalWord = "Tel",
            Meanings = new List<string> { "side", "hip", "next to", "in the accompaniment of", "with", "neighboring" },
            PartOfSpeech = "Noun, Preposition",
            Pronunciation = "tehl",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            ExampleSentences = new List<string>
            {
                "Mii e' wok i Los tel Wvae"
            },
            ExampleTranslations = new List<string>
            {
                "I work with you"
            }
        },
        new VocabularyEntry
        {
            Id = 81,
            PremortalWord = "Inin",
            Meanings = new List<string> { "inside", "inner world", "center", "stomach" },
            PartOfSpeech = "Noun, Modifier, Preposition",
            Pronunciation = "ee-neen",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: inner, internal."
        },
        new VocabularyEntry
        {
            Id = 82,
            PremortalWord = "Om",
            Meanings = new List<string> { "outside", "surface", "skin", "shell", "bark", "shape", "peel" },
            PartOfSpeech = "Noun, Preposition",
            Pronunciation = "ohm",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 83,
            PremortalWord = "Wite",
            Meanings = new List<string> { "white thing", "lightness", "white", "light (color)" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "wee-teh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 84,
            PremortalWord = "Rev",
            Meanings = new List<string> { "red" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "rehv",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 85,
            PremortalWord = "Vlu",
            Meanings = new List<string> { "blue", "blue green" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "vloo",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 86,
            PremortalWord = "Yel",
            Meanings = new List<string> { "yellow", "light green" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "yehl",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 87,
            PremortalWord = "Nevwae",
            Meanings = new List<string> { "new", "fresh", "another", "more" },
            PartOfSpeech = "Modifier, Verb",
            Pronunciation = "nehv-wah-eh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As verb: renew, renovate, freshen."
        },
        new VocabularyEntry
        {
            Id = 88,
            PremortalWord = "Vwr",
            Meanings = new List<string> { "difference" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "vvr",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: different. Context: otherwise, or else. As verb: to change, to alter, to modify."
        },
        new VocabularyEntry
        {
            Id = 89,
            PremortalWord = "S'aa",
            Meanings = new List<string> { "same", "similar", "equal", "of equal status or position" },
            PartOfSpeech = "Modifier, Preposition",
            Pronunciation = "sah",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As preposition: like, as, seem."
        },
        new VocabularyEntry
        {
            Id = 90,
            PremortalWord = "Sol",
            Meanings = new List<string> { "only", "sole", "but", "that's all" },
            PartOfSpeech = "Modifier",
            Pronunciation = "sohl",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 91,
            PremortalWord = "Tik",
            Meanings = new List<string> { "end", "tip" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "teek",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As verb: to finish, to close, to end, to turn off, to stop. As modifier: completed, finished, past, done, ago."
        },

        // CATEGORY 7: NUMBERS & QUANTITIES

        new VocabularyEntry
        {
            Id = 92,
            PremortalWord = "Un",
            Meanings = new List<string> { "one" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "oon",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "As modifier: one, a, unit, part, piece. As verb: unite to make one."
        },
        new VocabularyEntry
        {
            Id = 93,
            PremortalWord = "Tut",
            Meanings = new List<string> { "two", "dup", "pair" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "toot",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "As verb: double, separate/cut/divide in two."
        },
        new VocabularyEntry
        {
            Id = 95,
            PremortalWord = "Mune",
            Meanings = new List<string> { "many", "very", "much", "several", "a lot", "abundant", "numerous", "more", "amount", "quantity" },
            PartOfSpeech = "Modifier, Verb",
            Pronunciation = "moo-neh",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "As verb: to make many or much."
        },
        new VocabularyEntry
        {
            Id = 96,
            PremortalWord = "Rae",
            Meanings = new List<string> { "number", "count" },
            PartOfSpeech = "Noun",
            Pronunciation = "rah-eh",
            ThematicCategory = ThematicCategory.NumbersAndQuantities
        },

        // GRAMMAR PARTICLES & FUNCTION WORDS (categorized as Society & Culture for now)

        new VocabularyEntry
        {
            Id = 97,
            PremortalWord = "e'",
            Meanings = new List<string> { "separator between subject and verb", "introduces new verb for same subject" },
            PartOfSpeech = "Particle",
            Pronunciation = "eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Essential grammar particle. Separates subject from its verb.",
            ExampleSentences = new List<string>
            {
                "Mii e' wok i yaamo",
                "Set e' ha'et i raast?",
                "Le'et e' rey"
            },
            ExampleTranslations = new List<string>
            {
                "I make words (I speak)",
                "Are you feeling good?",
                "The sun is big"
            }
        },
        new VocabularyEntry
        {
            Id = 98,
            PremortalWord = "i",
            Meanings = new List<string> { "introduces a direct object" },
            PartOfSpeech = "Particle",
            Pronunciation = "ee",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Essential grammar particle. Marks the direct object in a sentence.",
            ExampleSentences = new List<string>
            {
                "Mii e' wok i yaamo",
                "Set e' ha'et i raast?",
                "Mii e' ha'et i kiki"
            },
            ExampleTranslations = new List<string>
            {
                "I make words",
                "Are you feeling good?",
                "I feel love"
            }
        },
        new VocabularyEntry
        {
            Id = 99,
            PremortalWord = "Vek",
            Meanings = new List<string> { "separator used between adverb or phrase of context and sentence" },
            PartOfSpeech = "Particle",
            Pronunciation = "vehk",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Contextual marker. Introduces contextual information before main sentence.",
            ExampleSentences = new List<string>
            {
                "Vek Le'et, Mii e' wok i raast!"
            },
            ExampleTranslations = new List<string>
            {
                "For the Light, I work for good!"
            }
        },
        new VocabularyEntry
        {
            Id = 100,
            PremortalWord = "en",
            Meanings = new List<string> { "and" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "ehn",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Used to coordinate head nouns.",
            ExampleSentences = new List<string>
            {
                "Aar'aa e' krii en rey"
            },
            ExampleTranslations = new List<string>
            {
                "The air is cold and big (strong)"
            }
        },
        new VocabularyEntry
        {
            Id = 101,
            PremortalWord = "Naa",
            Meanings = new List<string> { "no", "not", "none", "un-something", "nothing", "negation", "zero" },
            PartOfSpeech = "Modifier, Interjection",
            Pronunciation = "nah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Negation word. Interjection: no!",
            ExampleSentences = new List<string>
            {
                "Naa, mii naa e' ten i berii"
            },
            ExampleTranslations = new List<string>
            {
                "No, I don't have fruit"
            }
        },
        new VocabularyEntry
        {
            Id = 102,
            PremortalWord = "Yaa",
            Meanings = new List<string> { "yes", "all", "positive-something", "positive" },
            PartOfSpeech = "Modifier, Interjection",
            Pronunciation = "yah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Affirmation word. Interjection: yes!",
            ExampleSentences = new List<string>
            {
                "Yaa, mii e' raast"
            },
            ExampleTranslations = new List<string>
            {
                "Yes, I am good"
            }
        },
        new VocabularyEntry
        {
            Id = 103,
            PremortalWord = "key",
            Meanings = new List<string> { "what", "which", "question", "word" },
            PartOfSpeech = "Pronoun, Modifier",
            Pronunciation = "kay",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Question word. Used to ask 'what' or 'which'."
        },
        new VocabularyEntry
        {
            Id = 104,
            PremortalWord = "Si",
            Meanings = new List<string> { "this", "that" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "see",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 105,
            PremortalWord = "Tua",
            Meanings = new List<string> { "also", "too", "even", "indeed" },
            PartOfSpeech = "Modifier",
            Pronunciation = "too-ah",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Emphasizes the words before it."
        },
        new VocabularyEntry
        {
            Id = 106,
            PremortalWord = "Yi",
            Meanings = new List<string> { "of", "belonging to" },
            PartOfSpeech = "Preposition",
            Pronunciation = "yee",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },

        // VERBS & ACTIONS (various categories)

        new VocabularyEntry
        {
            Id = 107,
            PremortalWord = "Lue",
            Meanings = new List<string> { "to be located in/at/on", "to be there", "to be present", "to be real/true", "to exist", "to be awake", "truth" },
            PartOfSpeech = "Verb, Noun, Preposition",
            Pronunciation = "loo-eh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            ExampleSentences = new List<string>
            {
                "Mii e' ve lue Vaa'saa",
                "Le'et lue set",
                "Het'kaa raast, lue Rue"
            },
            ExampleTranslations = new List<string>
            {
                "I sleep in the house",
                "May the Light be with you",
                "Walk the good path, and lead with mind"
            }
        },
        new VocabularyEntry
        {
            Id = 108,
            PremortalWord = "Ve",
            Meanings = new List<string> { "to sleep", "to rest" },
            PartOfSpeech = "Verb, Modifier",
            Pronunciation = "veh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As modifier: sleeping, of sleep.",
            ExampleSentences = new List<string>
            {
                "Mii e' ve lue Vaa'saa",
                "Set e' wil i ve"
            },
            ExampleTranslations = new List<string>
            {
                "I sleep in the house",
                "They want to rest"
            }
        },
        new VocabularyEntry
        {
            Id = 109,
            PremortalWord = "Hir",
            Meanings = new List<string> { "to come", "to become", "to arrive", "to happen", "to pursue actions", "to arrive to", "to manage to", "to start to", "to bring about", "to summon", "event", "happening", "chance", "arrival", "beginning" },
            PartOfSpeech = "Verb, Noun, Modifier",
            Pronunciation = "heer",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As modifier: coming, future."
        },
        new VocabularyEntry
        {
            Id = 110,
            PremortalWord = "Towo",
            Meanings = new List<string> { "to", "in order to", "towards", "for", "until", "movement", "transportation" },
            PartOfSpeech = "Verb, Noun, Modifier, Preposition",
            Pronunciation = "toh-woh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As verb: go to, to walk, to travel, to move, to leave. As modifier: moving, mobile, through."
        },
        new VocabularyEntry
        {
            Id = 111,
            PremortalWord = "Hek",
            Meanings = new List<string> { "to stay", "to wait", "to remain", "to keep" },
            PartOfSpeech = "Verb, Modifier",
            Pronunciation = "hehk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: remaining, stationary, permanent, sedentary."
        },
        new VocabularyEntry
        {
            Id = 112,
            PremortalWord = "Ten",
            Meanings = new List<string> { "to have", "to contain", "having" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "tehn",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Hir + ten: to receive, to get, to take, to obtain.",
            ExampleSentences = new List<string>
            {
                "Mii e' ten i berii"
            },
            ExampleTranslations = new List<string>
            {
                "I have fruit"
            }
        },
        new VocabularyEntry
        {
            Id = 113,
            PremortalWord = "Taebae",
            Meanings = new List<string> { "to give", "to put", "to send", "to place", "to release", "to emit", "to cause" },
            PartOfSpeech = "Verb",
            Pronunciation = "tah-eh-bah-eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 114,
            PremortalWord = "Vaer",
            Meanings = new List<string> { "to see", "to look at", "to watch", "to read", "to watch out", "to pay attention to", "to look for" },
            PartOfSpeech = "Verb",
            Pronunciation = "vah-ehr",
            ThematicCategory = ThematicCategory.EmotionsAndMind
        },
        new VocabularyEntry
        {
            Id = 115,
            PremortalWord = "ii'ee",
            Meanings = new List<string> { "to listen", "to hear", "to obey", "to pay attention to", "ear" },
            PartOfSpeech = "Verb, Noun, Modifier",
            Pronunciation = "ee-eh-eh",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "As modifier: auditory, hearing."
        },
        new VocabularyEntry
        {
            Id = 116,
            PremortalWord = "Yen",
            Meanings = new List<string> { "to open", "to turn on" },
            PartOfSpeech = "Verb",
            Pronunciation = "yehn",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 117,
            PremortalWord = "Wyr",
            Meanings = new List<string> { "to use" },
            PartOfSpeech = "Verb, Preposition",
            Pronunciation = "weer",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As preposition: with."
        },
        new VocabularyEntry
        {
            Id = 118,
            PremortalWord = "Khen",
            Meanings = new List<string> { "can", "is able to", "is allowed to", "may", "is possible", "to make possible", "to enable", "to allow", "to permit", "possibility", "ability", "power to do things", "permission" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "kehn",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Context: it is possible that."
        },
        new VocabularyEntry
        {
            Id = 119,
            PremortalWord = "Mis",
            Meanings = new List<string> { "away", "absent", "missing", "absence" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "mees",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As verb: to throw away, to remove, to get rid of."
        },

        // ADDITIONAL WORDS (continuing through dictionary)

        new VocabularyEntry
        {
            Id = 120,
            PremortalWord = "aal",
            Meanings = new List<string> { "all", "everything", "anything", "life", "the universe" },
            PartOfSpeech = "Pronoun, Modifier",
            Pronunciation = "ahl",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: all, every, complete, whole."
        },
        new VocabularyEntry
        {
            Id = 121,
            PremortalWord = "aat",
            Meanings = new List<string> { "from", "by", "because of", "since", "origin", "cause" },
            PartOfSpeech = "Preposition",
            Pronunciation = "aht",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions
        },
        new VocabularyEntry
        {
            Id = 122,
            PremortalWord = "aaw",
            Meanings = new List<string> { "Well (emotional word)", "ah", "ha", "uh", "oh", "ooh", "aww" },
            PartOfSpeech = "Interjection",
            Pronunciation = "aw",
            ThematicCategory = ThematicCategory.EmotionsAndMind
        },
        new VocabularyEntry
        {
            Id = 123,
            PremortalWord = "et'",
            Meanings = new List<string> { "Hey! Calling someone's attention" },
            PartOfSpeech = "Interjection",
            Pronunciation = "eht",
            ThematicCategory = ThematicCategory.SocietyAndCulture
        },
        new VocabularyEntry
        {
            Id = 124,
            PremortalWord = "Met'kesh'et",
            Meanings = new List<string> { "blunder", "accident", "mistake", "destruction", "damage", "breaking" },
            PartOfSpeech = "Noun, Verb, Interjection",
            Pronunciation = "meht-kesh-eht",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to screw up, botch, ruin, break, hurt, injure, damage, spoil. Expletive: 'Dang!'"
        },
        new VocabularyEntry
        {
            Id = 125,
            PremortalWord = "ilo",
            Meanings = new List<string> { "eye" },
            PartOfSpeech = "Noun",
            Pronunciation = "ee-loh",
            ThematicCategory = ThematicCategory.PeopleAndBeings
        },
        new VocabularyEntry
        {
            Id = 126,
            PremortalWord = "Pensaa",
            Meanings = new List<string> { "to think", "thought", "to ponder", "to consider", "thinking" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "pen-sah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: thought, thinking. As verb: to think, to ponder, to consider."
        },
        new VocabularyEntry
        {
            Id = 127,
            PremortalWord = "aamonaa",
            Meanings = new List<string> { "peace", "harmony", "calm", "tranquility", "serenity" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "ah-moh-nah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to calm, to bring peace, to harmonize. As modifier: peaceful, calm, harmonious."
        },
        new VocabularyEntry
        {
            Id = 128,
            PremortalWord = "haa'kaa",
            Meanings = new List<string> { "joy", "happiness", "delight", "gladness", "elation" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "hah-kah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to bring joy, to delight, to make happy. As modifier: joyful, happy, delightful."
        },
        new VocabularyEntry
        {
            Id = 129,
            PremortalWord = "prii",
            Meanings = new List<string> { "early", "first", "beginning", "initial", "soon" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "pree",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: early, first, initial. As noun: the beginning, the first time."
        },

        // TIME CONCEPTS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 131,
            PremortalWord = "Tik'nae",
            Meanings = new List<string> { "yesterday", "the day before", "past day" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "tik-nah-eh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'finished-day'. As modifier: of yesterday."
        },
        new VocabularyEntry
        {
            Id = 132,
            PremortalWord = "Hir'nae",
            Meanings = new List<string> { "tomorrow", "the next day", "coming day" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "heer-nah-eh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'coming-day'. As modifier: of tomorrow."
        },
        new VocabularyEntry
        {
            Id = 133,
            PremortalWord = "Priu",
            Meanings = new List<string> { "before", "earlier than", "prior to", "preceding" },
            PartOfSpeech = "Preposition, Conjunction",
            Pronunciation = "pree-oo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Temporal preposition. Marks something that happens earlier in time sequence."
        },
        new VocabularyEntry
        {
            Id = 134,
            PremortalWord = "Tiku",
            Meanings = new List<string> { "after", "later than", "following", "subsequent to" },
            PartOfSpeech = "Preposition, Conjunction",
            Pronunciation = "tee-koo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Temporal preposition. Marks something that happens later in time sequence."
        },
        new VocabularyEntry
        {
            Id = 136,
            PremortalWord = "Vaet",
            Meanings = new List<string> { "sometimes", "occasionally", "often", "frequency", "at times" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "vah-eht",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "As modifier: occasional, frequent. As noun: frequency, occurrence rate."
        },

        // QUESTION WORDS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 137,
            PremortalWord = "Kelu",
            Meanings = new List<string> { "where", "at what place", "in which location" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "keh-loo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Question word for location. Related to 'Lue' (to be located)."
        },
        new VocabularyEntry
        {
            Id = 138,
            PremortalWord = "Keti",
            Meanings = new List<string> { "when", "at what time", "at which moment" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "keh-tee",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Question word for time. Related to 'Tiem'et' (time)."
        },
        new VocabularyEntry
        {
            Id = 139,
            PremortalWord = "Keruu",
            Meanings = new List<string> { "why", "for what reason", "what purpose" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "keh-roo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Question word for reason or purpose. Often paired with 'aat' (because) in answers."
        },
        new VocabularyEntry
        {
            Id = 140,
            PremortalWord = "Kevo",
            Meanings = new List<string> { "how", "in what way", "by what method", "in what manner" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "keh-voh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Question word for manner or method."
        },
        new VocabularyEntry
        {
            Id = 141,
            PremortalWord = "Kelos",
            Meanings = new List<string> { "who", "which person", "what being" },
            PartOfSpeech = "Pronoun",
            Pronunciation = "keh-lohs",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Question word for person. Related to 'Los' (person). Can also use 'key Los' but this is more concise."
        },

        // CONJUNCTIONS & LOGICAL CONNECTORS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 142,
            PremortalWord = "Yo",
            Meanings = new List<string> { "or", "alternatively", "either" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "yoh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Presents alternatives or choices. Used in questions and statements."
        },
        new VocabularyEntry
        {
            Id = 143,
            PremortalWord = "Si'en",
            Meanings = new List<string> { "if", "in case that", "supposing that", "provided that" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "see-ehn",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Introduces conditional clauses. Often paired with 'Siik' (then) for if-then constructions."
        },
        new VocabularyEntry
        {
            Id = 144,
            PremortalWord = "Vektik",
            Meanings = new List<string> { "until", "up to", "till", "by the time that" },
            PartOfSpeech = "Preposition, Conjunction",
            Pronunciation = "vehk-tik",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Marks temporal endpoint. Literally 'for-finished' (Vek + Tik)."
        },
        new VocabularyEntry
        {
            Id = 145,
            PremortalWord = "Siik",
            Meanings = new List<string> { "then", "therefore", "consequently", "as a result" },
            PartOfSpeech = "Conjunction, Modifier",
            Pronunciation = "seek",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Logical consequence marker. Often paired with 'Si'en' (if) for if-then constructions."
        },

        // NUMBERS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 146,
            PremortalWord = "Saa",
            Meanings = new List<string> { "three", "3" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "sah",
            ThematicCategory = ThematicCategory.NumbersAndQuantities
        },
        new VocabularyEntry
        {
            Id = 153,
            PremortalWord = "Tek",
            Meanings = new List<string> { "ten", "10" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "tehk",
            ThematicCategory = ThematicCategory.NumbersAndQuantities
        },
        new VocabularyEntry
        {
            Id = 154,
            PremortalWord = "Sen",
            Meanings = new List<string> { "hundred", "100" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "sehn",
            ThematicCategory = ThematicCategory.NumbersAndQuantities
        },
        new VocabularyEntry
        {
            Id = 155,
            PremortalWord = "Mil",
            Meanings = new List<string> { "thousand", "1000" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "meel",
            ThematicCategory = ThematicCategory.NumbersAndQuantities
        },

        // CORE VERBS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 156,
            PremortalWord = "Mem'rii",
            Meanings = new List<string> { "remember", "recall", "recollect", "keep in mind", "commemorate" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "mehm-ree",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: memory, remembrance. Critical for honoring ancestors and traditions."
        },
        new VocabularyEntry
        {
            Id = 157,
            PremortalWord = "Namem",
            Meanings = new List<string> { "forget", "not remember", "lose memory of", "neglect" },
            PartOfSpeech = "Verb",
            Pronunciation = "nah-mehm",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'not-remember' (Naa + Mem'rii concept). Opposite of Mem'rii."
        },
        new VocabularyEntry
        {
            Id = 158,
            PremortalWord = "Saavi",
            Meanings = new List<string> { "teach", "instruct", "educate", "guide", "show the way" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "sah-vee",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: teacher, instructor. Distinct from Naa't (wisdom/knowledge itself)."
        },
        new VocabularyEntry
        {
            Id = 159,
            PremortalWord = "Aed",
            Meanings = new List<string> { "help", "assist", "aid", "support", "lend a hand" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "ah-ehd",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: help, assistance, aid. Core community value."
        },
        new VocabularyEntry
        {
            Id = 160,
            PremortalWord = "Truu",
            Meanings = new List<string> { "try", "attempt", "endeavor", "make effort", "practice" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "troo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: attempt, effort, trial. Important for learning and spiritual growth."
        },
        new VocabularyEntry
        {
            Id = 161,
            PremortalWord = "Tekon",
            Meanings = new List<string> { "continue", "persist", "keep going", "carry on", "maintain" },
            PartOfSpeech = "Verb",
            Pronunciation = "teh-kohn",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Emphasizes persistence and endurance in practice or journey."
        },
        new VocabularyEntry
        {
            Id = 162,
            PremortalWord = "Kwest",
            Meanings = new List<string> { "ask", "request", "inquire", "question", "seek to know" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "kwest",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: question, request, inquiry. Important for learning and dialogue."
        },
        new VocabularyEntry
        {
            Id = 163,
            PremortalWord = "Respaa",
            Meanings = new List<string> { "answer", "reply", "respond", "give response" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "rehs-pah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: answer, response, reply. Pairs with Kwest (ask)."
        },

        // IMPORTANT VERBS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 164,
            PremortalWord = "Beltru",
            Meanings = new List<string> { "believe", "have faith in", "trust in truth of", "accept as true" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "behl-troo",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: belief, faith. Spiritual concept of accepting spiritual truths."
        },
        new VocabularyEntry
        {
            Id = 165,
            PremortalWord = "Hopu",
            Meanings = new List<string> { "hope", "wish for", "aspire", "desire outcome" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "hoh-poo",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: hope, aspiration. Spiritual optimism for positive outcomes."
        },
        new VocabularyEntry
        {
            Id = 166,
            PremortalWord = "Trest",
            Meanings = new List<string> { "trust", "have confidence in", "rely on", "depend on" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "trehst",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: trust, confidence. Deeper than belief - active reliance on someone/something."
        },
        new VocabularyEntry
        {
            Id = 167,
            PremortalWord = "Promis",
            Meanings = new List<string> { "promise", "vow", "pledge", "commit to", "swear" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "proh-mees",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: promise, vow, pledge. Sacred commitment in Premortal culture."
        },
        new VocabularyEntry
        {
            Id = 168,
            PremortalWord = "Gruu",
            Meanings = new List<string> { "grow", "increase", "develop", "mature", "expand" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "groo",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "As noun: growth, development. Natural and spiritual growth."
        },
        new VocabularyEntry
        {
            Id = 169,
            PremortalWord = "Fiks",
            Meanings = new List<string> { "fix", "repair", "mend", "restore", "heal" },
            PartOfSpeech = "Verb",
            Pronunciation = "feeks",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Restoration concept - opposite of Met'kesh'et (break/damage)."
        },
        new VocabularyEntry
        {
            Id = 170,
            PremortalWord = "Vind",
            Meanings = new List<string> { "find", "discover", "locate", "uncover", "come upon" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "veend",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: discovery, finding. Important for seeking truth and paths."
        },
        new VocabularyEntry
        {
            Id = 171,
            PremortalWord = "Luset",
            Meanings = new List<string> { "lose", "misplace", "be unable to find", "forfeit" },
            PartOfSpeech = "Verb",
            Pronunciation = "loo-seht",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Opposite of Vind (find). Can mean losing objects or losing one's way."
        },
        new VocabularyEntry
        {
            Id = 172,
            PremortalWord = "Miit",
            Meanings = new List<string> { "meet", "encounter", "come together", "gather with" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "meet",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: meeting, gathering, encounter. Important for community."
        },
        new VocabularyEntry
        {
            Id = 173,
            PremortalWord = "Levet",
            Meanings = new List<string> { "leave", "depart", "go away from", "exit", "abandon" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "leh-veht",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: departure, leaving. Emphasizes separation/departure, distinct from Towo (go toward)."
        },
        new VocabularyEntry
        {
            Id = 174,
            PremortalWord = "Retuur",
            Meanings = new List<string> { "return", "come back", "go back", "return to origin" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "reh-toor",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: return, homecoming. Emphasizes coming back, distinct from Hir (arrive/come)."
        },
        new VocabularyEntry
        {
            Id = 175,
            PremortalWord = "Tekuu",
            Meanings = new List<string> { "hold", "grasp", "grip", "clutch", "keep in hand" },
            PartOfSpeech = "Verb",
            Pronunciation = "teh-koo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Physical holding or metaphorical (hold onto hope, hold beliefs)."
        },
        new VocabularyEntry
        {
            Id = 176,
            PremortalWord = "Tuch",
            Meanings = new List<string> { "touch", "make contact with", "feel by touching" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "tooch",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: touch, contact. Physical and metaphorical connection."
        },
        new VocabularyEntry
        {
            Id = 177,
            PremortalWord = "Kanet",
            Meanings = new List<string> { "sing", "chant", "vocalize melodically", "make song" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "kah-neht",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As noun: song, singing, chant. Important for rituals and spiritual practice."
        },
        new VocabularyEntry
        {
            Id = 178,
            PremortalWord = "Lafu",
            Meanings = new List<string> { "laugh", "express mirth", "find amusing" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "lah-foo",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: laughter, amusement. Expression of joy and lightness."
        },
        new VocabularyEntry
        {
            Id = 179,
            PremortalWord = "Wepu",
            Meanings = new List<string> { "cry", "weep", "shed tears", "mourn" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "weh-poo",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: tears, weeping, crying. Expression of sorrow or intense emotion."
        },

        // MOVEMENT & POSITION VERBS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 180,
            PremortalWord = "Situ",
            Meanings = new List<string> { "sit", "be seated", "take a seat" },
            PartOfSpeech = "Verb",
            Pronunciation = "see-too",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Basic position verb. Often used in meditation and learning contexts."
        },
        new VocabularyEntry
        {
            Id = 181,
            PremortalWord = "Stenu",
            Meanings = new List<string> { "stand", "be upright", "rise to standing" },
            PartOfSpeech = "Verb",
            Pronunciation = "steh-noo",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Basic position verb. Often used in ritual and formal contexts."
        },
        new VocabularyEntry
        {
            Id = 182,
            PremortalWord = "Falu",
            Meanings = new List<string> { "fall", "drop", "descend", "tumble" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "fah-loo",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "As noun: a fall, descent. Physical or metaphorical (fall from grace)."
        },
        new VocabularyEntry
        {
            Id = 183,
            PremortalWord = "Risu",
            Meanings = new List<string> { "rise", "ascend", "go up", "elevate", "awaken" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "ree-soo",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "As noun: rising, ascent, awakening. Spiritual awakening concept. Opposite of Falu."
        },

        // BODY PARTS EXTENDED (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 184,
            PremortalWord = "Digii",
            Meanings = new List<string> { "finger", "digit", "pointer" },
            PartOfSpeech = "Noun",
            Pronunciation = "dee-gee",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Individual finger. Related to Baam (hand/arm)."
        },
        new VocabularyEntry
        {
            Id = 185,
            PremortalWord = "Bonet",
            Meanings = new List<string> { "bone", "skeleton", "skeletal structure" },
            PartOfSpeech = "Noun",
            Pronunciation = "boh-neht",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Internal structure. Symbol of strength and foundation."
        },
        new VocabularyEntry
        {
            Id = 186,
            PremortalWord = "Vik'waat",
            Meanings = new List<string> { "blood", "life fluid", "vital essence" },
            PartOfSpeech = "Noun",
            Pronunciation = "veek-waht",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'vital-water'. Sacred life force in Premortal spirituality."
        },
        new VocabularyEntry
        {
            Id = 187,
            PremortalWord = "Aar'hae",
            Meanings = new List<string> { "breath", "breathing", "respiration", "life breath" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "ahr-hah-eh",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'air-heart'. As verb: to breathe. Connection between air element and life force."
        },

        // FAMILY & RELATIONSHIPS EXTENDED (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 188,
            PremortalWord = "Sib'maa",
            Meanings = new List<string> { "brother", "male sibling" },
            PartOfSpeech = "Noun",
            Pronunciation = "seeb-mah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Male sibling. Can be combined with Maa'ywe for clarity: Sib'maa Maa'ywe."
        },
        new VocabularyEntry
        {
            Id = 189,
            PremortalWord = "Sib'naa",
            Meanings = new List<string> { "sister", "female sibling" },
            PartOfSpeech = "Noun",
            Pronunciation = "seeb-nah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Female sibling. Can be combined with Naa'ywe for clarity: Sib'naa Naa'ywe."
        },
        new VocabularyEntry
        {
            Id = 190,
            PremortalWord = "Vor'los",
            Meanings = new List<string> { "friend", "companion", "close associate" },
            PartOfSpeech = "Noun",
            Pronunciation = "vohr-lohs",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'community-person'. Important social bond beyond family."
        },

        // EMOTIONS & STATES EXTENDED (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 191,
            PremortalWord = "Fur'hae",
            Meanings = new List<string> { "anger", "rage", "fury", "wrath" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "foor-hah-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to anger, to enrage. As modifier: angry, furious, wrathful."
        },
        new VocabularyEntry
        {
            Id = 192,
            PremortalWord = "Vrek'hae",
            Meanings = new List<string> { "fear", "afraid", "frightened", "terror" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "vrehk-hah-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to fear, to be afraid. As modifier: fearful, afraid, terrified."
        },
        new VocabularyEntry
        {
            Id = 193,
            PremortalWord = "Val'hae",
            Meanings = new List<string> { "courage", "bravery", "valor", "brave" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "vahl-hah-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As modifier: brave, courageous, valiant. Facing fear with strength. Hero concept."
        },
        new VocabularyEntry
        {
            Id = 194,
            PremortalWord = "Aston",
            Meanings = new List<string> { "surprise", "astonishment", "amazement", "shocked" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "ahs-tohn",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to surprise, to astonish. As modifier: surprised, shocked, amazed."
        },
        new VocabularyEntry
        {
            Id = 195,
            PremortalWord = "Vvr'rue",
            Meanings = new List<string> { "confused", "confusion", "bewildered", "perplexed" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "vvr-roo-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'different-mind'. As modifier: confused, bewildered. State of mental uncertainty."
        },
        new VocabularyEntry
        {
            Id = 196,
            PremortalWord = "Vik'kaa",
            Meanings = new List<string> { "grateful", "gratitude", "thankful", "appreciation" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "veek-kah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As modifier: grateful, thankful, appreciative. Core cultural value of recognizing gifts."
        },
        new VocabularyEntry
        {
            Id = 197,
            PremortalWord = "Regret",
            Meanings = new List<string> { "sorry", "apology", "regret", "remorse" },
            PartOfSpeech = "Noun, Verb, Interjection",
            Pronunciation = "reh-greht",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As verb: to apologize, to feel sorry. Interjection: Sorry! Expression of regret or remorse."
        },
        new VocabularyEntry
        {
            Id = 198,
            PremortalWord = "Navik",
            Meanings = new List<string> { "forgive", "pardon", "absolve", "let go of offense" },
            PartOfSpeech = "Verb, Noun",
            Pronunciation = "nah-veek",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As noun: forgiveness, pardon. Spiritual concept of releasing blame and restoring harmony."
        },
        new VocabularyEntry
        {
            Id = 199,
            PremortalWord = "Vik'maal",
            Meanings = new List<string> { "pain", "suffering", "hurt", "ache", "agony" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "veek-mahl",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'vital-bad'. As verb: to hurt, to pain, to suffer. Physical or emotional pain."
        },
        new VocabularyEntry
        {
            Id = 200,
            PremortalWord = "Fatigu",
            Meanings = new List<string> { "tired", "weary", "exhausted", "fatigue" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "fah-tee-goo",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "As modifier: tired, weary, exhausted. State of physical or mental weariness."
        },
        new VocabularyEntry
        {
            Id = 201,
            PremortalWord = "Lik'wil",
            Meanings = new List<string> { "hungry", "hunger", "appetite", "need for food" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "leek-weel",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'eat-desire'. As modifier: hungry. Physical need for nourishment."
        },
        new VocabularyEntry
        {
            Id = 202,
            PremortalWord = "Waat'wil",
            Meanings = new List<string> { "thirsty", "thirst", "need for water", "need for drink" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "waht-weel",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'water-desire'. As modifier: thirsty. Physical need for liquid."
        },

        // WEATHER & NATURAL PHENOMENA (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 203,
            PremortalWord = "Waat'falu",
            Meanings = new List<string> { "rain", "rainfall", "precipitation" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "waht-fah-loo",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'water-fall'. As verb: to rain. Life-giving water from sky."
        },
        new VocabularyEntry
        {
            Id = 204,
            PremortalWord = "Vik'aar",
            Meanings = new List<string> { "storm", "tempest", "severe weather" },
            PartOfSpeech = "Noun",
            Pronunciation = "veek-ahr",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'vital-wind'. Powerful combination of wind and weather forces."
        },
        new VocabularyEntry
        {
            Id = 205,
            PremortalWord = "Aar'wite",
            Meanings = new List<string> { "cloud", "sky formation", "mist" },
            PartOfSpeech = "Noun",
            Pronunciation = "ahr-wee-teh",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'air-white'. Water suspended in air, often white or light colored."
        },
        new VocabularyEntry
        {
            Id = 206,
            PremortalWord = "Periuv",
            Meanings = new List<string> { "season", "period", "cycle", "recurring time" },
            PartOfSpeech = "Noun",
            Pronunciation = "peh-ree-oov",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Natural cycle or time period. Seasonal changes in nature."
        },
        new VocabularyEntry
        {
            Id = 207,
            PremortalWord = "Le'tiem",
            Meanings = new List<string> { "day", "daytime", "daylight period" },
            PartOfSpeech = "Noun",
            Pronunciation = "leh-tee-ehm",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'light-time'. Period when sun/light is present. Opposite of Kesh'tiem."
        },
        new VocabularyEntry
        {
            Id = 208,
            PremortalWord = "Kesh'tiem",
            Meanings = new List<string> { "night", "nighttime", "dark period" },
            PartOfSpeech = "Noun",
            Pronunciation = "kesh-tee-ehm",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'shadow-time'. Period when sun/light is absent. Opposite of Le'tiem."
        },

        // ABSTRACT CONCEPTS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 209,
            PremortalWord = "Nalue",
            Meanings = new List<string> { "lie", "falsehood", "untruth", "deception" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "nah-loo-eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'not-truth' (Naa + Lue). As verb: to lie, to deceive. Opposite of Lue (truth)."
        },
        new VocabularyEntry
        {
            Id = 210,
            PremortalWord = "Raast'vaa",
            Meanings = new List<string> { "justice", "fairness", "equity", "righteousness" },
            PartOfSpeech = "Noun",
            Pronunciation = "rahst-vah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'good-law' (Raast + Vaa'saa). Moral and social fairness concept."
        },
        new VocabularyEntry
        {
            Id = 211,
            PremortalWord = "Vek'rue",
            Meanings = new List<string> { "purpose", "reason for being", "intention", "goal" },
            PartOfSpeech = "Noun",
            Pronunciation = "vehk-roo-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'for-mind' (Vek + Rue). Core spiritual concept of why one exists or acts."
        },
        new VocabularyEntry
        {
            Id = 212,
            PremortalWord = "Tiem'maa",
            Meanings = new List<string> { "fate", "destiny", "predetermined path", "divine plan" },
            PartOfSpeech = "Noun",
            Pronunciation = "tee-ehm-mah",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'time-spirit' (Tiem'et + Maa). Path determined by divine forces."
        },
        new VocabularyEntry
        {
            Id = 213,
            PremortalWord = "Het'maa",
            Meanings = new List<string> { "prayer", "supplication", "communication with divine", "invocation" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "heht-mah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'speak-god' (Het + Maa). As verb: to pray. Sacred communication practice."
        },
        new VocabularyEntry
        {
            Id = 214,
            PremortalWord = "Maa'raast",
            Meanings = new List<string> { "blessing", "divine favor", "benediction", "grace" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "mah-rahst",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'god-good' (Maa + Raast). As verb: to bless. Positive divine intervention."
        },
        new VocabularyEntry
        {
            Id = 215,
            PremortalWord = "Maa'maal",
            Meanings = new List<string> { "curse", "divine disfavor", "hex", "bane" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "mah-mahl",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'god-bad' (Maa + Maal). As verb: to curse. Negative divine intervention. Opposite of Maa'raast."
        },
        new VocabularyEntry
        {
            Id = 216,
            PremortalWord = "Maa'vik",
            Meanings = new List<string> { "sacred", "holy", "consecrated", "divine", "spiritually significant" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "mah-veek",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'god-vital' (Maa + vik concept). As noun: holiness, sacredness. Set apart for divine purpose."
        },
        new VocabularyEntry
        {
            Id = 217,
            PremortalWord = "Vwr'mem",
            Meanings = new List<string> { "tradition", "ancestral practice", "time-honored custom", "heritage" },
            PartOfSpeech = "Noun",
            Pronunciation = "vvr-mehm",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'old-memory' (Vwr + Mem'rii). Cultural practices passed through generations."
        },
        new VocabularyEntry
        {
            Id = 218,
            PremortalWord = "Het'mem",
            Meanings = new List<string> { "story", "tale", "narrative", "account" },
            PartOfSpeech = "Noun",
            Pronunciation = "heht-mehm",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'speak-memory' (Het + Mem'rii). Oral tradition of passing knowledge through stories."
        },
        new VocabularyEntry
        {
            Id = 219,
            PremortalWord = "Tik'mem",
            Meanings = new List<string> { "history", "past events", "chronicle", "record of the past" },
            PartOfSpeech = "Noun",
            Pronunciation = "tik-mehm",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'past-memory' (Tik + Mem'rii). Collective memory of what has occurred."
        },
        new VocabularyEntry
        {
            Id = 220,
            PremortalWord = "Saavi'naa",
            Meanings = new List<string> { "lesson", "teaching", "moral", "educational content" },
            PartOfSpeech = "Noun",
            Pronunciation = "sah-vee-nah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'teach-knowledge' (Saavi + Naa't). Specific unit of instruction or wisdom imparted."
        },
        new VocabularyEntry
        {
            Id = 221,
            PremortalWord = "Kol'naa",
            Meanings = new List<string> { "symbol", "sign", "emblem", "representative mark" },
            PartOfSpeech = "Noun",
            Pronunciation = "kohl-nah",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'color-knowledge' (Kol + Naa't). Visual representation carrying meaning or knowledge."
        },
        new VocabularyEntry
        {
            Id = 222,
            PremortalWord = "Taebae'raast",
            Meanings = new List<string> { "gift", "present", "offering", "donation" },
            PartOfSpeech = "Noun",
            Pronunciation = "tah-eh-bah-eh-rahst",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'give-good' (Taebae + Raast). Something given with positive intent or goodwill."
        },

        // DIRECTIONAL & SPATIAL EXTENDED (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 223,
            PremortalWord = "Baam'naa",
            Meanings = new List<string> { "left", "left side", "left direction" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "bahm-nah",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'hand-no' (Baam + Naa). Left side or direction, distinct from Raast (morally right)."
        },
        new VocabularyEntry
        {
            Id = 224,
            PremortalWord = "Baam'yaa",
            Meanings = new List<string> { "right", "right side", "right direction" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "bahm-yah",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'hand-yes' (Baam + Yaa). Right side or direction, distinct from Raast (morally right)."
        },
        new VocabularyEntry
        {
            Id = 225,
            PremortalWord = "Lirmaa'towo",
            Meanings = new List<string> { "forward", "ahead", "onward", "in front direction" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "leer-mah-toh-woh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'front-move' (Lirmaa + Towo). Movement toward the front or forward direction."
        },
        new VocabularyEntry
        {
            Id = 226,
            PremortalWord = "Simaa'towo",
            Meanings = new List<string> { "backward", "behind", "rearward", "back direction" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "see-mah-toh-woh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'back-move' (Simaa + Towo). Movement toward the rear or backward direction. Opposite of Lirmaa'towo."
        },
        new VocabularyEntry
        {
            Id = 227,
            PremortalWord = "Tel'tut",
            Meanings = new List<string> { "between", "in the middle of", "among two" },
            PartOfSpeech = "Preposition",
            Pronunciation = "tehl-toot",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'with-two' (Tel + Tut). Spatial relationship of being positioned between two things."
        },
        new VocabularyEntry
        {
            Id = 228,
            PremortalWord = "Lue'siit",
            Meanings = new List<string> { "near", "close", "nearby", "in proximity" },
            PartOfSpeech = "Modifier, Preposition",
            Pronunciation = "loo-eh-seet",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'located-now' (Lue + Siit). Present in current/near location. Opposite of Lue'vwr."
        },
        new VocabularyEntry
        {
            Id = 229,
            PremortalWord = "Lue'vwr",
            Meanings = new List<string> { "far", "distant", "remote", "away" },
            PartOfSpeech = "Modifier, Preposition",
            Pronunciation = "loo-eh-vvr",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'located-different' (Lue + Vwr). Positioned at a different/distant location. Opposite of Lue'siit."
        },
        new VocabularyEntry
        {
            Id = 230,
            PremortalWord = "Om'tel",
            Meanings = new List<string> { "around", "surrounding", "encircling", "on all sides" },
            PartOfSpeech = "Preposition, Modifier",
            Pronunciation = "ohm-tehl",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'surface-with' (Om + Tel). On the outer surface surrounding something."
        },

        // PHYSICAL ACTION VERBS EXTENDED (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 231,
            PremortalWord = "Hir'ten",
            Meanings = new List<string> { "bring", "carry toward", "fetch", "convey here" },
            PartOfSpeech = "Verb",
            Pronunciation = "heer-tehn",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'come-take' (Hir + Ten). Carry something toward the speaker or destination."
        },
        new VocabularyEntry
        {
            Id = 232,
            PremortalWord = "Ten'towo",
            Meanings = new List<string> { "carry", "transport", "bear", "convey while moving" },
            PartOfSpeech = "Verb",
            Pronunciation = "tehn-toh-woh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'take-move' (Ten + Towo). Hold and transport something while traveling."
        },
        new VocabularyEntry
        {
            Id = 233,
            PremortalWord = "Taebae'vik",
            Meanings = new List<string> { "push", "shove", "press forward", "force away" },
            PartOfSpeech = "Verb",
            Pronunciation = "tah-eh-bah-eh-veek",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'give-force' (Taebae + vik concept). Apply force to move something away from oneself."
        },
        new VocabularyEntry
        {
            Id = 234,
            PremortalWord = "Ten'vik",
            Meanings = new List<string> { "pull", "draw toward", "tug", "drag" },
            PartOfSpeech = "Verb",
            Pronunciation = "tehn-veek",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'take-force' (Ten + vik concept). Apply force to move something toward oneself. Opposite of Taebae'vik."
        },
        new VocabularyEntry
        {
            Id = 235,
            PremortalWord = "Taebae'vwr",
            Meanings = new List<string> { "throw", "hurl", "cast", "toss" },
            PartOfSpeech = "Verb",
            Pronunciation = "tah-eh-bah-eh-vvr",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'give-different' (Taebae + Vwr). Propel something to a different location through air."
        },
        new VocabularyEntry
        {
            Id = 236,
            PremortalWord = "Ten'aar",
            Meanings = new List<string> { "catch", "intercept", "grab from air", "seize" },
            PartOfSpeech = "Verb",
            Pronunciation = "tehn-ahr",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'take-air' (Ten + Aar'aa). Intercept and grasp something moving through air. Pairs with Taebae'vwr."
        },
        new VocabularyEntry
        {
            Id = 237,
            PremortalWord = "Towo'vik",
            Meanings = new List<string> { "run", "sprint", "dash", "move quickly" },
            PartOfSpeech = "Verb",
            Pronunciation = "toh-woh-veek",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'move-force' (Towo + vik concept). Fast, forceful movement. Quicker than walking (Towo)."
        },
        new VocabularyEntry
        {
            Id = 238,
            PremortalWord = "Risu'vik",
            Meanings = new List<string> { "jump", "leap", "bound", "spring up" },
            PartOfSpeech = "Verb",
            Pronunciation = "ree-soo-veek",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'rise-force' (Risu + vik concept). Forceful upward or forward movement off the ground."
        },

        // NUMBERS 3-10 (added 2026-04-09 - Phase 2 expansion)

        new VocabularyEntry
        {
            Id = 239,
            PremortalWord = "Tri",
            Meanings = new List<string> { "three", "3", "triple" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "tree",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number three. Represents balance and completeness in Premortal philosophy."
        },
        new VocabularyEntry
        {
            Id = 240,
            PremortalWord = "Fov",
            Meanings = new List<string> { "four", "4", "quadruple" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "fohv",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number four. Associated with stability and foundation (four corners, four elements)."
        },
        new VocabularyEntry
        {
            Id = 241,
            PremortalWord = "Fiv",
            Meanings = new List<string> { "five", "5", "quintuple" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "feev",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number five. Represents change and transformation (five fingers, five senses)."
        },
        new VocabularyEntry
        {
            Id = 242,
            PremortalWord = "Siks",
            Meanings = new List<string> { "six", "6", "sextuple", "the sacred six" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "seeks",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number six. SACRED number in Premortal culture - represents the Six Elements that form the foundation of all existence. The most spiritually significant number.",
            CulturalNotes = "The Six Elements (Siks Elem) are central to Premortal cosmology: Le'et (Light), Kesh (Darkness), Kek'ek (Fire), Waat'aa (Water), Nuu've (Nature), and Aar'aa (Air). The Vault of Kings contains six elemental artifacts. Spiritual mastery requires understanding all six paths."
        },
        new VocabularyEntry
        {
            Id = 243,
            PremortalWord = "Lev",
            Meanings = new List<string> { "seven", "7", "septuple" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "lehv",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number seven. Comes after the sacred number six.",
            CulturalNotes = "While seven appears in counting, six (Siks) holds the sacred position in Premortal cosmology."
        },
        new VocabularyEntry
        {
            Id = 244,
            PremortalWord = "Aet",
            Meanings = new List<string> { "eight", "8", "octuple" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "ayt",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number eight. Represents infinity and cycles (eight phases of the moon, endless loop)."
        },
        new VocabularyEntry
        {
            Id = 245,
            PremortalWord = "Nien",
            Meanings = new List<string> { "nine", "9", "nonuple" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "nee-ehn",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number nine. Associated with completion approaching perfection (nine months of gestation)."
        },
        new VocabularyEntry
        {
            Id = 246,
            PremortalWord = "Den",
            Meanings = new List<string> { "ten", "10", "decade" },
            PartOfSpeech = "Number, Modifier",
            Pronunciation = "dehn",
            ThematicCategory = ThematicCategory.NumbersAndQuantities,
            UsageNotes = "The number ten. Represents wholeness and completion of a cycle."
        },

        // TEMPORAL CONNECTORS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 247,
            PremortalWord = "Prii'vek",
            Meanings = new List<string> { "before", "earlier than", "prior to", "preceding" },
            PartOfSpeech = "Preposition, Conjunction",
            Pronunciation = "pree-vehk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'first-for' (prii + Vek). Indicates temporal sequence - something happening earlier in time. Can be used as preposition or conjunction."
        },
        new VocabularyEntry
        {
            Id = 248,
            PremortalWord = "Tik'vek",
            Meanings = new List<string> { "after", "later than", "following", "subsequent to" },
            PartOfSpeech = "Preposition, Conjunction",
            Pronunciation = "teek-vehk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'finish-for' (Tik + Vek). Indicates temporal sequence - something happening later in time. Opposite of Prii'vek."
        },
        new VocabularyEntry
        {
            Id = 249,
            PremortalWord = "Key'tiem",
            Meanings = new List<string> { "when", "at what time", "during which" },
            PartOfSpeech = "Question Word, Conjunction",
            Pronunciation = "kay-tee-ehm",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'what-time' (key + Tiem'et). Used to ask about timing or to indicate simultaneity. Both interrogative and relative conjunction."
        },
        new VocabularyEntry
        {
            Id = 250,
            PremortalWord = "Tel'tiem",
            Meanings = new List<string> { "while", "during", "at the same time as", "throughout" },
            PartOfSpeech = "Conjunction, Preposition",
            Pronunciation = "tehl-tee-ehm",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'with-time' (Tel + Tiem'et). Indicates simultaneity or duration concurrent with another action."
        },
        new VocabularyEntry
        {
            Id = 251,
            PremortalWord = "Tik'en",
            Meanings = new List<string> { "then", "next", "afterwards", "at that time" },
            PartOfSpeech = "Conjunction, Modifier",
            Pronunciation = "teek-ehn",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'finish-and' (Tik + en). Sequence marker indicating the next event or logical consequence."
        },

        // TIME-SPECIFIC WORDS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 252,
            PremortalWord = "Siit",
            Meanings = new List<string> { "now", "present moment", "currently", "at this time" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "seet",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "The present moment. Distinct from Si (this/that). Root for Lue'siit (near/close in space)."
        },
        new VocabularyEntry
        {
            Id = 253,
            PremortalWord = "Tiem'tik",
            Meanings = new List<string> { "yesterday", "the previous day", "one day ago" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "tee-ehm-teek",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'time-past' (Tiem'et + Tik). The day before today."
        },
        new VocabularyEntry
        {
            Id = 254,
            PremortalWord = "Tiem'hir",
            Meanings = new List<string> { "tomorrow", "the next day", "one day hence" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "tee-ehm-heer",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'time-coming' (Tiem'et + Hir). The day after today. Opposite of Tiem'tik."
        },

        // LOGICAL CONNECTORS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 255,
            PremortalWord = "Vek'key",
            Meanings = new List<string> { "because", "for the reason that", "since", "due to" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "vehk-kay",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'for-what' (Vek + key). Indicates causation or reason. Essential for explaining and teaching."
        },
        new VocabularyEntry
        {
            Id = 256,
            PremortalWord = "Si'key",
            Meanings = new List<string> { "if", "in case", "supposing that", "conditional" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "see-kay",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'that-what' (Si + key). Introduces conditional clauses. Pairs with Tik'en (then) for if-then statements."
        },
        new VocabularyEntry
        {
            Id = 257,
            PremortalWord = "Ku",
            Meanings = new List<string> { "or", "alternatively", "either", "otherwise" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "koo",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Introduces alternatives or choices. Distinct from en (and). Used in questions and conditional statements."
        },
        new VocabularyEntry
        {
            Id = 258,
            PremortalWord = "Maa'en",
            Meanings = new List<string> { "but", "however", "yet", "although", "in contrast" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "mah-ehn",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'bad-and' (Maal + en). Introduces contrast or exception to previous statement."
        },
        new VocabularyEntry
        {
            Id = 259,
            PremortalWord = "Si'maa",
            Meanings = new List<string> { "although", "even though", "despite", "concession" },
            PartOfSpeech = "Conjunction",
            Pronunciation = "see-mah",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'that-bad' (Si + Maal). Introduces concessive clauses - acknowledging one fact while asserting another."
        },

        // QUESTION WORDS (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 260,
            PremortalWord = "Key'lue",
            Meanings = new List<string> { "where", "at what place", "in which location" },
            PartOfSpeech = "Question Word",
            Pronunciation = "kay-loo-eh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'what-located' (key + Lue). Asks about location or position."
        },
        new VocabularyEntry
        {
            Id = 261,
            PremortalWord = "Key'vek",
            Meanings = new List<string> { "why", "for what reason", "what purpose" },
            PartOfSpeech = "Question Word",
            Pronunciation = "kay-vehk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'what-for' (key + Vek). Asks about reason, purpose, or cause. Essential for teaching and learning."
        },
        new VocabularyEntry
        {
            Id = 262,
            PremortalWord = "Key'wok",
            Meanings = new List<string> { "how", "in what way", "by what means", "what method" },
            PartOfSpeech = "Question Word",
            Pronunciation = "kay-wohk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'what-do' (key + Wok). Asks about manner, method, or means of doing something."
        },
        new VocabularyEntry
        {
            Id = 263,
            PremortalWord = "Key'los",
            Meanings = new List<string> { "who", "what person", "which one" },
            PartOfSpeech = "Question Word",
            Pronunciation = "kay-lohs",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'what-person' (key + Los). Asks about identity of a person or being."
        },

        // CORE VERBS - TRANSFORMATION & MEMORY (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 264,
            PremortalWord = "Hir'nevwae",
            Meanings = new List<string> { "become", "transform into", "evolve into", "grow to be" },
            PartOfSpeech = "Verb",
            Pronunciation = "heer-nehv-wah-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'come-new' (Hir + Nevwae). Essential concept in Premortal spirituality - the journey of transformation and growth.",
            CulturalNotes = "Central to Premortal philosophy: all beings are in process of becoming. The spiritual path is about consciously choosing what you become."
        },
        new VocabularyEntry
        {
            Id = 265,
            PremortalWord = "Rue'ten",
            Meanings = new List<string> { "remember", "recall", "hold in memory", "not forget" },
            PartOfSpeech = "Verb",
            Pronunciation = "roo-eh-tehn",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'mind-take' (Rue + Ten). To hold something in mind, to recall. The act of preserving memory.",
            CulturalNotes = "Memory is sacred in Premortal culture. 'Remembering Premortal' itself is an act of spiritual recollection."
        },
        new VocabularyEntry
        {
            Id = 266,
            PremortalWord = "Rue'taebae",
            Meanings = new List<string> { "forget", "let go from memory", "cease to remember", "lose recollection" },
            PartOfSpeech = "Verb",
            Pronunciation = "roo-eh-tah-eh-bah-eh",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'mind-give' (Rue + Taebae). To release something from memory. Opposite of Rue'ten. Sometimes intentional, sometimes unintended loss."
        },
        new VocabularyEntry
        {
            Id = 267,
            PremortalWord = "Nevwae'wok",
            Meanings = new List<string> { "change", "alter", "modify", "make different" },
            PartOfSpeech = "Verb",
            Pronunciation = "nehv-wah-eh-wohk",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'new-do' (Nevwae + Wok). To make something different or new. Active transformation."
        },

        // CORE VERBS - EDUCATION & ASSISTANCE (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 268,
            PremortalWord = "Naa't'taebae",
            Meanings = new List<string> { "teach", "instruct", "impart knowledge", "show how" },
            PartOfSpeech = "Verb",
            Pronunciation = "naht-tah-eh-bah-eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'knowledge-give' (Naa't + Taebae). To give knowledge to another. Distinguished from learning (receiving knowledge).",
            CulturalNotes = "Teaching is a sacred responsibility in Premortal society. Knowledge shared multiplies rather than diminishes."
        },
        new VocabularyEntry
        {
            Id = 269,
            PremortalWord = "Naa't'ten",
            Meanings = new List<string> { "learn", "acquire knowledge", "come to know", "study" },
            PartOfSpeech = "Verb",
            Pronunciation = "naht-tehn",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Literally 'knowledge-take' (Naa't + Ten). To receive or acquire knowledge. The act of learning. Pairs with Naa't'taebae (teach)."
        },
        new VocabularyEntry
        {
            Id = 270,
            PremortalWord = "Innaar'taebae",
            Meanings = new List<string> { "help", "assist", "aid", "lend strength", "support" },
            PartOfSpeech = "Verb",
            Pronunciation = "een-ahr-tah-eh-bah-eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'strength-give' (Innaar + Taebae). To give one's strength or energy to another's effort. Essential community value.",
            CulturalNotes = "Helping others is seen as sacred duty. Strength shared creates stronger bonds and greater collective power."
        },

        // CORE VERBS - INITIATION & CONTINUATION (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 271,
            PremortalWord = "Prii'wok",
            Meanings = new List<string> { "begin", "start", "initiate", "commence", "set in motion" },
            PartOfSpeech = "Verb",
            Pronunciation = "pree-wohk",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'first-do' (prii + Wok). To start something new. The moment of beginning. Opposite of Tik (finish)."
        },

        // CORE VERBS - DISCOVERY (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 272,
            PremortalWord = "Vaer'ten",
            Meanings = new List<string> { "find", "discover", "locate", "come upon", "uncover" },
            PartOfSpeech = "Verb",
            Pronunciation = "vah-ehr-tehn",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'see-take' (Vaer + Ten). To discover something through observation. The moment of finding what was sought or hidden."
        },
        new VocabularyEntry
        {
            Id = 273,
            PremortalWord = "Vaer'taebae",
            Meanings = new List<string> { "lose", "misplace", "cease to have", "let slip away" },
            PartOfSpeech = "Verb",
            Pronunciation = "vah-ehr-tah-eh-bah-eh",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'see-give' (Vaer + Taebae). To no longer have or know location of something. Opposite of Vaer'ten (find)."
        },

        // CORE VERBS - COMMUNICATION (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 274,
            PremortalWord = "Het'key",
            Meanings = new List<string> { "ask", "question", "inquire", "request information" },
            PartOfSpeech = "Verb",
            Pronunciation = "heht-kay",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'speak-what' (Het + key). To pose a question or make inquiry. Essential for learning and dialogue."
        },
        new VocabularyEntry
        {
            Id = 275,
            PremortalWord = "Het'raast",
            Meanings = new List<string> { "answer", "respond", "reply", "give solution" },
            PartOfSpeech = "Verb",
            Pronunciation = "heht-rahst",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'speak-right' (Het + Raast). To respond with correct or helpful information. Pairs with Het'key (ask)."
        },
        new VocabularyEntry
        {
            Id = 276,
            PremortalWord = "Im'wok",
            Meanings = new List<string> { "write", "inscribe", "mark", "record in writing" },
            PartOfSpeech = "Verb",
            Pronunciation = "eem-wohk",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "Literally 'book-do' (Im'tae + Wok). To create written text. Distinguished from Vaer (read). Sacred act of preserving knowledge."
        },

        // FAMILY TERMS - SPECIFIC (added 2026-04-09)

        new VocabularyEntry
        {
            Id = 277,
            PremortalWord = "Raa'naa",
            Meanings = new List<string> { "mother", "female parent", "maternal figure" },
            PartOfSpeech = "Noun",
            Pronunciation = "rah-nah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'parent-female' (Raa'maa + Naa'ywe shortened). Specific term for female parent. More intimate than formal 'Raa'maa Naa'ywe'.",
            CulturalNotes = "Mothers hold honored place in Premortal society as life-givers and first teachers."
        },
        new VocabularyEntry
        {
            Id = 279,
            PremortalWord = "Maalaam'maa",
            Meanings = new List<string> { "son", "male child", "boy" },
            PartOfSpeech = "Noun",
            Pronunciation = "mah-lahm-mah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'child-male' (Maalaam + Maa'ywe). Specific term for male child."
        },
        new VocabularyEntry
        {
            Id = 280,
            PremortalWord = "Maalaam'naa",
            Meanings = new List<string> { "daughter", "female child", "girl" },
            PartOfSpeech = "Noun",
            Pronunciation = "mah-lahm-nah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'child-female' (Maalaam + Naa'ywe). Specific term for female child."
        },
        new VocabularyEntry
        {
            Id = 281,
            PremortalWord = "Tut'maalaam",
            Meanings = new List<string> { "sibling", "brother or sister", "one of two children" },
            PartOfSpeech = "Noun",
            Pronunciation = "toot-mah-lahm",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'two-child' (Tut + Maalaam). General term for sibling regardless of gender. Can be made specific with gender markers."
        },
        new VocabularyEntry
        {
            Id = 282,
            PremortalWord = "Tut'maa",
            Meanings = new List<string> { "brother", "male sibling" },
            PartOfSpeech = "Noun",
            Pronunciation = "toot-mah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'two-male' (Tut + Maa'ywe shortened). Male sibling, brother."
        },
        new VocabularyEntry
        {
            Id = 283,
            PremortalWord = "Tut'naa",
            Meanings = new List<string> { "sister", "female sibling" },
            PartOfSpeech = "Noun",
            Pronunciation = "toot-nah",
            ThematicCategory = ThematicCategory.PeopleAndBeings,
            UsageNotes = "Literally 'two-female' (Tut + Naa'ywe shortened). Female sibling, sister."
        },

        // COLORS (Added 2026-04-10 to reach 300 word target)
        new VocabularyEntry
        {
            Id = 284,
            PremortalWord = "Kol'kek",
            Meanings = new List<string> { "red", "red color", "fire color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-kehk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-fire' (Kol + Kek'ek). The color of fire and passion."
        },
        new VocabularyEntry
        {
            Id = 285,
            PremortalWord = "Kol'aar",
            Meanings = new List<string> { "blue", "blue color", "sky color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-ahr",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-air' (Kol + Aar'aa). The color of sky and wind."
        },
        new VocabularyEntry
        {
            Id = 286,
            PremortalWord = "Kol'ert",
            Meanings = new List<string> { "green", "green color", "earth color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-ehrt",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-earth' (Kol + Ert). The color of land and growth."
        },
        new VocabularyEntry
        {
            Id = 287,
            PremortalWord = "Kol'leet",
            Meanings = new List<string> { "yellow", "yellow color", "sun color", "golden" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-leet",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-sun' (Kol + Le'et). The color of sunlight and gold."
        },
        new VocabularyEntry
        {
            Id = 288,
            PremortalWord = "Kol'kesh",
            Meanings = new List<string> { "black", "black color", "dark color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-kesh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-dark' (Kol + Kesh). The color of darkness and shadow."
        },
        new VocabularyEntry
        {
            Id = 289,
            PremortalWord = "Kol'wite",
            Meanings = new List<string> { "white", "white color", "light color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-wee-teh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-white' (Kol + Wite). The color of light and purity."
        },
        new VocabularyEntry
        {
            Id = 290,
            PremortalWord = "Kol'wvae",
            Meanings = new List<string> { "purple", "purple color", "deep color", "royal color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-wvay",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-deep' (Kol + Wvae). The color of depth and royalty."
        },
        new VocabularyEntry
        {
            Id = 291,
            PremortalWord = "Kol'rok",
            Meanings = new List<string> { "gray", "grey", "stone color", "ash color" },
            PartOfSpeech = "Noun, Modifier",
            Pronunciation = "kohl-rohk",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'color-stone' (Kol + Rok). The color of stone and ash."
        },

        // WEATHER & SEASONS (Added 2026-04-10)
        new VocabularyEntry
        {
            Id = 292,
            PremortalWord = "Waat'krii",
            Meanings = new List<string> { "snow", "frozen water", "snowfall" },
            PartOfSpeech = "Noun, Verb",
            Pronunciation = "waht-kree",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'water-cold' (Waat'aa + Krii). As verb: to snow. Frozen precipitation."
        },
        new VocabularyEntry
        {
            Id = 293,
            PremortalWord = "Periuv'kek",
            Meanings = new List<string> { "summer", "hot season", "warm time", "fire season" },
            PartOfSpeech = "Noun",
            Pronunciation = "peh-ree-oov-kehk",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'season-fire' (Periuv + Kek'ek). The warm season of growth."
        },
        new VocabularyEntry
        {
            Id = 294,
            PremortalWord = "Periuv'krii",
            Meanings = new List<string> { "winter", "cold season", "snow time", "ice season" },
            PartOfSpeech = "Noun",
            Pronunciation = "peh-ree-oov-kree",
            ThematicCategory = ThematicCategory.NatureAndElements,
            UsageNotes = "Literally 'season-cold' (Periuv + Krii). The cold season of rest."
        },

        // TIME OF DAY (Added 2026-04-10)
        new VocabularyEntry
        {
            Id = 295,
            PremortalWord = "Leet'risu",
            Meanings = new List<string> { "dawn", "sunrise", "morning", "daybreak" },
            PartOfSpeech = "Noun",
            Pronunciation = "leet-ree-soo",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'sun-rise' (Le'et + Risu). The awakening of light."
        },
        new VocabularyEntry
        {
            Id = 296,
            PremortalWord = "Leet'tiem",
            Meanings = new List<string> { "daytime", "daylight hours", "light time" },
            PartOfSpeech = "Noun",
            Pronunciation = "leet-tee-ehm",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Literally 'sun-time' (Le'et + Tiem'et). The hours when sun illuminates."
        },

        // FOOD TYPES (Added 2026-04-10)
        new VocabularyEntry
        {
            Id = 298,
            PremortalWord = "Beriii'ert",
            Meanings = new List<string> { "vegetable", "edible plant", "green food", "earth produce" },
            PartOfSpeech = "Noun",
            Pronunciation = "beh-ree-ehrt",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "Literally 'fruit-earth' (Berrii + Ert). Vegetables and edible plants from earth."
        },
        new VocabularyEntry
        {
            Id = 299,
            PremortalWord = "Maalaam'lik",
            Meanings = new List<string> { "meat", "animal flesh", "protein food" },
            PartOfSpeech = "Noun",
            Pronunciation = "mah-lahm-leek",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "Literally 'animal-food' (Maalaam + Lik'ek). Food from animals."
        },
        new VocabularyEntry
        {
            Id = 300,
            PremortalWord = "Waat'kek",
            Meanings = new List<string> { "soup", "stew", "cooked food", "hot meal", "broth" },
            PartOfSpeech = "Noun",
            Pronunciation = "waht-kehk",
            ThematicCategory = ThematicCategory.ObjectsAndTools,
            UsageNotes = "Literally 'water-fire' (Waat'aa + Kek'ek). Food cooked with water and heat."
        },

        // PRACTICAL DAILY LIFE WORDS (Added 2026-05-05 to replace duplicates)

        new VocabularyEntry
        {
            Id = 301,
            PremortalWord = "Maal'raam",
            Meanings = new List<string> { "sick", "ill", "unhealthy", "disease", "sickness", "ailment" },
            PartOfSpeech = "Noun, Verb, Modifier",
            Pronunciation = "mahl-rahm",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "Compound: Maal 'bad' + Raam 'body'. As noun: sickness, disease. As verb: to sicken, to fall ill. As modifier: sick, ill, unhealthy.",
            ExampleSentences = new List<string>
            {
                "Mii e' maal'raam",
                "Set e' ha'et i maal'raam"
            },
            ExampleTranslations = new List<string>
            {
                "I am sick",
                "They feel sick"
            }
        },
        new VocabularyEntry
        {
            Id = 302,
            PremortalWord = "Lue'kom",
            Meanings = new List<string> { "comfortable", "at ease", "settled", "comfort", "ease" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "loo-eh-kohm",
            ThematicCategory = ThematicCategory.EmotionsAndMind,
            UsageNotes = "From Lue 'in/at' + kom 'ease'. As modifier: comfortable, at ease. As noun: comfort, ease, contentment.",
            ExampleSentences = new List<string>
            {
                "Mii e' ha'et i lue'kom lue hume",
                "Set e' wok i lue'kom"
            },
            ExampleTranslations = new List<string>
            {
                "I feel comfortable in my home",
                "They work comfortably"
            }
        },
        new VocabularyEntry
        {
            Id = 303,
            PremortalWord = "Eez",
            Meanings = new List<string> { "easy", "simple", "not difficult", "effortless" },
            PartOfSpeech = "Modifier",
            Pronunciation = "eez",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes tasks, paths, or concepts that require little effort. Opposite of hard/difficult.",
            ExampleSentences = new List<string>
            {
                "Si wok e' eez",
                "Het'kaa eez"
            },
            ExampleTranslations = new List<string>
            {
                "This work is easy",
                "An easy path"
            }
        },
        new VocabularyEntry
        {
            Id = 304,
            PremortalWord = "Sa'ef",
            Meanings = new List<string> { "safe", "protected", "secure", "safety", "security" },
            PartOfSpeech = "Modifier, Verb, Noun",
            Pronunciation = "sah-ehf",
            ThematicCategory = ThematicCategory.SocietyAndCulture,
            UsageNotes = "As modifier: safe, protected, secure. As verb: to protect, to make safe. As noun: safety, security, protection.",
            ExampleSentences = new List<string>
            {
                "Hume sa'ef",
                "Mii e' wok i sa'ef i wvae"
            },
            ExampleTranslations = new List<string>
            {
                "A safe home",
                "I work to protect you"
            }
        },
        new VocabularyEntry
        {
            Id = 305,
            PremortalWord = "Sloo",
            Meanings = new List<string> { "slow", "leisurely", "unhurried", "gradual" },
            PartOfSpeech = "Modifier, Verb",
            Pronunciation = "sloo",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes pace and tempo. As verb: to slow down, to decelerate. Opposite of quick/fast.",
            ExampleSentences = new List<string>
            {
                "Set e' het i sloo",
                "Mii e' sloo i wok"
            },
            ExampleTranslations = new List<string>
            {
                "They walk slowly",
                "I slow the work / I work slowly"
            }
        },
        new VocabularyEntry
        {
            Id = 306,
            PremortalWord = "Hev'ii",
            Meanings = new List<string> { "heavy", "weighty", "burden", "weight" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "hehv-ee",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes physical and metaphorical weight. As noun: burden, weight, heaviness. Opposite of Sil (light/small).",
            ExampleSentences = new List<string>
            {
                "Rok hev'ii",
                "Mii e' ha'et i hev'ii lue rue"
            },
            ExampleTranslations = new List<string>
            {
                "A heavy stone",
                "I feel heavy in mind (burdened)"
            }
        },
        new VocabularyEntry
        {
            Id = 307,
            PremortalWord = "Sof",
            Meanings = new List<string> { "soft", "gentle", "tender", "yielding" },
            PartOfSpeech = "Modifier",
            Pronunciation = "sohf",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes texture and character. Opposite of hard/Rok. Can describe physical objects or gentle manner.",
            ExampleSentences = new List<string>
            {
                "Waat'aa sof",
                "Set e' wok i yaamo sof"
            },
            ExampleTranslations = new List<string>
            {
                "Soft water",
                "They speak gently"
            }
        },
        new VocabularyEntry
        {
            Id = 308,
            PremortalWord = "Ool",
            Meanings = new List<string> { "old", "ancient", "aged", "elder" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "ohl",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes age of things and people. As noun: elder, ancient one. Opposite of Nevwae (new). Shows respect when referring to elders.",
            ExampleSentences = new List<string>
            {
                "Los ool",
                "Hume ool"
            },
            ExampleTranslations = new List<string>
            {
                "An old person / An elder",
                "An old home / Ancient house"
            }
        },
        new VocabularyEntry
        {
            Id = 309,
            PremortalWord = "Laad",
            Meanings = new List<string> { "loud", "noisy", "boisterous", "volume" },
            PartOfSpeech = "Modifier, Verb",
            Pronunciation = "lahd",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes volume and noise. As verb: to make loud, to amplify. Opposite of Kwiet (quiet).",
            ExampleSentences = new List<string>
            {
                "Nae laad",
                "Set e' wok i yaamo laad"
            },
            ExampleTranslations = new List<string>
            {
                "A loud sound",
                "They speak loudly"
            }
        },
        new VocabularyEntry
        {
            Id = 310,
            PremortalWord = "Kwiet",
            Meanings = new List<string> { "quiet", "silent", "still", "calm" },
            PartOfSpeech = "Modifier",
            Pronunciation = "kwee-eht",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Describes calm and silence. Opposite of Laad (loud). Can describe both absence of sound and peaceful temperament.",
            ExampleSentences = new List<string>
            {
                "Nae kwiet",
                "Set e' kwiet"
            },
            ExampleTranslations = new List<string>
            {
                "A quiet sound / Silence",
                "They are quiet"
            }
        },
        new VocabularyEntry
        {
            Id = 311,
            PremortalWord = "Bel'lue",
            Meanings = new List<string> { "beautiful", "lovely", "pleasing", "beauty" },
            PartOfSpeech = "Modifier, Noun",
            Pronunciation = "behl-loo-eh",
            ThematicCategory = ThematicCategory.QualitiesAndDescriptions,
            UsageNotes = "Aesthetic quality for describing appearance and essence. Conceptually from 'good-truth' (beauty as truth made manifest). As noun: beauty.",
            CulturalNotes = "In Premortal philosophy, true beauty reflects inner truth and harmony with Het'kaa (The Way).",
            ExampleSentences = new List<string>
            {
                "Le'et bel'lue",
                "Set e' bel'lue"
            },
            ExampleTranslations = new List<string>
            {
                "Beautiful light / The sun is beautiful",
                "They are beautiful"
            }
        }
    };

    /// <summary>
    /// Gets all vocabulary entries.
    /// Returns complete list of 300 Premortal words for minimalist compositional fluency.
    /// Expanded 2026-04-09: Added Priority 1 words (numbers, temporal/logical connectors, question words, core verbs, family terms).
    /// Expanded 2026-04-10: Added 17 high-value words (colors, weather/seasons, time of day, food types) to reach 300-word target.
    /// </summary>
    public static List<VocabularyEntry> GetAllVocabulary()
    {
        return _vocabulary.OrderBy(v => v.Id).ToList();
    }

    /// <summary>
    /// Gets vocabulary entries for a specific thematic category.
    /// </summary>
    /// <param name="category">The thematic category to filter by.</param>
    public static List<VocabularyEntry> GetVocabularyByCategory(ThematicCategory category)
    {
        return _vocabulary.Where(v => v.ThematicCategory == category).OrderBy(v => v.PremortalWord).ToList();
    }

    /// <summary>
    /// Gets vocabulary entries in alphabetical order by Premortal word.
    /// </summary>
    public static List<VocabularyEntry> GetVocabularyAlphabetical()
    {
        return _vocabulary.OrderBy(v => v.PremortalWord).ToList();
    }

    /// <summary>
    /// Gets vocabulary entries by part of speech.
    /// </summary>
    /// <param name="partOfSpeech">The part of speech to filter by (e.g., "Noun", "Verb", "Modifier").</param>
    public static List<VocabularyEntry> GetVocabularyByPartOfSpeech(string partOfSpeech)
    {
        return _vocabulary.Where(v => v.PartOfSpeech.Contains(partOfSpeech, StringComparison.OrdinalIgnoreCase))
                         .OrderBy(v => v.PremortalWord)
                         .ToList();
    }

    /// <summary>
    /// Searches vocabulary by Premortal word or English meaning.
    /// Case-insensitive partial match search.
    /// </summary>
    /// <param name="searchTerm">The term to search for.</param>
    public static List<VocabularyEntry> SearchVocabulary(string searchTerm)
    {
        var lowerSearch = searchTerm.ToLower();
        return _vocabulary.Where(v =>
            v.PremortalWord.ToLower().Contains(lowerSearch) ||
            v.Meanings.Any(m => m.ToLower().Contains(lowerSearch))
        ).OrderBy(v => v.PremortalWord).ToList();
    }

    /// <summary>
    /// Gets a specific vocabulary entry by ID.
    /// </summary>
    public static VocabularyEntry? GetVocabularyEntry(int id)
    {
        return _vocabulary.FirstOrDefault(v => v.Id == id);
    }

    /// <summary>
    /// Gets vocabulary entries for a specific lesson (if IntroducedInLesson is set).
    /// </summary>
    public static List<VocabularyEntry> GetVocabularyForLesson(int lessonId)
    {
        return _vocabulary.Where(v => v.IntroducedInLesson == lessonId).ToList();
    }
}
