using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static exercise content for lessons.
/// Exercises are carefully designed to test ONLY vocabulary and grammar taught up to that lesson.
/// </summary>
public static class ExerciseData
{
    private static readonly List<Exercise> _exercises = new()
    {
        // ===========================================
        // LESSON 1: Sounds of Premortal: Vowels
        // Vocabulary: Raast, Le'et, Mii, Los, Nuu've
        // ===========================================

        new Exercise
        {
            Id = 1,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raast",
            CorrectAnswer = "good",
            Hints = new List<string>
            {
                "Remember Spanish vowel sounds: a='ah'",
                "Pronounced 'rahst'",
                "This word describes something positive"
            },
            Variations = new List<string>(),
            Explanation = "Raast (rahst) means 'good' - one of the first words in Premortal."
        },

        new Exercise
        {
            Id = 2,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et",
            CorrectAnswer = "sun",
            Hints = new List<string>
            {
                "Notice the apostrophe - glottal stop",
                "Pronounced 'leh-eht'",
                "A celestial light source"
            },
            Variations = new List<string> { "light" },
            Explanation = "Le'et (leh-eht) means 'sun' or 'light' - an important elemental word."
        },

        new Exercise
        {
            Id = 3,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii",
            CorrectAnswer = "I",
            Hints = new List<string>
            {
                "Pronounced 'mee' (like 'see')",
                "A first-person pronoun",
                "Can also mean 'we'"
            },
            Variations = new List<string> { "we" },
            Explanation = "Mii (mee) is the first-person pronoun meaning 'I' or 'we'."
        },

        new Exercise
        {
            Id = 4,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los",
            CorrectAnswer = "person",
            Hints = new List<string>
            {
                "Pronounced 'lohs'",
                "Refers to a human being",
                "Can mean singular or plural"
            },
            Variations = new List<string> { "people", "human" },
            Explanation = "Los (lohs) means 'person', 'people', or 'human'."
        },

        new Exercise
        {
            Id = 5,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nuu've",
            CorrectAnswer = "nature",
            Hints = new List<string>
            {
                "Pronounced 'noo-veh'",
                "Related to plants and trees",
                "A natural element"
            },
            Variations = new List<string> { "tree" },
            Explanation = "Nuu've (noo-veh) means 'nature' or 'tree'."
        },

        new Exercise
        {
            Id = 6,
            LessonId = 1,
            Type = ExerciseType.Grammar,
            Prompt = "How do you pronounce the vowel 'a' in Premortal?",
            CorrectAnswer = "Like 'ah' (as in 'father')",
            GrammarOptions = new List<string>
            {
                "Like 'ah' (as in 'father')",
                "Like 'ay' (as in 'day')",
                "Like 'uh' (as in 'about')",
                "Like 'a' (as in 'cat')"
            },
            Hints = new List<string>
            {
                "Spanish-style pronunciation",
                "Think of the 'a' in 'father'",
                "Clear and consistent"
            },
            Explanation = "In Premortal, 'a' is always pronounced 'ah' as in 'father' - Spanish vowel pronunciation."
        },

        new Exercise
        {
            Id = 7,
            LessonId = 1,
            Type = ExerciseType.Grammar,
            Prompt = "How do you pronounce the vowel 'i' in Premortal?",
            CorrectAnswer = "Like 'ee' (as in 'see')",
            GrammarOptions = new List<string>
            {
                "Like 'ee' (as in 'see')",
                "Like 'ih' (as in 'sit')",
                "Like 'eye' (as in 'I')",
                "Like 'uh' (as in 'it')"
            },
            Hints = new List<string>
            {
                "Spanish-style pronunciation",
                "Think of the 'ee' sound",
                "Like 'Mii' (I)"
            },
            Explanation = "In Premortal, 'i' is always pronounced 'ee' as in 'see'."
        },

        new Exercise
        {
            Id = 8,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: good",
            CorrectAnswer = "Raast",
            Hints = new List<string>
            {
                "Use phonetic spelling",
                "Starts with 'R'",
                "Ends with 'st'"
            },
            Variations = new List<string>(),
            Explanation = "Good = Raast (rahst)"
        },

        new Exercise
        {
            Id = 9,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: sun",
            CorrectAnswer = "Le'et",
            Hints = new List<string>
            {
                "Includes an apostrophe (glottal stop)",
                "Two syllables: leh-eht",
                "An elemental word for light"
            },
            Variations = new List<string>(),
            Explanation = "Sun = Le'et (leh-eht)"
        },

        new Exercise
        {
            Id = 10,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I",
            CorrectAnswer = "Mii",
            Hints = new List<string>
            {
                "First-person pronoun",
                "Pronounced like 'me' but longer",
                "Double 'i' makes the 'ee' sound"
            },
            Variations = new List<string>(),
            Explanation = "I = Mii (mee)"
        },

        // ===========================================
        // LESSON 2: Consonants and Glottal Stops
        // Cumulative Vocab: Raast, Le'et, Mii, Los, Nuu've + ha'et, Aar'aa, Kek'ek, Waat'aa, e', i
        // ===========================================

        new Exercise
        {
            Id = 11,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: ha'et",
            CorrectAnswer = "feel",
            Hints = new List<string>
            {
                "Notice the apostrophe - glottal stop",
                "Pronounced 'hah-eht'",
                "Related to emotions"
            },
            Variations = new List<string> { "heart", "emotion" },
            Explanation = "ha'et (hah-eht) means 'feel', 'heart', or 'emotion'."
        },

        new Exercise
        {
            Id = 12,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Aar'aa",
            CorrectAnswer = "air",
            Hints = new List<string>
            {
                "Pronounced 'ahr-ah'",
                "An elemental word",
                "What we breathe"
            },
            Variations = new List<string> { "wind" },
            Explanation = "Aar'aa (ahr-ah) means 'air' or 'wind'."
        },

        new Exercise
        {
            Id = 13,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek",
            CorrectAnswer = "fire",
            Hints = new List<string>
            {
                "Notice the glottal stop",
                "Pronounced 'kek-ek'",
                "A hot elemental force"
            },
            Variations = new List<string>(),
            Explanation = "Kek'ek (kek-ek) means 'fire'."
        },

        new Exercise
        {
            Id = 14,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa",
            CorrectAnswer = "water",
            Hints = new List<string>
            {
                "Pronounced 'waht-ah'",
                "An elemental word",
                "Essential for life"
            },
            Variations = new List<string>(),
            Explanation = "Waat'aa (waht-ah) means 'water'."
        },

        new Exercise
        {
            Id = 15,
            LessonId = 2,
            Type = ExerciseType.Grammar,
            Prompt = "What does the apostrophe (') represent in Premortal?",
            CorrectAnswer = "A glottal stop (brief pause in the throat)",
            GrammarOptions = new List<string>
            {
                "A glottal stop (brief pause in the throat)",
                "A silent letter that's not pronounced",
                "An emphasis marker (stress the syllable)",
                "A contraction (two words combined)"
            },
            Hints = new List<string>
            {
                "A brief pause in the throat",
                "Marks emphasis or separation",
                "The special sound of Premortal"
            },
            Explanation = "The apostrophe represents a glottal stop - a brief pause or closure in the throat."
        },

        new Exercise
        {
            Id = 16,
            LessonId = 2,
            Type = ExerciseType.Grammar,
            Prompt = "What is 'e'' in Premortal grammar?",
            CorrectAnswer = "A grammar particle",
            GrammarOptions = new List<string>
            {
                "A grammar particle",
                "A verb",
                "A noun",
                "An adjective"
            },
            Hints = new List<string>
            {
                "Not a word with full meaning",
                "Separates parts of speech",
                "Learned in this lesson about grammar particles"
            },
            Explanation = "e' (eh) is a grammar particle that separates the subject from the verb."
        },

        new Exercise
        {
            Id = 17,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: fire",
            CorrectAnswer = "Kek'ek",
            Hints = new List<string>
            {
                "Includes a glottal stop",
                "Pronounced 'kek-ek'",
                "Repeating syllable"
            },
            Variations = new List<string>(),
            Explanation = "Fire = Kek'ek (kek-ek)"
        },

        new Exercise
        {
            Id = 18,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: water",
            CorrectAnswer = "Waat'aa",
            Hints = new List<string>
            {
                "Includes a glottal stop",
                "Pronounced 'waht-ah'",
                "An elemental word"
            },
            Variations = new List<string>(),
            Explanation = "Water = Waat'aa (waht-ah)"
        },

        new Exercise
        {
            Id = 19,
            LessonId = 2,
            Type = ExerciseType.Grammar,
            Prompt = "Which of these words contains a glottal stop?",
            CorrectAnswer = "Le'et",
            GrammarOptions = new List<string>
            {
                "Le'et",
                "Mii",
                "Raast",
                "Set"
            },
            Hints = new List<string>
            {
                "Look for the apostrophe",
                "The apostrophe marks the glottal stop",
                "Sun/light"
            },
            Explanation = "Le'et contains a glottal stop, marked by the apostrophe. Note: ha'et and kek'ek also have glottal stops!"
        },

        new Exercise
        {
            Id = 20,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: air",
            CorrectAnswer = "Aar'aa",
            Hints = new List<string>
            {
                "Includes a glottal stop",
                "Pronounced 'ahr-ah'",
                "What we breathe"
            },
            Variations = new List<string>(),
            Explanation = "Air = Aar'aa (ahr-ah)"
        },

        // ===========================================
        // LESSON 3: The Phonetic Nature of Premortal
        // Cumulative Vocab: Previous + Wok, Het
        // ===========================================

        new Exercise
        {
            Id = 21,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wok",
            CorrectAnswer = "work",
            Hints = new List<string>
            {
                "Pronounced 'wohk'",
                "An action verb",
                "What you do to create or accomplish"
            },
            Variations = new List<string> { "do", "make" },
            Explanation = "Wok (wohk) means 'work', 'do', or 'make'."
        },

        new Exercise
        {
            Id = 22,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het",
            CorrectAnswer = "speak",
            Hints = new List<string>
            {
                "Pronounced 'heht'",
                "Related to language",
                "Also used as a greeting"
            },
            Variations = new List<string> { "language", "hello" },
            Explanation = "Het (heht) means 'speak' or 'language'. It's also used as 'Hello!'"
        },

        new Exercise
        {
            Id = 23,
            LessonId = 3,
            Type = ExerciseType.Grammar,
            Prompt = "What is special about Premortal pronunciation?",
            CorrectAnswer = "It's 100% phonetic (every letter pronounced as written)",
            GrammarOptions = new List<string>
            {
                "It's 100% phonetic (every letter pronounced as written)",
                "It uses tonal inflections like Chinese",
                "Silent letters are common",
                "Spelling and pronunciation are unrelated"
            },
            Hints = new List<string>
            {
                "What you see is what you say",
                "No irregular pronunciations",
                "Every letter is pronounced"
            },
            Explanation = "Premortal is 100% phonetic - every letter is pronounced exactly as written."
        },

        new Exercise
        {
            Id = 24,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: work",
            CorrectAnswer = "Wok",
            Hints = new List<string>
            {
                "Phonetically spelled",
                "Pronounced 'wohk'",
                "An action verb"
            },
            Variations = new List<string>(),
            Explanation = "Work = Wok (wohk)"
        },

        new Exercise
        {
            Id = 25,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: speak",
            CorrectAnswer = "Het",
            Hints = new List<string>
            {
                "Phonetically spelled",
                "Pronounced 'heht'",
                "Related to language"
            },
            Variations = new List<string>(),
            Explanation = "Speak = Het (heht)"
        },

        new Exercise
        {
            Id = 26,
            LessonId = 3,
            Type = ExerciseType.Grammar,
            Prompt = "How is 'Raast' pronounced?",
            CorrectAnswer = "rahst",
            GrammarOptions = new List<string>
            {
                "rahst",
                "rayst",
                "rast",
                "rawst"
            },
            Hints = new List<string>
            {
                "Use Spanish vowel sounds",
                "a = 'ah'",
                "Every letter is pronounced"
            },
            Explanation = "Raast is pronounced 'rahst' - phonetically, exactly as written."
        },

        new Exercise
        {
            Id = 27,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii",
            CorrectAnswer = "I",
            Hints = new List<string>
            {
                "First-person pronoun",
                "Pronounced 'mee'",
                "Phonetically consistent"
            },
            Variations = new List<string> { "we" },
            Explanation = "Mii (mee) means 'I' or 'we'."
        },

        new Exercise
        {
            Id = 28,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los raast",
            CorrectAnswer = "good person",
            Hints = new List<string>
            {
                "Los = person",
                "Raast = good",
                "Modifiers follow nouns"
            },
            Variations = new List<string> { "good people" },
            Explanation = "Los raast = good person (modifier follows noun)"
        },

        new Exercise
        {
            Id = 29,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Are there silent letters in Premortal?",
            CorrectAnswer = "no",
            Hints = new List<string>
            {
                "Every letter is pronounced",
                "100% phonetic",
                "What you see is what you say"
            },
            Variations = new List<string> { "No" },
            Explanation = "There are no silent letters in Premortal - every letter is always pronounced."
        },

        new Exercise
        {
            Id = 30,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: person",
            CorrectAnswer = "Los",
            Hints = new List<string>
            {
                "Phonetically spelled",
                "Pronounced 'lohs'",
                "Refers to a human"
            },
            Variations = new List<string>(),
            Explanation = "Person = Los (lohs)"
        },

        // ===========================================
        // LESSON 4: Basic Sentence Structure: Subject-Verb-Object
        // Cumulative Vocab: Previous + Set, Wvae
        // ===========================================

        new Exercise
        {
            Id = 31,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set",
            CorrectAnswer = "he",
            Hints = new List<string>
            {
                "Pronounced 'seht'",
                "Third-person pronoun",
                "Gender-neutral"
            },
            Variations = new List<string> { "she", "they", "it" },
            Explanation = "Set (seht) means 'he', 'she', 'they', or 'it' - a third-person pronoun."
        },

        new Exercise
        {
            Id = 32,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae",
            CorrectAnswer = "you",
            Hints = new List<string>
            {
                "Pronounced 'wvah-eh'",
                "Second-person pronoun",
                "Singular or plural"
            },
            Variations = new List<string> { "your" },
            Explanation = "Wvae (wvah-eh) means 'you' or 'your'."
        },

        new Exercise
        {
            Id = 33,
            LessonId = 4,
            Type = ExerciseType.Grammar,
            Prompt = "What is the word order in Premortal sentences?",
            CorrectAnswer = "Subject-Verb-Object (SVO)",
            GrammarOptions = new List<string>
            {
                "Subject-Verb-Object (SVO)",
                "Subject-Object-Verb (SOV)",
                "Verb-Subject-Object (VSO)",
                "Object-Verb-Subject (OVS)"
            },
            Hints = new List<string>
            {
                "Similar to English word order",
                "Who does what to what?",
                "Actor, action, recipient"
            },
            Explanation = "Premortal follows Subject-Verb-Object (SVO) word order, like English."
        },

        new Exercise
        {
            Id = 34,
            LessonId = 4,
            Type = ExerciseType.Grammar,
            Prompt = "Where do modifiers go in Premortal?",
            CorrectAnswer = "After the noun",
            GrammarOptions = new List<string>
            {
                "After the noun",
                "Before the noun",
                "Either before or after",
                "There are no modifiers"
            },
            Hints = new List<string>
            {
                "Not before like in English",
                "Modifiers follow what they describe",
                "Los raast = person good"
            },
            Variations = new List<string>(),
            Explanation = "Modifiers always follow the noun they describe in Premortal."
        },

        new Exercise
        {
            Id = 35,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los raast",
            CorrectAnswer = "good person",
            Hints = new List<string>
            {
                "Los = person",
                "Raast = good",
                "Modifier follows noun"
            },
            Variations = new List<string> { "good people" },
            Explanation = "Los raast = good person (modifier 'raast' follows noun 'Los')"
        },

        new Exercise
        {
            Id = 36,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: good person",
            CorrectAnswer = "Los raast",
            Hints = new List<string>
            {
                "Person first, then good",
                "Modifiers follow nouns",
                "Not 'raast Los'"
            },
            Variations = new List<string>(),
            Explanation = "Good person = Los raast (noun first, then modifier)"
        },

        new Exercise
        {
            Id = 37,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: you",
            CorrectAnswer = "Wvae",
            Hints = new List<string>
            {
                "Second-person pronoun",
                "Pronounced 'wvah-eh'",
                "Unusual spelling"
            },
            Variations = new List<string>(),
            Explanation = "You = Wvae (wvah-eh)"
        },

        new Exercise
        {
            Id = 38,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: they",
            CorrectAnswer = "Set",
            Hints = new List<string>
            {
                "Third-person pronoun",
                "Pronounced 'seht'",
                "Gender-neutral"
            },
            Variations = new List<string>(),
            Explanation = "They = Set (seht)"
        },

        new Exercise
        {
            Id = 39,
            LessonId = 4,
            Type = ExerciseType.Grammar,
            Prompt = "Which is correct in Premortal?",
            CorrectAnswer = "Los raast",
            GrammarOptions = new List<string>
            {
                "Los raast",
                "Raast los"
            },
            Hints = new List<string>
            {
                "Modifiers follow nouns",
                "Person good, not good person",
                "Remember the word order rule"
            },
            Variations = new List<string>(),
            Explanation = "Los raast is correct because modifiers follow nouns in Premortal."
        },

        new Exercise
        {
            Id = 40,
            LessonId = 4,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nuu've raast",
            CorrectAnswer = "good nature",
            Hints = new List<string>
            {
                "Nuu've = nature/tree",
                "Raast = good",
                "Modifier follows noun"
            },
            Variations = new List<string> { "healthy tree", "good tree" },
            Explanation = "Nuu've raast = good nature or healthy tree"
        },

        // ===========================================
        // LESSON 5: Grammar Particles: e' and i
        // Cumulative Vocab: Previous + Yaamo
        // ===========================================

        new Exercise
        {
            Id = 41,
            LessonId = 5,
            Type = ExerciseType.Grammar,
            Prompt = "What does the particle 'e'' do?",
            CorrectAnswer = "Separates the subject from the verb",
            GrammarOptions = new List<string>
            {
                "Separates the subject from the verb",
                "Introduces the direct object",
                "Marks possession",
                "Connects two nouns"
            },
            Hints = new List<string>
            {
                "Comes after the subject",
                "Before the verb",
                "A bridge between who and what they do"
            },
            Explanation = "The particle e' separates the subject from the verb in Premortal sentences."
        },

        new Exercise
        {
            Id = 42,
            LessonId = 5,
            Type = ExerciseType.Grammar,
            Prompt = "What does the particle 'i' do?",
            CorrectAnswer = "Introduces the direct object",
            GrammarOptions = new List<string>
            {
                "Introduces the direct object",
                "Separates the subject from the verb",
                "Shows the location",
                "Indicates the past tense"
            },
            Hints = new List<string>
            {
                "Comes before the object",
                "Marks what receives the action",
                "Shows the direct object"
            },
            Explanation = "The particle i introduces the direct object in Premortal sentences."
        },

        new Exercise
        {
            Id = 43,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Yaamo",
            CorrectAnswer = "word",
            Hints = new List<string>
            {
                "Pronounced 'yah-moh'",
                "Related to language",
                "Can also mean name"
            },
            Variations = new List<string> { "name" },
            Explanation = "Yaamo (yah-moh) means 'word' or 'name'."
        },

        new Exercise
        {
            Id = 44,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok",
            CorrectAnswer = "I work",
            Hints = new List<string>
            {
                "Mii = I",
                "e' = separator",
                "wok = work"
            },
            Variations = new List<string>(),
            Explanation = "Mii e' wok = I work (subject + separator + verb)"
        },

        new Exercise
        {
            Id = 45,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' het",
            CorrectAnswer = "I speak",
            Hints = new List<string>
            {
                "Mii = I",
                "e' = separator",
                "het = speak"
            },
            Variations = new List<string>(),
            Explanation = "Mii e' het = I speak"
        },

        new Exercise
        {
            Id = 46,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I work",
            CorrectAnswer = "Mii e' wok",
            Hints = new List<string>
            {
                "Subject + e' + verb",
                "Mii = I",
                "Don't forget the e' particle"
            },
            Variations = new List<string>(),
            Explanation = "I work = Mii e' wok"
        },

        new Exercise
        {
            Id = 47,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: word",
            CorrectAnswer = "Yaamo",
            Hints = new List<string>
            {
                "Pronounced 'yah-moh'",
                "Related to language",
                "Can also mean name"
            },
            Variations = new List<string>(),
            Explanation = "Word = Yaamo (yah-moh)"
        },

        new Exercise
        {
            Id = 48,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Fill in the blank: Mii ___ wok i yaamo",
            CorrectAnswer = "e'",
            Hints = new List<string>
            {
                "This particle separates subject from verb",
                "Comes after Mii (I)",
                "Pronounced 'eh'"
            },
            Variations = new List<string>(),
            Explanation = "The correct particle is e' which separates the subject from the verb."
        },

        new Exercise
        {
            Id = 49,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' wok",
            CorrectAnswer = "They work",
            Hints = new List<string>
            {
                "Set = they/he/she",
                "e' = separator",
                "wok = work"
            },
            Variations = new List<string> { "He works", "She works" },
            Explanation = "Set e' wok = They work (or He/She works)"
        },

        new Exercise
        {
            Id = 50,
            LessonId = 5,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They speak",
            CorrectAnswer = "Set e' het",
            Hints = new List<string>
            {
                "Set = they",
                "Use e' particle",
                "het = speak"
            },
            Variations = new List<string>(),
            Explanation = "They speak = Set e' het"
        },

        // ===========================================
        // LESSON 6: Pronouns: I, You, and They
        // Grammar review lesson - using previously learned vocabulary
        // ===========================================

        new Exercise
        {
            Id = 51,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Do Premortal pronouns change form?",
            CorrectAnswer = "no",
            Hints = new List<string>
            {
                "They stay the same",
                "Context determines meaning",
                "Fixed pronouns"
            },
            Variations = new List<string> { "No" },
            Explanation = "Premortal pronouns are fixed and do not change form - context determines exact meaning."
        },

        new Exercise
        {
            Id = 52,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii",
            CorrectAnswer = "I",
            Hints = new List<string>
            {
                "First-person pronoun",
                "Can be singular or plural",
                "Pronounced 'mee'"
            },
            Variations = new List<string> { "we", "my", "our" },
            Explanation = "Mii can mean 'I', 'we', 'my', or 'our' depending on context."
        },

        new Exercise
        {
            Id = 53,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set",
            CorrectAnswer = "he",
            Hints = new List<string>
            {
                "Third-person pronoun",
                "Gender-neutral",
                "Pronounced 'seht'"
            },
            Variations = new List<string> { "she", "they", "it", "their" },
            Explanation = "Set can mean 'he', 'she', 'they', 'it', or 'their' depending on context."
        },

        new Exercise
        {
            Id = 54,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae",
            CorrectAnswer = "you",
            Hints = new List<string>
            {
                "Second-person pronoun",
                "Singular or plural",
                "Pronounced 'wvah-eh'"
            },
            Variations = new List<string> { "your" },
            Explanation = "Wvae can mean 'you' or 'your' depending on context."
        },

        new Exercise
        {
            Id = 55,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: we",
            CorrectAnswer = "Mii",
            Hints = new List<string>
            {
                "Same as 'I'",
                "First-person pronoun",
                "Context determines singular vs plural"
            },
            Variations = new List<string>(),
            Explanation = "We = Mii (same pronoun as 'I')"
        },

        new Exercise
        {
            Id = 56,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Los raast",
            CorrectAnswer = "You are a good person",
            Hints = new List<string>
            {
                "Wvae = you",
                "Los raast = good person",
                "e' separates subject from verb"
            },
            Variations = new List<string> { "You are good person", "You are good people", "You are a good people" },
            Explanation = "Wvae e' Los raast = You are a good person"
        },

        new Exercise
        {
            Id = 57,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: he speaks",
            CorrectAnswer = "Set e' het",
            Hints = new List<string>
            {
                "Set = he/she/they",
                "Use e' particle",
                "het = speak"
            },
            Variations = new List<string>(),
            Explanation = "He speaks = Set e' het"
        },

        new Exercise
        {
            Id = 58,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok",
            CorrectAnswer = "I work",
            Hints = new List<string>
            {
                "Mii = I",
                "wok = work",
                "Simple sentence"
            },
            Variations = new List<string> { "We work" },
            Explanation = "Mii e' wok = I work (or We work)"
        },

        new Exercise
        {
            Id = 59,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Which pronoun is second-person?",
            CorrectAnswer = "Wvae",
            Hints = new List<string>
            {
                "Means 'you'",
                "Pronounced 'wvah-eh'",
                "Used when addressing someone"
            },
            Variations = new List<string>(),
            Explanation = "Wvae is the second-person pronoun meaning 'you'."
        },

        new Exercise
        {
            Id = 60,
            LessonId = 6,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: you work",
            CorrectAnswer = "Wvae e' wok",
            Hints = new List<string>
            {
                "Wvae = you",
                "Use e' particle",
                "wok = work"
            },
            Variations = new List<string>(),
            Explanation = "You work = Wvae e' wok"
        },

        // ===========================================
        // LESSON 7: Essential Vocabulary: People and Actions
        // Cumulative Vocab: Previous + Maal, ha'et (already learned), Kiki
        // ===========================================

        new Exercise
        {
            Id = 61,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maal",
            CorrectAnswer = "bad",
            Hints = new List<string>
            {
                "Pronounced 'mahl'",
                "Opposite of raast",
                "Negative quality"
            },
            Variations = new List<string> { "negative", "sad" },
            Explanation = "Maal (mahl) means 'bad', 'negative', or 'sad'."
        },

        new Exercise
        {
            Id = 62,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kiki",
            CorrectAnswer = "love",
            Hints = new List<string>
            {
                "Pronounced 'kee-kee'",
                "A positive emotion",
                "Affection"
            },
            Variations = new List<string> { "affection" },
            Explanation = "Kiki (kee-kee) means 'love' or 'affection'."
        },

        new Exercise
        {
            Id = 63,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los maal",
            CorrectAnswer = "bad person",
            Hints = new List<string>
            {
                "Los = person",
                "Maal = bad",
                "Modifier follows noun"
            },
            Variations = new List<string> { "bad people" },
            Explanation = "Los maal = bad person"
        },

        new Exercise
        {
            Id = 64,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: bad",
            CorrectAnswer = "Maal",
            Hints = new List<string>
            {
                "Opposite of raast",
                "Pronounced 'mahl'",
                "Negative quality"
            },
            Variations = new List<string>(),
            Explanation = "Bad = Maal (mahl)"
        },

        new Exercise
        {
            Id = 65,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: love",
            CorrectAnswer = "Kiki",
            Hints = new List<string>
            {
                "Pronounced 'kee-kee'",
                "Repeating syllable",
                "A positive emotion"
            },
            Variations = new List<string>(),
            Explanation = "Love = Kiki (kee-kee)"
        },

        new Exercise
        {
            Id = 66,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i kiki",
            CorrectAnswer = "I feel love",
            Hints = new List<string>
            {
                "Mii = I",
                "ha'et = feel",
                "kiki = love"
            },
            Variations = new List<string>(),
            Explanation = "Mii e' ha'et i kiki = I feel love"
        },

        new Exercise
        {
            Id = 67,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Het!' mean as a greeting?",
            CorrectAnswer = "Hello",
            Hints = new List<string>
            {
                "Common greeting",
                "Related to speaking",
                "One word"
            },
            Variations = new List<string> { "Hello!", "Hey!" },
            Explanation = "Het! is used as 'Hello!' - a common greeting in Premortal."
        },

        new Exercise
        {
            Id = 68,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I feel sad",
            CorrectAnswer = "Mii e' ha'et i maal",
            Hints = new List<string>
            {
                "Mii = I",
                "ha'et = feel",
                "maal = sad/bad"
            },
            Variations = new List<string>(),
            Explanation = "I feel sad = Mii e' ha'et i maal"
        },

        new Exercise
        {
            Id = 69,
            LessonId = 7,
            Type = ExerciseType.Grammar,
            Prompt = "Which word means both 'word' and 'name'?",
            CorrectAnswer = "Yaamo",
            GrammarOptions = new List<string>
            {
                "Yaamo",
                "Het",
                "Wok",
                "Los"
            },
            Hints = new List<string>
            {
                "Used for spoken words and personal names",
                "Pronounced 'yah-moh'",
                "Essential vocabulary word from this lesson"
            },
            Variations = new List<string>(),
            Explanation = "Yaamo means both 'word' and 'name' - it's used for both spoken words and personal names."
        },

        new Exercise
        {
            Id = 70,
            LessonId = 7,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Los raast",
            CorrectAnswer = "You are a good person",
            Hints = new List<string>
            {
                "Wvae = you",
                "Los raast = good person",
                "Simple sentence structure"
            },
            Variations = new List<string> { "You are good person", "You are good people", "You are a good people" },
            Explanation = "Wvae e' Los raast = You are a good person"
        },

        // ===========================================
        // LESSON 8: Building Your First Sentences
        // Review lesson using all previous vocabulary
        // ===========================================

        new Exercise
        {
            Id = 71,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het!",
            CorrectAnswer = "Hello",
            Hints = new List<string>
            {
                "Common greeting",
                "One word",
                "Means 'speak' as a verb"
            },
            Variations = new List<string> { "Hello!", "Hey!" },
            Explanation = "Het! = Hello!"
        },

        new Exercise
        {
            Id = 72,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' ha'et i raast?",
            CorrectAnswer = "Are you feeling good?",
            Hints = new List<string>
            {
                "Wvae = you",
                "ha'et = feel",
                "raast = good"
            },
            Variations = new List<string> { "Do you feel good?", "How are you?", "Are you feeling good", "Do you feel good", "How are you" },
            Explanation = "Wvae e' ha'et i raast? = Are you feeling good? (How are you?)"
        },

        new Exercise
        {
            Id = 73,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Hello",
            CorrectAnswer = "Het",
            Hints = new List<string>
            {
                "Also means 'speak'",
                "One word",
                "Common greeting"
            },
            Variations = new List<string> { "Het!" },
            Explanation = "Hello = Het (or Het!)"
        },

        new Exercise
        {
            Id = 74,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I work",
            CorrectAnswer = "Mii e' wok",
            Hints = new List<string>
            {
                "Mii = I",
                "Use e' particle",
                "wok = work"
            },
            Variations = new List<string>(),
            Explanation = "I work = Mii e' wok"
        },

        new Exercise
        {
            Id = 75,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok i yaamo",
            CorrectAnswer = "I make words",
            Hints = new List<string>
            {
                "Mii = I",
                "wok = work/make",
                "yaamo = words"
            },
            Variations = new List<string> { "I work words", "I speak", "I speak words" },
            Explanation = "Mii e' wok i yaamo = I make words (idiomatically: I speak)"
        },

        new Exercise
        {
            Id = 76,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: You are a good person",
            CorrectAnswer = "Wvae e' Los raast",
            Hints = new List<string>
            {
                "Wvae = you",
                "Los raast = good person",
                "Use e' particle"
            },
            Variations = new List<string>(),
            Explanation = "You are a good person = Wvae e' Los raast"
        },

        new Exercise
        {
            Id = 77,
            LessonId = 8,
            Type = ExerciseType.SentenceConstruction,
            Prompt = "Build: I speak",
            CorrectAnswer = "Mii e' het",
            Hints = new List<string>
            {
                "Subject + e' + verb",
                "Mii = I",
                "het = speak"
            },
            Variations = new List<string>(),
            Explanation = "I speak = Mii e' het (subject + separator + verb)"
        },

        new Exercise
        {
            Id = 78,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Los raast",
            CorrectAnswer = "You are a good person",
            Hints = new List<string>
            {
                "Wvae = you",
                "Los = person",
                "raast = good"
            },
            Variations = new List<string> { "You are good person", "You are good people", "You are a good people" },
            Explanation = "Wvae e' Los raast = You are a good person"
        },

        new Exercise
        {
            Id = 79,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They speak",
            CorrectAnswer = "Set e' het",
            Hints = new List<string>
            {
                "Set = they",
                "Use e' particle",
                "het = speak"
            },
            Variations = new List<string>(),
            Explanation = "They speak = Set e' het"
        },

        new Exercise
        {
            Id = 80,
            LessonId = 8,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' het i yaamo mii Matthew",
            CorrectAnswer = "I speak my name: Matthew",
            Hints = new List<string>
            {
                "Mii = I/my",
                "het = speak",
                "yaamo = name/word"
            },
            Variations = new List<string> { "I speak my name Matthew", "my name is Matthew", "My name is Matthew", "I say my name is Matthew" },
            Explanation = "Mii e' het i yaamo mii Matthew = I speak my name: Matthew (a way to introduce yourself)"
        },

        // ===========================================
        // LESSON 9: Asking Questions with 'key'
        // Cumulative Vocab: Previous + key, hu'aak
        // ===========================================

        new Exercise
        {
            Id = 81,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: key",
            CorrectAnswer = "what",
            Hints = new List<string>
            {
                "Pronounced 'kay'",
                "Question word",
                "Used to ask for information"
            },
            Variations = new List<string> { "which" },
            Explanation = "key (kay) means 'what' or 'which'."
        },

        new Exercise
        {
            Id = 82,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: hu'aak",
            CorrectAnswer = "tool",
            Hints = new List<string>
            {
                "Pronounced 'hoo-ahk'",
                "An implement or instrument",
                "Used for work"
            },
            Variations = new List<string>(),
            Explanation = "hu'aak (hoo-ahk) means 'tool'."
        },

        new Exercise
        {
            Id = 83,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key wok e' set?",
            CorrectAnswer = "What does he do?",
            Hints = new List<string>
            {
                "key = what",
                "wok = work/do",
                "set = he/she/they"
            },
            Variations = new List<string> { "What does she do?", "What do they do?", "What work do they do?", "What work does he do?", "What work does she do?", "What does he do", "What does she do", "What do they do", "What work do they do", "What work does he do", "What work does she do" },
            Explanation = "Key wok e' set? = What does he/she/they do?"
        },

        new Exercise
        {
            Id = 84,
            LessonId = 9,
            Type = ExerciseType.Grammar,
            Prompt = "How do you form yes/no questions in Premortal?",
            CorrectAnswer = "Using tone and context (no special words needed)",
            GrammarOptions = new List<string>
            {
                "Using tone and context (no special words needed)",
                "Add the word 'key' at the beginning",
                "Reverse the word order in the sentence",
                "Add a special question particle at the end"
            },
            Hints = new List<string>
            {
                "Don't use 'key'",
                "Use intonation",
                "Context matters"
            },
            Explanation = "Yes/no questions don't require 'key' - use rising intonation or context instead."
        },

        new Exercise
        {
            Id = 85,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: what",
            CorrectAnswer = "key",
            Hints = new List<string>
            {
                "Question word",
                "Pronounced 'kay'",
                "Used to ask for information"
            },
            Variations = new List<string>(),
            Explanation = "What = key (kay)"
        },

        new Exercise
        {
            Id = 86,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: tool",
            CorrectAnswer = "hu'aak",
            Hints = new List<string>
            {
                "Includes glottal stop",
                "Pronounced 'hoo-ahk'",
                "Used for work"
            },
            Variations = new List<string>(),
            Explanation = "Tool = hu'aak (hoo-ahk)"
        },

        new Exercise
        {
            Id = 87,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key yaamo e' Los?",
            CorrectAnswer = "What is the person's name?",
            Hints = new List<string>
            {
                "key = what",
                "yaamo = name",
                "Los = person"
            },
            Variations = new List<string> { "What is the name of the person?", "what is the persons name?", "What is the persons name?", "what is their name?", "What is their name?", "What is the person's name", "What is the name of the person", "what is the persons name", "What is the persons name", "what is their name", "What is their name" },
            Explanation = "Key yaamo e' Los? = What is the person's name?"
        },

        new Exercise
        {
            Id = 88,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: What do you do?",
            CorrectAnswer = "Key wok e' wvae?",
            Hints = new List<string>
            {
                "key = what",
                "wok = work/do",
                "wvae = you"
            },
            Variations = new List<string> { "Key wok e' wvae" },
            Explanation = "What do you do? = Key wok e' wvae?"
        },

        new Exercise
        {
            Id = 89,
            LessonId = 9,
            Type = ExerciseType.Grammar,
            Prompt = "Where can 'key' appear in a question?",
            CorrectAnswer = "At the start or within the sentence",
            GrammarOptions = new List<string>
            {
                "At the start or within the sentence",
                "Only at the very beginning",
                "Only at the very end",
                "Always immediately before the verb"
            },
            Hints = new List<string>
            {
                "Flexible position",
                "Can be first word",
                "Can be in relevant position"
            },
            Explanation = "'key' can appear at the start of the sentence or in the relevant position within the sentence."
        },

        new Exercise
        {
            Id = 90,
            LessonId = 9,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' ha'et i raast?",
            CorrectAnswer = "Are you feeling good?",
            Hints = new List<string>
            {
                "Yes/no question",
                "No 'key' needed",
                "Wvae = you, ha'et = feel"
            },
            Variations = new List<string> { "Do you feel good?", "How are you?", "Are you feeling good", "Do you feel good", "How are you" },
            Explanation = "Wvae e' ha'et i raast? = Are you feeling good? (yes/no question without 'key')"
        },

        // ===========================================
        // LESSON 10: Negation with 'Naa'
        // Cumulative Vocab: Previous + Naa
        // ===========================================

        new Exercise
        {
            Id = 91,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa",
            CorrectAnswer = "no",
            Hints = new List<string>
            {
                "Pronounced 'nah'",
                "Negation word",
                "Can be standalone or in sentence"
            },
            Variations = new List<string> { "not" },
            Explanation = "Naa (nah) means 'no' or 'not'."
        },

        new Exercise
        {
            Id = 92,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii naa wok",
            CorrectAnswer = "I am not working",
            Hints = new List<string>
            {
                "Mii = I",
                "Naa = not",
                "wok = work"
            },
            Variations = new List<string> { "I do not work", "I don't work" },
            Explanation = "Mii naa wok = I am not working (Naa negates the verb)"
        },

        new Exercise
        {
            Id = 93,
            LessonId = 10,
            Type = ExerciseType.Grammar,
            Prompt = "Where does 'Naa' go in a sentence?",
            CorrectAnswer = "Before the word being negated",
            GrammarOptions = new List<string>
            {
                "Before the word being negated",
                "After the word being negated",
                "At the beginning of the sentence",
                "At the end of the sentence"
            },
            Hints = new List<string>
            {
                "Before verb or adjective",
                "Precedes what it negates",
                "Direct negation"
            },
            Variations = new List<string>(),
            Explanation = "'Naa' typically appears BEFORE the verb or adjective being negated."
        },

        new Exercise
        {
            Id = 94,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: no",
            CorrectAnswer = "Naa",
            Hints = new List<string>
            {
                "Negation word",
                "Pronounced 'nah'",
                "Simple one word"
            },
            Variations = new List<string>(),
            Explanation = "No = Naa (nah)"
        },

        new Exercise
        {
            Id = 95,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set naa raast",
            CorrectAnswer = "He is not good",
            Hints = new List<string>
            {
                "Set = he/she/they",
                "Naa = not",
                "raast = good"
            },
            Variations = new List<string> { "She is not good", "They are not good" },
            Explanation = "Set naa raast = He/She/They is/are not good"
        },

        new Exercise
        {
            Id = 96,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I do not feel love",
            CorrectAnswer = "Mii naa ha'et i kiki",
            Hints = new List<string>
            {
                "Mii = I",
                "Naa before verb",
                "ha'et = feel, kiki = love"
            },
            Variations = new List<string>(),
            Explanation = "I do not feel love = Mii naa ha'et i kiki"
        },

        new Exercise
        {
            Id = 97,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa! Los maal",
            CorrectAnswer = "No! Bad person",
            Hints = new List<string>
            {
                "Naa! = No!",
                "Los = person/people",
                "maal = bad"
            },
            Variations = new List<string> { "No! Bad people", "No bad person", "No bad people" },
            Explanation = "Naa! Los maal = No! Bad person (Los can be singular or plural)"
        },

        new Exercise
        {
            Id = 98,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Do double negatives exist in Premortal?",
            CorrectAnswer = "no",
            Hints = new List<string>
            {
                "Single negation is clear",
                "One Naa is enough",
                "Direct and unambiguous"
            },
            Variations = new List<string> { "No" },
            Explanation = "Double negatives don't exist in Premortal - single negation is clear and direct."
        },

        new Exercise
        {
            Id = 99,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They do not speak",
            CorrectAnswer = "Set naa het",
            Hints = new List<string>
            {
                "Set = they",
                "Naa before verb",
                "het = speak"
            },
            Variations = new List<string>(),
            Explanation = "They do not speak = Set naa het"
        },

        new Exercise
        {
            Id = 100,
            LessonId = 10,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa, Mii naa wok",
            CorrectAnswer = "No, I am not working",
            Hints = new List<string>
            {
                "Naa can be standalone",
                "Then full sentence",
                "Double Naa for emphasis"
            },
            Variations = new List<string> { "No, I do not work", "No, I don't work", "No, I don't work.", "No I don't work", "No I do not work", "No, I'm not working" },
            Explanation = "Naa, Mii naa wok = No, I am not working"
        },

        // ===========================================
        // LESSON 11: Chaining Modifiers for Description
        // Cumulative Vocab: Previous + rey, sil, krii
        // ===========================================

        new Exercise
        {
            Id = 101,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: rey",
            CorrectAnswer = "big",
            Hints = new List<string> { "Pronounced 'reh'", "Describes size", "Opposite of sil" },
            Variations = new List<string> { "large", "great" },
            Explanation = "rey (reh) means 'big', 'large', or 'great'."
        },

        new Exercise
        {
            Id = 102,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: sil",
            CorrectAnswer = "small",
            Hints = new List<string> { "Pronounced 'seel'", "Describes size", "Opposite of rey" },
            Variations = new List<string> { "little" },
            Explanation = "sil (seel) means 'small' or 'little'."
        },

        new Exercise
        {
            Id = 103,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los raast sil",
            CorrectAnswer = "good small person",
            Hints = new List<string> { "Los = person", "raast = good", "sil = small" },
            Variations = new List<string> { "good young person", "good small people", "good young people", "small good person", "young good person", "small good people", "young good people" },
            Explanation = "Los raast sil = good small person (modifiers chain after noun)"
        },

        new Exercise
        {
            Id = 104,
            LessonId = 11,
            Type = ExerciseType.Grammar,
            Prompt = "What is the order for multiple modifiers?",
            CorrectAnswer = "General to specific",
            GrammarOptions = new List<string>
            {
                "General to specific",
                "Specific to general",
                "Alphabetical order",
                "No specific order"
            },
            Hints = new List<string> { "Quality before size", "Noun + quality + size" },
            Variations = new List<string>(),
            Explanation = "Multiple modifiers chain from general to specific"
        },

        new Exercise
        {
            Id = 105,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: big good tree",
            CorrectAnswer = "Nuu've rey raast",
            Hints = new List<string> { "Nuu've = tree", "Modifiers follow nouns" },
            Variations = new List<string> { "Nuu've raast rey" },
            Explanation = "Big good tree = Nuu've rey raast"
        },

        new Exercise
        {
            Id = 106,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa krii",
            CorrectAnswer = "cold water",
            Hints = new List<string> { "Waat'aa = water", "krii = cold" },
            Variations = new List<string> { "ice water", "Ice water", "frozen water", "ice", "Ice", "icy water" },
            Explanation = "Waat'aa krii = cold water (can also mean ice water or frozen water)"
        },

        new Exercise
        {
            Id = 107,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het raast",
            CorrectAnswer = "speak well",
            Hints = new List<string> { "Het = speak", "raast = good", "Modifier describes verb" },
            Variations = new List<string> { "speak kindly" },
            Explanation = "Het raast = speak well/kindly (modifiers can describe verbs)"
        },

        new Exercise
        {
            Id = 108,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: small bad person",
            CorrectAnswer = "Los maal sil",
            Hints = new List<string> { "Los = person", "maal = bad", "sil = small" },
            Variations = new List<string>(),
            Explanation = "Small bad person = Los maal sil"
        },

        new Exercise
        {
            Id = 109,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: krii",
            CorrectAnswer = "cold",
            Hints = new List<string> { "Pronounced 'kree'", "Temperature descriptor" },
            Variations = new List<string>(),
            Explanation = "krii (kree) means 'cold'."
        },

        new Exercise
        {
            Id = 110,
            LessonId = 11,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nuu've rey raast",
            CorrectAnswer = "big good tree",
            Hints = new List<string> { "Nuu've = tree", "rey = big", "raast = good", "This phrase has cultural significance" },
            Variations = new List<string> { "great healthy tree", "good big tree", "great good tree", "big healthy tree", "Great Tree", "the Great Tree", "The Great Tree" },
            Explanation = "Nuu've rey raast = big good tree / great healthy tree. Note: 'Great Tree' is also the name of one of the Wonders of the World in Premortal culture - a legendary tree of immense size and spiritual significance."
        },

        // ===========================================
        // LESSON 12: Building Compound Concepts
        // Cumulative Vocab: Previous + kesh
        // ===========================================

        new Exercise
        {
            Id = 111,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: kesh",
            CorrectAnswer = "darkness",
            Hints = new List<string> { "Pronounced 'kesh'", "Opposite of light", "One of Six Elements" },
            Variations = new List<string> { "shadow" },
            Explanation = "kesh (kesh) means 'darkness' or 'shadow'."
        },

        new Exercise
        {
            Id = 112,
            LessonId = 12,
            Type = ExerciseType.Grammar,
            Prompt = "How do you form compound concepts?",
            CorrectAnswer = "Combine two words (main concept + refining concept)",
            GrammarOptions = new List<string>
            {
                "Combine two words (main concept + refining concept)",
                "Add a suffix to the root word",
                "Use a hyphen between words",
                "Reverse the word order"
            },
            Hints = new List<string> { "First word = main concept", "Second word = refines it" },
            Explanation = "Compounds combine main concept + refining concept"
        },

        new Exercise
        {
            Id = 113,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et kesh",
            CorrectAnswer = "sun darkness",
            Hints = new List<string> { "Le'et = sun", "kesh = darkness", "Compound meaning" },
            Variations = new List<string> { "eclipse" },
            Explanation = "Le'et kesh = sun darkness (eclipse)"
        },

        new Exercise
        {
            Id = 114,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Hu'aak wok",
            CorrectAnswer = "tool work",
            Hints = new List<string> { "Hu'aak = tool", "wok = work" },
            Variations = new List<string> { "machine" },
            Explanation = "Hu'aak wok = tool work (machine)"
        },

        new Exercise
        {
            Id = 115,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: machine",
            CorrectAnswer = "Hu'aak wok",
            Hints = new List<string> { "Tool that works", "Compound concept" },
            Variations = new List<string>(),
            Explanation = "Machine = Hu'aak wok (tool work)"
        },

        new Exercise
        {
            Id = 116,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het los",
            CorrectAnswer = "speak person",
            Hints = new List<string> { "Het = speak", "Los = person" },
            Variations = new List<string> { "human language" },
            Explanation = "Het los = speak person (human language)"
        },

        new Exercise
        {
            Id = 117,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa krii",
            CorrectAnswer = "water cold",
            Hints = new List<string> { "Waat'aa = water", "krii = cold" },
            Variations = new List<string> { "ice", "cold water" },
            Explanation = "Waat'aa krii = water cold (ice) - a clear example of compound concept formation"
        },

        new Exercise
        {
            Id = 118,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: eclipse",
            CorrectAnswer = "Le'et kesh",
            Hints = new List<string> { "Sun + darkness", "Compound" },
            Variations = new List<string>(),
            Explanation = "Eclipse = Le'et kesh"
        },

        new Exercise
        {
            Id = 119,
            LessonId = 12,
            Type = ExerciseType.Grammar,
            Prompt = "In compounds, which concept comes first?",
            CorrectAnswer = "Main concept",
            GrammarOptions = new List<string>
            {
                "Main concept",
                "Refining concept",
                "Either one (order doesn't matter)",
                "The longer word"
            },
            Hints = new List<string> { "Core meaning first", "Order matters" },
            Explanation = "Main concept comes first, then refining concept"
        },

        new Exercise
        {
            Id = 120,
            LessonId = 12,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek Le'et",
            CorrectAnswer = "fire light",
            Hints = new List<string> { "Kek'ek = fire", "Le'et = light" },
            Variations = new List<string> { "flame", "blaze" },
            Explanation = "Kek'ek Le'et = fire light (flame/blaze)"
        },

        // ===========================================
        // LESSON 13: Prepositions: Space and Relationships
        // Cumulative Vocab: Previous + Tel, Bor, Nii, aat, Lue, Vaa'saa
        // ===========================================

        new Exercise
        {
            Id = 121,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tel",
            CorrectAnswer = "with",
            Hints = new List<string> { "Pronounced 'tehl'", "Shows accompaniment", "Also means beside" },
            Variations = new List<string> { "beside", "next to" },
            Explanation = "Tel (tehl) means 'with', 'beside', or 'next to'."
        },

        new Exercise
        {
            Id = 122,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Bor",
            CorrectAnswer = "under",
            Hints = new List<string> { "Pronounced 'bohr'", "Spatial relationship beneath", "Shows position below" },
            Variations = new List<string> { "below", "beneath" },
            Explanation = "Bor (bohr) means 'under', 'below', or 'beneath'."
        },

        new Exercise
        {
            Id = 123,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nii",
            CorrectAnswer = "above",
            Hints = new List<string> { "Pronounced 'nee'", "Spatial relationship up", "Opposite of bor" },
            Variations = new List<string> { "on top", "over" },
            Explanation = "Nii (nee) means 'above', 'on top', or 'over'."
        },

        new Exercise
        {
            Id = 124,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: aat",
            CorrectAnswer = "from",
            Hints = new List<string> { "Pronounced 'aht'", "Shows origin", "Also means by or because of" },
            Variations = new List<string> { "by", "because of" },
            Explanation = "aat (aht) means 'from', 'by', or 'because of'."
        },

        new Exercise
        {
            Id = 125,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Lue",
            CorrectAnswer = "in",
            Hints = new List<string> { "Pronounced 'loo-eh'", "Shows location", "Also means at or on" },
            Variations = new List<string> { "at", "on" },
            Explanation = "Lue (loo-eh) means 'in', 'at', or 'on'."
        },

        new Exercise
        {
            Id = 126,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vaa'saa",
            CorrectAnswer = "house",
            Hints = new List<string> { "Pronounced 'vah-sah'", "A dwelling place", "Has a glottal stop" },
            Variations = new List<string> { "home" },
            Explanation = "Vaa'saa (vah-sah) means 'house' or 'home'."
        },

        new Exercise
        {
            Id = 127,
            LessonId = 13,
            Type = ExerciseType.Grammar,
            Prompt = "Where do prepositions appear in relation to nouns?",
            CorrectAnswer = "before",
            GrammarOptions = new List<string>
            {
                "after",
                "before",
                "it depends on the noun",
                "at the end of the sentence"
            },
            Hints = new List<string> { "Unlike modifiers", "Preposition comes first", "Tel Los = with person" },
            Variations = new List<string> { "before the noun" },
            Explanation = "Prepositions appear BEFORE the noun they relate to (unlike modifiers which follow)."
        },

        new Exercise
        {
            Id = 128,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok tel Wvae",
            CorrectAnswer = "I work with you",
            Hints = new List<string> { "Mii = I", "tel = with", "Wvae = you" },
            Variations = new List<string>(),
            Explanation = "Mii e' wok tel Wvae = I work with you"
        },

        new Exercise
        {
            Id = 129,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: under the tree",
            CorrectAnswer = "bor Nuu've",
            Hints = new List<string> { "bor = under", "Nuu've = tree", "Preposition before noun" },
            Variations = new List<string> { "Bor Nuu've" },
            Explanation = "Under the tree = bor Nuu've"
        },

        new Exercise
        {
            Id = 130,
            LessonId = 13,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set lue Vaa'saa",
            CorrectAnswer = "He is in the house",
            Hints = new List<string> { "Set = he/she/they", "lue = in", "Vaa'saa = house" },
            Variations = new List<string> { "She is in the house", "They are in the house" },
            Explanation = "Set lue Vaa'saa = He/She/They is/are in the house"
        },

        // ===========================================
        // LESSON 14: Expressing Emphasis and Emotion
        // Cumulative Vocab: Previous + (repetition technique)
        // ===========================================

        new Exercise
        {
            Id = 131,
            LessonId = 14,
            Type = ExerciseType.Grammar,
            Prompt = "How do you add emphasis in Premortal?",
            CorrectAnswer = "repetition",
            GrammarOptions = new List<string>
            {
                "using capital letters",
                "repetition",
                "adding extra vowels",
                "speaking faster"
            },
            Hints = new List<string> { "Repeat words 2-3 times", "Not more than 3", "Intensifies meaning" },
            Variations = new List<string> { "repeat words", "through repetition" },
            Explanation = "Add emphasis by repeating words 2-3 times to intensify meaning."
        },

        new Exercise
        {
            Id = 132,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: kiki kiki",
            CorrectAnswer = "really love",
            Hints = new List<string> { "kiki = love", "Repetition adds emphasis", "Intensified emotion" },
            Variations = new List<string> { "love very much", "truly love" },
            Explanation = "kiki kiki means 'really love' or 'love very much' (repetition intensifies)."
        },

        new Exercise
        {
            Id = 133,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: raast raast",
            CorrectAnswer = "very good",
            Hints = new List<string> { "raast = good", "Repetition intensifies", "Emphasizes quality" },
            Variations = new List<string> { "really good", "so good" },
            Explanation = "raast raast means 'very good' or 'really good'."
        },

        new Exercise
        {
            Id = 134,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: wok wok",
            CorrectAnswer = "work hard",
            Hints = new List<string> { "wok = work", "Repetition shows intensity", "Working continuously" },
            Variations = new List<string> { "working hard", "work intensely" },
            Explanation = "wok wok means 'work hard' or 'working intensely'."
        },

        new Exercise
        {
            Id = 135,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I feel very sad",
            CorrectAnswer = "Mii e' ha'et i maal maal",
            Hints = new List<string> { "Mii = I", "maal = sad/bad", "Repeat for emphasis" },
            Variations = new List<string>(),
            Explanation = "I feel very sad = Mii e' ha'et i maal maal"
        },

        new Exercise
        {
            Id = 136,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los raast raast",
            CorrectAnswer = "very good person",
            Hints = new List<string> { "Los = person", "raast raast = very good", "Modifier repetition" },
            Variations = new List<string> { "really good person", "very good people", "really good people" },
            Explanation = "Los raast raast = very good person"
        },

        new Exercise
        {
            Id = 137,
            LessonId = 14,
            Type = ExerciseType.Grammar,
            Prompt = "How many times should you repeat words for emphasis?",
            CorrectAnswer = "2-3",
            GrammarOptions = new List<string>
            {
                "1-2",
                "2-3",
                "3-4",
                "as many as you want"
            },
            Hints = new List<string> { "Not more than 3", "Usually twice", "2 or 3 repetitions" },
            Variations = new List<string> { "2-3 times", "two to three times" },
            Explanation = "Repeat words 2-3 times (not more) for emphasis."
        },

        new Exercise
        {
            Id = 138,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They speak loudly",
            CorrectAnswer = "Set e' het het",
            Hints = new List<string> { "Set = they", "het = speak", "Repeat for intensity" },
            Variations = new List<string>(),
            Explanation = "They speak loudly = Set e' het het (repetition shows intensity)"
        },

        new Exercise
        {
            Id = 139,
            LessonId = 14,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii kiki kiki!",
            CorrectAnswer = "I really love!",
            Hints = new List<string> { "Mii = I", "kiki = love", "Exclamation with emphasis" },
            Variations = new List<string> { "I love so much!", "I really love", "I love so much" },
            Explanation = "Mii kiki kiki! = I really love! (emotional emphasis)"
        },

        new Exercise
        {
            Id = 140,
            LessonId = 14,
            Type = ExerciseType.Grammar,
            Prompt = "What type of words benefit from repetition?",
            CorrectAnswer = "emotion words, quality adjectives, verbs",
            GrammarOptions = new List<string>
            {
                "only nouns",
                "prepositions and particles",
                "emotion words, quality adjectives, verbs",
                "pronouns only"
            },
            Hints = new List<string> { "Feelings", "Qualities", "Actions" },
            Variations = new List<string> { "emotions, adjectives, verbs", "emotion words and verbs" },
            Explanation = "Repetition works with emotion words (kiki), quality adjectives (raast), and verbs (wok)."
        },

        // ===========================================
        // LESSON 15: Interjections: Spontaneous Emotion
        // Cumulative Vocab: Previous + aaw
        // ===========================================

        new Exercise
        {
            Id = 141,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: aaw",
            CorrectAnswer = "wow",
            Hints = new List<string> { "Pronounced 'ah-oo'", "Expresses surprise", "Spontaneous reaction" },
            Variations = new List<string> { "oh", "ah", "wow!", "oh!", "ah!" },
            Explanation = "aaw (ah-oo) means 'wow', 'oh', or 'ah' - expressing surprise or wonder."
        },

        new Exercise
        {
            Id = 142,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: raast!",
            CorrectAnswer = "Great!",
            Hints = new List<string> { "As interjection", "Expresses approval", "Celebration" },
            Variations = new List<string> { "Good!", "Excellent!", "Great", "Good", "Excellent" },
            Explanation = "raast! as an interjection means 'Great!' or 'Good!'"
        },

        new Exercise
        {
            Id = 143,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: maal!",
            CorrectAnswer = "Oh no!",
            Hints = new List<string> { "As interjection", "Expresses disappointment", "Concern" },
            Variations = new List<string> { "Bad!", "No!", "Oh no", "Bad", "No" },
            Explanation = "maal! as an interjection means 'Oh no!' or 'Bad!'"
        },

        new Exercise
        {
            Id = 144,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het!",
            CorrectAnswer = "Hello!",
            Hints = new List<string> { "Greeting", "Also means speak", "Getting attention" },
            Variations = new List<string> { "Hey!", "Hello", "Hey" },
            Explanation = "Het! means 'Hello!' or 'Hey!' - a greeting you learned in Lesson 7."
        },

        new Exercise
        {
            Id = 145,
            LessonId = 15,
            Type = ExerciseType.Grammar,
            Prompt = "Can interjections stand alone?",
            CorrectAnswer = "yes",
            GrammarOptions = new List<string>
            {
                "no",
                "yes",
                "only with verbs",
                "only at the end of sentences"
            },
            Hints = new List<string> { "Standalone exclamations", "Or sentence starters", "Immediate emotion" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - interjections can be standalone exclamations or start sentences."
        },

        new Exercise
        {
            Id = 146,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Wow! That's good!",
            CorrectAnswer = "Aaw! Set raast!",
            Hints = new List<string> { "aaw = wow", "Set = that/it", "raast = good" },
            Variations = new List<string> { "Aaw Set raast", "Aaw! Set raast", "Aaw Set raast!", "aaw! set raast!", "aaw set raast", "aaw! set raast", "aaw set raast!" },
            Explanation = "Wow! That's good! = Aaw! Set raast!"
        },

        new Exercise
        {
            Id = 147,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Aaw! Set e' maal",
            CorrectAnswer = "Oh! He is sad",
            Hints = new List<string> { "aaw = oh/wow", "Set = he/she/they/it/that", "maal = bad/sad" },
            Variations = new List<string> { "Wow! She is sad", "Oh! They are sad", "Oh! He is bad", "Wow! She is bad", "Oh! They are bad", "Wow! He is sad", "Wow! He is bad", "Wow! They are sad", "Wow! They are bad", "Oh! She is sad", "Oh! She is bad", "Oh! It is sad", "Oh! It is bad", "Wow! It is sad", "Wow! It is bad", "Oh! That is sad", "Oh! That is bad", "Wow! That is sad", "Wow! That is bad" },
            Explanation = "Aaw! Set e' maal = Oh! He/She/They/It/That is/are sad or bad"
        },

        new Exercise
        {
            Id = 148,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Hello! I am Sylas",
            CorrectAnswer = "Het! Mii e' Los Sylas",
            Hints = new List<string> { "Het = hello", "Mii = I", "Los = person" },
            Variations = new List<string>(),
            Explanation = "Hello! I am Sylas = Het! Mii e' Los Sylas"
        },

        new Exercise
        {
            Id = 149,
            LessonId = 15,
            Type = ExerciseType.Grammar,
            Prompt = "What do interjections express?",
            CorrectAnswer = "spontaneous emotion",
            GrammarOptions = new List<string>
            {
                "grammatical structure",
                "spontaneous emotion",
                "past events",
                "future predictions"
            },
            Hints = new List<string> { "Immediate response", "Authentic feeling", "Soul's reaction" },
            Variations = new List<string> { "immediate emotion", "spontaneous feeling" },
            Explanation = "Interjections express spontaneous emotion - the soul's immediate response."
        },

        new Exercise
        {
            Id = 150,
            LessonId = 15,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raast! Set e' wok i raast!",
            CorrectAnswer = "Great! He works well!",
            Hints = new List<string> { "raast! = great!", "Set = he/she/they", "wok = work" },
            Variations = new List<string> {
                "Good! He works well!",
                "Great! She works well!",
                "Great He works well",
                "Good He works well",
                "Great She works well",
                "Good She works well",
                "Great! They work well!",
                "Good! They work well!",
                "Great They work well",
                "Good They work well",
                "Great! He does good work!",
                "Good! He does good work!",
                "Great He does good work",
                "Good He does good work",
                "Great! She does good work!",
                "Good! She does good work!",
                "Great She does good work",
                "Good She does good work",
                "Great! They do good work!",
                "Good! They do good work!",
                "Great They do good work",
                "Good They do good work"
            },
            Explanation = "Raast! Set e' wok i raast! = Great! He/She/They works/work well or does/do good work!"
        },

        // ===========================================
        // LESSON 16: Contextual Phrasing with 'Vek'
        // Cumulative Vocab: Previous + Tiem'et, Ve, Ten
        // ===========================================

        new Exercise
        {
            Id = 151,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek",
            CorrectAnswer = "for",
            Hints = new List<string> { "Contextual marker", "Can mean when/if/for", "Introduces context phrase" },
            Variations = new List<string> { "when", "if" },
            Explanation = "Vek introduces contextual phrases (for, when, if) - you first learned it in Lesson 5."
        },

        new Exercise
        {
            Id = 152,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tiem'et",
            CorrectAnswer = "time",
            Hints = new List<string> { "Pronounced 'tee-em-eht'", "Also means moment", "Has glottal stop" },
            Variations = new List<string> { "moment" },
            Explanation = "Tiem'et (tee-em-eht) means 'time' or 'moment'."
        },

        new Exercise
        {
            Id = 153,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ve",
            CorrectAnswer = "sleep",
            Hints = new List<string> { "Pronounced 'veh'", "Also means rest", "Action of sleeping" },
            Variations = new List<string> { "rest" },
            Explanation = "Ve (veh) means 'sleep' or 'rest'."
        },

        new Exercise
        {
            Id = 154,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ten",
            CorrectAnswer = "have",
            Hints = new List<string> { "Pronounced 'tehn'", "Also means give", "Possession or giving" },
            Variations = new List<string> { "give" },
            Explanation = "Ten (tehn) means 'have' or 'give'."
        },

        new Exercise
        {
            Id = 155,
            LessonId = 16,
            Type = ExerciseType.Grammar,
            Prompt = "Where does the Vek phrase go?",
            CorrectAnswer = "before the main clause",
            GrammarOptions = new List<string>
            {
                "after the main clause",
                "before the main clause",
                "in the middle of the clause",
                "at the very end"
            },
            Hints = new List<string> { "Not after", "Context first", "Vek phrase + comma + main" },
            Variations = new List<string> { "before main clause", "at the start" },
            Explanation = "Vek phrase appears BEFORE the main clause, not after."
        },

        new Exercise
        {
            Id = 156,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek Kesh'tiem, Mii e' Ve",
            CorrectAnswer = "At night, I sleep",
            Hints = new List<string> { "Vek = at/when", "Kesh'tiem = night", "Ve = sleep" },
            Variations = new List<string> { "When it's night, I sleep", "At nighttime, I sleep", "During night, I sleep" },
            Explanation = "Vek Kesh'tiem, Mii e' Ve = At night, I sleep"
        },

        new Exercise
        {
            Id = 157,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek Le'et rey, Set e' wok",
            CorrectAnswer = "When the sun is bright, he works",
            Hints = new List<string> { "Vek = when", "Le'et rey = sun big", "wok = work" },
            Variations = new List<string> { "When the sun is big, he works", "During bright sun, she works" },
            Explanation = "Vek Le'et rey, Set e' wok = When the sun is bright, he/she works"
        },

        new Exercise
        {
            Id = 158,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: For good people, I work to give",
            CorrectAnswer = "Vek Los raast, Mii e' wok i Ten",
            Hints = new List<string> { "Vek = for", "Los raast = good people", "Ten = give" },
            Variations = new List<string>(),
            Explanation = "For good people, I work to give = Vek Los raast, Mii e' wok i Ten"
        },

        new Exercise
        {
            Id = 159,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek raast, Mii kiki",
            CorrectAnswer = "If good, I love",
            Hints = new List<string> { "Vek = if", "raast = good", "Conditional context" },
            Variations = new List<string> { "When good, I love" },
            Explanation = "Vek raast, Mii kiki = If good, I love (conditional context)"
        },

        new Exercise
        {
            Id = 160,
            LessonId = 16,
            Type = ExerciseType.Translation,
            Prompt = "What types of context can Vek introduce?",
            CorrectAnswer = "time, place, purpose, conditional",
            Hints = new List<string> { "When, where, why, if", "Multiple contexts", "Flexible marker" },
            Variations = new List<string> { "time, purpose, conditional", "when, where, why, if" },
            Explanation = "Vek introduces time (when), place (where), purpose (why), and conditional (if) contexts."
        },

        // ===========================================
        // LESSON 17: Family and People Words
        // Cumulative Vocab: Previous + Maa'ywe, Naa'ywe, Raa'maa
        // ===========================================

        new Exercise
        {
            Id = 161,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maa'ywe",
            CorrectAnswer = "man",
            Hints = new List<string> { "Pronounced 'mah-ee-weh'", "Male person", "Also means husband" },
            Variations = new List<string> { "male", "husband" },
            Explanation = "Maa'ywe (mah-ee-weh) means 'man', 'male', or 'husband'."
        },

        new Exercise
        {
            Id = 162,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa'ywe",
            CorrectAnswer = "woman",
            Hints = new List<string> { "Pronounced 'nah-ee-weh'", "Female person", "Also means wife" },
            Variations = new List<string> { "female", "wife" },
            Explanation = "Naa'ywe (nah-ee-weh) means 'woman', 'female', or 'wife'."
        },

        new Exercise
        {
            Id = 163,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raa'maa",
            CorrectAnswer = "parent",
            Hints = new List<string> { "Pronounced 'rah-mah'", "Gender-neutral", "Mother or father" },
            Variations = new List<string> { "mother", "father" },
            Explanation = "Raa'maa (rah-mah) means 'parent' - gender-neutral, covers mother and father."
        },

        new Exercise
        {
            Id = 164,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Maa'ywe",
            CorrectAnswer = "man",
            Hints = new List<string> { "Los = person", "Maa'ywe = male", "Person male" },
            Variations = new List<string> { "male person", "men", "male people" },
            Explanation = "Los Maa'ywe = male person = man"
        },

        new Exercise
        {
            Id = 165,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Naa'ywe raast",
            CorrectAnswer = "good woman",
            Hints = new List<string> { "Los = person", "Naa'ywe = female", "raast = good" },
            Variations = new List<string> { "good female person", "good women", "good female people" },
            Explanation = "Los Naa'ywe raast = good woman"
        },

        new Exercise
        {
            Id = 166,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: parent loves their child",
            CorrectAnswer = "Raa'maa e' kiki i Los",
            Hints = new List<string> { "Raa'maa = parent", "kiki = love", "Los = person/child" },
            Variations = new List<string> { "Raa'maa e' kiki i Los sil" },
            Explanation = "Parent loves their child = Raa'maa e' kiki i Los (or Los sil for 'small person')"
        },

        new Exercise
        {
            Id = 167,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Los Maa'ywe raast",
            CorrectAnswer = "He is a good man",
            Hints = new List<string> { "Set = he/she/they", "Los Maa'ywe = man", "raast = good" },
            Variations = new List<string> { "They are good men", "He is good man", "They are a good man" },
            Explanation = "Set e' Los Maa'ywe raast = He is a good man"
        },

        new Exercise
        {
            Id = 168,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Can Maa'ywe and Naa'ywe be used as modifiers?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Los Maa'ywe = man", "Both noun and modifier", "Flexible usage" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Maa'ywe and Naa'ywe can be nouns or modifiers (Los Maa'ywe = man)."
        },

        new Exercise
        {
            Id = 169,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: good young person",
            CorrectAnswer = "Los raast sil",
            Hints = new List<string> { "Los = person", "raast = good", "sil = small/young" },
            Variations = new List<string>(),
            Explanation = "Good young person = Los raast sil"
        },

        new Exercise
        {
            Id = 170,
            LessonId = 17,
            Type = ExerciseType.Translation,
            Prompt = "Is Raa'maa gender-neutral?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Covers both mother and father", "Respectful term", "Equality in family roles" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Raa'maa is gender-neutral, covering both mother and father respectfully."
        },

        // ===========================================
        // LESSON 18: Body Parts and Physical Form
        // Cumulative Vocab: Previous + Baam, Raam, Mot, Rue, ilo, ii'ee, towo, vaer, Vor
        // ===========================================

        new Exercise
        {
            Id = 171,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Baam",
            CorrectAnswer = "hand",
            Hints = new List<string> { "Pronounced 'bahm'", "Also means arm", "Used for action" },
            Variations = new List<string> { "arm" },
            Explanation = "Baam (bahm) means 'hand' or 'arm'."
        },

        new Exercise
        {
            Id = 172,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raam",
            CorrectAnswer = "leg",
            Hints = new List<string> { "Pronounced 'rahm'", "Also means foot", "Movement" },
            Variations = new List<string> { "foot" },
            Explanation = "Raam (rahm) means 'leg' or 'foot'."
        },

        new Exercise
        {
            Id = 173,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mot",
            CorrectAnswer = "mouth",
            Hints = new List<string> { "Pronounced 'moht'", "Speaking and eating", "Communication organ" },
            Variations = new List<string>(),
            Explanation = "Mot (moht) means 'mouth'."
        },

        new Exercise
        {
            Id = 174,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rue",
            CorrectAnswer = "head",
            Hints = new List<string> { "Pronounced 'roo-eh'", "Also means mind", "Physical and mental" },
            Variations = new List<string> { "mind" },
            Explanation = "Rue (roo-eh) means 'head' or 'mind' - both physical and mental."
        },

        new Exercise
        {
            Id = 175,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: ilo",
            CorrectAnswer = "eye",
            Hints = new List<string> { "Pronounced 'ee-loh'", "Seeing", "Vision" },
            Variations = new List<string>(),
            Explanation = "ilo (ee-loh) means 'eye'."
        },

        new Exercise
        {
            Id = 176,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: ii'ee",
            CorrectAnswer = "ear",
            Hints = new List<string> { "Pronounced 'ee-eh-eh'", "Also means to listen or hear", "Hearing organ" },
            Variations = new List<string> { "to listen", "to hear" },
            Explanation = "ii'ee (ee-eh-eh) means 'ear', 'to listen', or 'to hear'."
        },

        new Exercise
        {
            Id = 177,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: towo",
            CorrectAnswer = "to move",
            Hints = new List<string> { "Pronounced 'toh-woh'", "Also means to go", "Motion verb" },
            Variations = new List<string> { "to go", "move" },
            Explanation = "towo (toh-woh) means 'to move' or 'to go'."
        },

        new Exercise
        {
            Id = 178,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: vaer",
            CorrectAnswer = "to see",
            Hints = new List<string> { "Pronounced 'vah-ehr'", "Also means to watch", "Vision action" },
            Variations = new List<string> { "to watch", "see" },
            Explanation = "vaer (vah-ehr) means 'to see' or 'to watch'."
        },

        new Exercise
        {
            Id = 179,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok i Baam",
            CorrectAnswer = "I work with hands",
            Hints = new List<string> { "Mii = I", "wok = work", "Baam = hand" },
            Variations = new List<string> { "I work with my hands" },
            Explanation = "Mii e' wok i Baam = I work with hands"
        },

        new Exercise
        {
            Id = 180,
            LessonId = 18,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They see with eyes",
            CorrectAnswer = "Set e' vaer i ilo",
            Hints = new List<string> { "Set = they", "vaer = to see", "ilo = eye" },
            Variations = new List<string>(),
            Explanation = "They see with eyes = Set e' vaer i ilo"
        },

        // ===========================================
        // LESSON 19: Animals and Living Creatures
        // Cumulative Vocab: Previous + Maalaam, Bik'bek, Tss, Snae, Sorb'ek
        // ===========================================

        new Exercise
        {
            Id = 181,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam",
            CorrectAnswer = "animal",
            Hints = new List<string> { "Pronounced 'mah-lahm'", "Land mammal", "Common animals" },
            Variations = new List<string> { "land mammal" },
            Explanation = "Maalaam (mah-lahm) means 'animal' or 'land mammal'."
        },

        new Exercise
        {
            Id = 182,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Bik'bek",
            CorrectAnswer = "bird",
            Hints = new List<string> { "Pronounced 'beek-behk'", "Winged animal", "Flies" },
            Variations = new List<string> { "winged animal" },
            Explanation = "Bik'bek (beek-behk) means 'bird' or 'winged animal'."
        },

        new Exercise
        {
            Id = 183,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tss",
            CorrectAnswer = "fish",
            Hints = new List<string> { "Pronounced 'tss'", "Sea creature", "Aquatic life" },
            Variations = new List<string> { "sea creature" },
            Explanation = "Tss (tss) means 'fish' or 'sea creature'."
        },

        new Exercise
        {
            Id = 184,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Snae",
            CorrectAnswer = "reptile",
            Hints = new List<string> { "Pronounced 'snah-eh'", "Non-cute animal", "Reptile or amphibian" },
            Variations = new List<string> { "non-cute animal", "amphibian" },
            Explanation = "Snae (snah-eh) means 'reptile', 'amphibian', or 'non-cute animal'."
        },

        new Exercise
        {
            Id = 185,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Sorb'ek",
            CorrectAnswer = "bug",
            Hints = new List<string> { "Pronounced 'sohrb-ehk'", "Insect", "Small crawling creature" },
            Variations = new List<string> { "insect", "spider" },
            Explanation = "Sorb'ek (sohrb-ehk) means 'bug', 'insect', or 'spider'."
        },

        new Exercise
        {
            Id = 186,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam sil",
            CorrectAnswer = "small animal",
            Hints = new List<string> { "Maalaam = animal", "sil = small", "Modifier follows noun" },
            Variations = new List<string>(),
            Explanation = "Maalaam sil = small animal"
        },

        new Exercise
        {
            Id = 187,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Bik'bek lue nii",
            CorrectAnswer = "bird is above",
            Hints = new List<string> { "Bik'bek = bird", "lue = is", "nii = above" },
            Variations = new List<string> { "bird is in sky" },
            Explanation = "Bik'bek lue nii = bird is above (in sky)"
        },

        new Exercise
        {
            Id = 188,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: fish is in water",
            CorrectAnswer = "Tss lue Waat'aa",
            Hints = new List<string> { "Tss = fish", "lue = in", "Waat'aa = water" },
            Variations = new List<string>(),
            Explanation = "Fish is in water = Tss lue Waat'aa"
        },

        new Exercise
        {
            Id = 189,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam raast",
            CorrectAnswer = "good animal",
            Hints = new List<string> { "Maalaam = animal", "raast = good", "Friendly or domesticated" },
            Variations = new List<string> { "friendly animal" },
            Explanation = "Maalaam raast = good animal (friendly, domesticated)"
        },

        new Exercise
        {
            Id = 190,
            LessonId = 19,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Sorb'ek sil",
            CorrectAnswer = "small bug",
            Hints = new List<string> { "Sorb'ek = bug", "sil = small", "Tiny insect" },
            Variations = new List<string> { "small insect" },
            Explanation = "Sorb'ek sil = small bug"
        },

        // ===========================================
        // LESSON 20: Body Position and Spatial Orientation
        // Cumulative Vocab: Previous + Vet, Lirmaa, Simaa
        // ===========================================

        new Exercise
        {
            Id = 191,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vet",
            CorrectAnswer = "body",
            Hints = new List<string> { "Pronounced 'veht'", "Physical state", "Physical form" },
            Variations = new List<string> { "physical state" },
            Explanation = "Vet (veht) means 'body' or 'physical state'."
        },

        new Exercise
        {
            Id = 192,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Lirmaa",
            CorrectAnswer = "front",
            Hints = new List<string> { "Pronounced 'leer-mah'", "Also chest, torso, face", "Forward position" },
            Variations = new List<string> { "chest", "face", "torso" },
            Explanation = "Lirmaa (leer-mah) means 'front', 'chest', 'torso', or 'face'."
        },

        new Exercise
        {
            Id = 193,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Simaa",
            CorrectAnswer = "back",
            Hints = new List<string> { "Pronounced 'see-mah'", "Rear", "Behind" },
            Variations = new List<string> { "rear", "behind" },
            Explanation = "Simaa (see-mah) means 'back', 'rear', or 'behind'."
        },

        new Exercise
        {
            Id = 194,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los lue Lirmaa",
            CorrectAnswer = "person is in front",
            Hints = new List<string> { "Los = person", "lue = is", "Lirmaa = front" },
            Variations = new List<string> { "people are in front" },
            Explanation = "Los lue Lirmaa = person is in front"
        },

        new Exercise
        {
            Id = 195,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set lue Simaa",
            CorrectAnswer = "they are behind",
            Hints = new List<string> { "Set = they", "lue = are", "Simaa = behind" },
            Variations = new List<string> { "he is behind", "she is behind" },
            Explanation = "Set lue Simaa = they are behind"
        },

        new Exercise
        {
            Id = 196,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: animal is under tree",
            CorrectAnswer = "Maalaam lue bor Nuu've",
            Hints = new List<string> { "Maalaam = animal", "bor = under", "Nuu've = tree" },
            Variations = new List<string>(),
            Explanation = "Animal is under tree = Maalaam lue bor Nuu've"
        },

        new Exercise
        {
            Id = 197,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok i Vet raast",
            CorrectAnswer = "I work for good body",
            Hints = new List<string> { "Mii = I", "Vet = body", "Physical health" },
            Variations = new List<string> { "I work for physical health" },
            Explanation = "Mii e' wok i Vet raast = I work for good body (physical health)"
        },

        new Exercise
        {
            Id = 198,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I am person in front with you",
            CorrectAnswer = "Mii e' Los lue Lirmaa tel Wvae",
            Hints = new List<string> { "Lirmaa = front", "tel = with", "Complex position" },
            Variations = new List<string>(),
            Explanation = "I am person in front with you = Mii e' Los lue Lirmaa tel Wvae"
        },

        new Exercise
        {
            Id = 199,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Do position words combine with prepositions?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "From Lesson 13", "Spatial relationships", "lue, bor, nii" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - position words combine with prepositions for spatial relationships."
        },

        new Exercise
        {
            Id = 200,
            LessonId = 20,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' wok lue Simaa",
            CorrectAnswer = "they work behind",
            Hints = new List<string> { "Set = they", "wok = work", "Simaa = behind" },
            Variations = new List<string> { "he works behind", "she works behind" },
            Explanation = "Set e' wok lue Simaa = they work behind"
        },

        // ===========================================
        // LESSON 21: Using Pronouns with People Vocabulary
        // Review lesson - no new vocabulary
        // ===========================================

        new Exercise
        {
            Id = 201,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set Raa'maa",
            CorrectAnswer = "their parent",
            Hints = new List<string> { "Set = their", "Raa'maa = parent", "Pronoun as possessor" },
            Variations = new List<string> { "his parent", "her parent" },
            Explanation = "Set Raa'maa = their parent (pronoun before noun shows possession)"
        },

        new Exercise
        {
            Id = 202,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii Baam",
            CorrectAnswer = "my hand",
            Hints = new List<string> { "Mii = my", "Baam = hand", "Possessive pronoun" },
            Variations = new List<string>(),
            Explanation = "Mii Baam = my hand"
        },

        new Exercise
        {
            Id = 203,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae ilo",
            CorrectAnswer = "your eyes",
            Hints = new List<string> { "Wvae = your", "ilo = eye", "Plural implied by context" },
            Variations = new List<string> { "your eye" },
            Explanation = "Wvae ilo = your eyes"
        },

        new Exercise
        {
            Id = 204,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set Raa'maa e' kiki i Mii",
            CorrectAnswer = "their parent loves me",
            Hints = new List<string> { "Set Raa'maa = their parent", "kiki = love", "Mii = me" },
            Variations = new List<string> { "his parent loves me", "her parent loves me" },
            Explanation = "Set Raa'maa e' kiki i Mii = their parent loves me"
        },

        new Exercise
        {
            Id = 205,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I work with them",
            CorrectAnswer = "Mii e' wok tel Set",
            Hints = new List<string> { "Mii = I", "tel = with", "Set = them" },
            Variations = new List<string>(),
            Explanation = "I work with them = Mii e' wok tel Set"
        },

        new Exercise
        {
            Id = 206,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "How do pronouns show possession?",
            CorrectAnswer = "pronoun before noun",
            Hints = new List<string> { "Mii Baam = my hand", "Before the noun", "Set Raa'maa = their parent" },
            Variations = new List<string> { "before the noun", "pronoun + noun" },
            Explanation = "Pronouns before nouns indicate possession (Mii Baam = my hand)."
        },

        new Exercise
        {
            Id = 207,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' ha'et i raast?",
            CorrectAnswer = "do you feel good?",
            Hints = new List<string> { "Wvae = you", "ha'et = feel", "raast = good" },
            Variations = new List<string> { "are you feeling good?", "do you feel good", "are you feeling good" },
            Explanation = "Wvae e' ha'et i raast? = do you feel good?"
        },

        new Exercise
        {
            Id = 208,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I am a parent",
            CorrectAnswer = "Mii e' Raa'maa",
            Hints = new List<string> { "Mii = I", "e' = separator", "Raa'maa = parent" },
            Variations = new List<string>(),
            Explanation = "I am a parent = Mii e' Raa'maa"
        },

        new Exercise
        {
            Id = 209,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i kiki tel Los",
            CorrectAnswer = "I feel love for person",
            Hints = new List<string> { "Mii = I", "kiki = love", "tel Los = for person" },
            Variations = new List<string> { "I feel love for people" },
            Explanation = "Mii e' ha'et i kiki tel Los = I feel love for person"
        },

        new Exercise
        {
            Id = 210,
            LessonId = 21,
            Type = ExerciseType.Translation,
            Prompt = "Do pronouns make conversation flow naturally?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Avoid repetition", "Maintain clarity", "Natural flow" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - pronouns make conversation flow naturally while maintaining clarity."
        },

        // ===========================================
        // LESSON 22: Describing People with Modifiers
        // Review lesson - applying earlier patterns
        // ===========================================

        new Exercise
        {
            Id = 211,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los rey",
            CorrectAnswer = "big person",
            Hints = new List<string> { "Los = person", "rey = big", "Tall or important" },
            Variations = new List<string> { "tall person", "important person", "big people", "tall people", "important people" },
            Explanation = "Los rey = big person (tall or important person)"
        },

        new Exercise
        {
            Id = 212,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los sil",
            CorrectAnswer = "small person",
            Hints = new List<string> { "Los = person", "sil = small", "Young or less significant" },
            Variations = new List<string> { "young person", "small people", "young people" },
            Explanation = "Los sil = small person (young or less significant person)"
        },

        new Exercise
        {
            Id = 213,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Maa'ywe raast",
            CorrectAnswer = "good man",
            Hints = new List<string> { "Los = person", "Maa'ywe = man", "raast = good" },
            Variations = new List<string> { "good men", "good male person", "good male people" },
            Explanation = "Los Maa'ywe raast = good man"
        },

        new Exercise
        {
            Id = 214,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Naa'ywe rey",
            CorrectAnswer = "big woman",
            Hints = new List<string> { "Los = person", "Naa'ywe = woman", "rey = big" },
            Variations = new List<string> { "tall woman", "important woman", "big women", "tall women", "important women" },
            Explanation = "Los Naa'ywe rey = big woman (tall/important woman)"
        },

        new Exercise
        {
            Id = 215,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los raast sil",
            CorrectAnswer = "good small person",
            Hints = new List<string> { "Los = person", "raast = good", "sil = small" },
            Variations = new List<string> { "good young person", "good small people", "good young people" },
            Explanation = "Los raast sil = good small person = good young person (chained modifiers)"
        },

        new Exercise
        {
            Id = 216,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: good parent",
            CorrectAnswer = "Raa'maa raast",
            Hints = new List<string> { "Raa'maa = parent", "raast = good", "Modifier follows noun" },
            Variations = new List<string>(),
            Explanation = "Good parent = Raa'maa raast"
        },

        new Exercise
        {
            Id = 217,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Los raast sil",
            CorrectAnswer = "they are a good young person",
            Hints = new List<string> { "Set = they", "Los = person", "raast sil = good young" },
            Variations = new List<string> { "he is a good young person", "she is a good young person", "they are good young people", "he is good young person", "she is good young person" },
            Explanation = "Set e' Los raast sil = they are a good young person"
        },

        new Exercise
        {
            Id = 218,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "What order do chained modifiers follow?",
            CorrectAnswer = "general to specific",
            Hints = new List<string> { "Quality before size", "raast sil", "From Lesson 11" },
            Variations = new List<string> { "from general to specific" },
            Explanation = "Chained modifiers go from general to specific (Los raast sil)."
        },

        new Exercise
        {
            Id = 219,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I work with good person",
            CorrectAnswer = "Mii e' wok tel Los raast",
            Hints = new List<string> { "Mii = I", "tel = with", "Los raast = good person" },
            Variations = new List<string>(),
            Explanation = "I work with good person = Mii e' wok tel Los raast"
        },

        new Exercise
        {
            Id = 220,
            LessonId = 22,
            Type = ExerciseType.Translation,
            Prompt = "Can modifiers describe both physical and character traits?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "rey = big (physical)", "raast = good (character)", "Dual meaning" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - modifiers describe both physical traits (rey, sil) and character qualities (raast, maal)."
        },

        // ===========================================
        // LESSON 23: Expressing Relationships and Connections
        // Review lesson - applying earlier particles
        // ===========================================

        new Exercise
        {
            Id = 221,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' kiki i Los",
            CorrectAnswer = "I love person",
            Hints = new List<string> { "Mii = I", "kiki = love", "i marks object" },
            Variations = new List<string> { "I love people" },
            Explanation = "Mii e' kiki i Los = I love person (i marks relationship object)"
        },

        new Exercise
        {
            Id = 222,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' wok tel Los",
            CorrectAnswer = "I work with person",
            Hints = new List<string> { "Mii = I", "tel = with", "Shows accompaniment" },
            Variations = new List<string> { "I work with people" },
            Explanation = "Mii e' wok tel Los = I work with person (tel shows companionship)"
        },

        new Exercise
        {
            Id = 223,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Maa'ywe tel Los Naa'ywe",
            CorrectAnswer = "man with woman",
            Hints = new List<string> { "Los Maa'ywe = man", "tel = with", "Los Naa'ywe = woman" },
            Variations = new List<string> { "couple", "men with women", "male person with female person", "male people with female people" },
            Explanation = "Los Maa'ywe tel Los Naa'ywe = man with woman (couple)"
        },

        new Exercise
        {
            Id = 224,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raa'maa e' kiki i Los",
            CorrectAnswer = "parent loves their child",
            Hints = new List<string> { "Raa'maa = parent", "kiki = love", "Los = person/child" },
            Variations = new List<string> { "parent loves person", "parent loves their children", "parent loves children" },
            Explanation = "Raa'maa e' kiki i Los = parent loves their child"
        },

        new Exercise
        {
            Id = 225,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los raast e' kiki i Los sil",
            CorrectAnswer = "good person loves small person",
            Hints = new List<string> { "Los raast = good person", "kiki = love", "Los sil = small person" },
            Variations = new List<string> { "adult loves child", "good people love small people", "good person loves small people", "good people love small person" },
            Explanation = "Los raast e' kiki i Los sil = good person loves small person (adult loves child)"
        },

        new Exercise
        {
            Id = 226,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: they work with you",
            CorrectAnswer = "Set wok tel Wvae",
            Hints = new List<string> { "Set = they", "tel = with", "Wvae = you" },
            Variations = new List<string> { "Set e' wok tel Wvae" },
            Explanation = "They work with you = Set wok tel Wvae"
        },

        new Exercise
        {
            Id = 227,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Raa'maa tel Set",
            CorrectAnswer = "I am parent with them",
            Hints = new List<string> { "Mii = I", "Raa'maa = parent", "tel Set = with them" },
            Variations = new List<string>(),
            Explanation = "Mii e' Raa'maa tel Set = I am parent with them"
        },

        new Exercise
        {
            Id = 228,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "What does 'i' mark in relationship sentences?",
            CorrectAnswer = "object",
            Hints = new List<string> { "Object of emotion", "Object of action", "From Lesson 5" },
            Variations = new List<string> { "the object", "relationship object" },
            Explanation = "The particle 'i' marks the object of emotion or action in relationships."
        },

        new Exercise
        {
            Id = 229,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Los tel Mii?",
            CorrectAnswer = "are you person with me?",
            Hints = new List<string> { "Wvae = you", "tel = with", "Question format" },
            Variations = new List<string> { "are we together?", "are you people with me?", "are you person with me", "are we together", "are you people with me" },
            Explanation = "Wvae e' Los tel Mii? = are you person with me? (are we together?)"
        },

        new Exercise
        {
            Id = 230,
            LessonId = 23,
            Type = ExerciseType.Translation,
            Prompt = "Does Premortal emphasize isolation or connection?",
            CorrectAnswer = "connection",
            Hints = new List<string> { "Relational language", "No one exists alone", "Community web" },
            Variations = new List<string> { "Connection" },
            Explanation = "Premortal emphasizes connection - no person exists in isolation."
        },

        // ===========================================
        // LESSON 24: Practice: People-Focused Sentences
        // Comprehensive review lesson
        // ===========================================

        new Exercise
        {
            Id = 231,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raa'maa raast e' ha'et i kiki",
            CorrectAnswer = "good parent feels love",
            Hints = new List<string> { "Raa'maa raast = good parent", "ha'et = feel", "kiki = love" },
            Variations = new List<string>(),
            Explanation = "Raa'maa raast e' ha'et i kiki = good parent feels love"
        },

        new Exercise
        {
            Id = 232,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Maa'ywe e' wok i Baam",
            CorrectAnswer = "man works with hands",
            Hints = new List<string> { "Los Maa'ywe = man", "wok = work", "Baam = hands" },
            Variations = new List<string> { "men work with hands", "male person works with hands", "male people work with hands" },
            Explanation = "Los Maa'ywe e' wok i Baam = man works with hands"
        },

        new Exercise
        {
            Id = 233,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Los raast sil",
            CorrectAnswer = "they are good young person",
            Hints = new List<string> { "Set = they", "Los = person", "raast sil = good young" },
            Variations = new List<string> { "he is good young person", "she is good young person", "they are good young people", "he is a good young person", "she is a good young person" },
            Explanation = "Set e' Los raast sil = they are good young person"
        },

        new Exercise
        {
            Id = 234,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Bik'bek sil lue nii",
            CorrectAnswer = "small bird is above",
            Hints = new List<string> { "Bik'bek = bird", "sil = small", "lue nii = is above" },
            Variations = new List<string>(),
            Explanation = "Bik'bek sil lue nii = small bird is above"
        },

        new Exercise
        {
            Id = 235,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: the parent is behind the child",
            CorrectAnswer = "Raa'maa lue Simaa tel Los sil",
            Hints = new List<string> { "Raa'maa = parent", "Simaa = behind", "Los sil = child" },
            Variations = new List<string> { "Raa'maa lue bor Los sil" },
            Explanation = "The parent is behind the child = Raa'maa lue Simaa tel Los sil"
        },

        new Exercise
        {
            Id = 236,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I work with my hands",
            CorrectAnswer = "Mii e' wok i Mii Baam",
            Hints = new List<string> { "Mii = I/my", "wok = work", "Baam = hands" },
            Variations = new List<string> { "Mii e' wok i Baam" },
            Explanation = "I work with my hands = Mii e' wok i Mii Baam"
        },

        new Exercise
        {
            Id = 237,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: birds are above the tree",
            CorrectAnswer = "Bik'bek lue nii tel Nuu've",
            Hints = new List<string> { "Bik'bek = birds", "nii = above", "Nuu've = tree" },
            Variations = new List<string> { "Bik'bek lue nii Nuu've" },
            Explanation = "Birds are above the tree = Bik'bek lue nii tel Nuu've"
        },

        new Exercise
        {
            Id = 238,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: we love good people",
            CorrectAnswer = "Mii e' kiki i Los raast",
            Hints = new List<string> { "Mii = we", "kiki = love", "Los raast = good people" },
            Variations = new List<string>(),
            Explanation = "We love good people = Mii e' kiki i Los raast"
        },

        new Exercise
        {
            Id = 239,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: their eyes see the light",
            CorrectAnswer = "Set ilo e' vaer i Le'et",
            Hints = new List<string> { "Set ilo = their eyes", "vaer = see", "Le'et = light" },
            Variations = new List<string>(),
            Explanation = "Their eyes see the light = Set ilo e' vaer i Le'et"
        },

        new Exercise
        {
            Id = 240,
            LessonId = 24,
            Type = ExerciseType.Translation,
            Prompt = "How many people/beings vocabulary words have you learned by Lesson 24?",
            CorrectAnswer = "20+",
            Hints = new List<string> { "Family, body, animals, position", "Comprehensive vocabulary", "Over 20 words" },
            Variations = new List<string> { "over 20", "more than 20" },
            Explanation = "You've learned 20+ ThematicCategory.PeopleAndBeings vocabulary words by Lesson 24!"
        },

        // ===========================================
        // LESSON 25: The Six Primary Elements
        // Review lesson emphasizing Six Elements
        // ===========================================

        new Exercise
        {
            Id = 241,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et",
            CorrectAnswer = "light",
            Hints = new List<string> { "Also sun", "Hope, truth, clarity", "First element" },
            Variations = new List<string> { "sun" },
            Explanation = "Le'et (leh-eht) means 'light' or 'sun' - hope, truth, and clarity."
        },

        new Exercise
        {
            Id = 242,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kesh",
            CorrectAnswer = "darkness",
            Hints = new List<string> { "Also shadows", "Mystery, potential", "Opposite of light" },
            Variations = new List<string> { "shadow", "shadows" },
            Explanation = "Kesh (kesh) means 'darkness' or 'shadows' - mystery and potential."
        },

        new Exercise
        {
            Id = 243,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nuu've",
            CorrectAnswer = "nature",
            Hints = new List<string> { "Also tree, plant", "Life and growth", "You learned this in Lesson 1" },
            Variations = new List<string> { "tree", "plant" },
            Explanation = "Nuu've (noo-veh) means 'nature', 'tree', or 'plant' - life and growth."
        },

        new Exercise
        {
            Id = 244,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Aar'aa",
            CorrectAnswer = "air",
            Hints = new List<string> { "Also wind, soul", "Breath and spirit", "You learned this in Lesson 2" },
            Variations = new List<string> { "wind", "soul" },
            Explanation = "Aar'aa (ahr-ah) means 'air', 'wind', or 'soul' - breath and spirit."
        },

        new Exercise
        {
            Id = 245,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek",
            CorrectAnswer = "fire",
            Hints = new List<string> { "Also warmth", "Passion and transformation", "You learned this in Lesson 2" },
            Variations = new List<string> { "warmth", "heat" },
            Explanation = "Kek'ek (kehk-ehk) means 'fire' or 'warmth' - passion and transformation."
        },

        new Exercise
        {
            Id = 246,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa",
            CorrectAnswer = "water",
            Hints = new List<string> { "Also liquid", "Adaptation and flow", "You learned this in Lesson 2" },
            Variations = new List<string> { "liquid" },
            Explanation = "Waat'aa (waht-ah) means 'water' or 'liquid' - adaptation and flow."
        },

        new Exercise
        {
            Id = 247,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "How many primary elements are there in Premortal cosmology?",
            CorrectAnswer = "six",
            Hints = new List<string> { "Light, Darkness, Nature, Air, Fire, Water", "Not seven yet", "Six primary" },
            Variations = new List<string> { "Six", "6" },
            Explanation = "There are six primary elements: Light, Darkness, Nature, Air, Fire, Water."
        },

        new Exercise
        {
            Id = 248,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et lue Nii",
            CorrectAnswer = "The sun is above",
            Hints = new List<string> { "Le'et = sun", "lue = is", "nii = above" },
            Variations = new List<string> { "Light is above" },
            Explanation = "Le'et lue Nii = The sun is above"
        },

        new Exercise
        {
            Id = 249,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek e' kesh",
            CorrectAnswer = "Fire defeats darkness",
            Hints = new List<string> { "Kek'ek = fire", "kesh = darkness", "Elemental conflict" },
            Variations = new List<string>(),
            Explanation = "Kek'ek e' kesh = Fire defeats darkness (elemental relationship)"
        },

        new Exercise
        {
            Id = 250,
            LessonId = 25,
            Type = ExerciseType.Translation,
            Prompt = "Do elements carry both physical and spiritual meanings?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Le'et = light and truth", "Aar'aa = air and soul", "Dual meanings" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - elements carry both physical and spiritual meanings in Premortal."
        },

        // ===========================================
        // LESSON 26: The Seventh Element: Earth
        // Cumulative Vocab: Previous + Ert
        // ===========================================

        new Exercise
        {
            Id = 251,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ert",
            CorrectAnswer = "earth",
            Hints = new List<string> { "Pronounced 'ehrt'", "Also land or country", "The foundation element" },
            Variations = new List<string> { "land", "ground" },
            Explanation = "Ert (ehrt) means 'earth', 'land', or 'ground'."
        },

        new Exercise
        {
            Id = 252,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "What role does Earth (Ert) play for the other elements?",
            CorrectAnswer = "foundation",
            Hints = new List<string> { "Container", "Anchors elements", "Physical manifestation" },
            Variations = new List<string> { "container", "anchor", "foundation element" },
            Explanation = "Earth (Ert) is the foundation element - the container where all other elements manifest physically."
        },

        new Exercise
        {
            Id = 253,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et lue Ert",
            CorrectAnswer = "Light on Earth",
            Hints = new List<string> { "Le'et = light", "lue = on", "Sun shines on land" },
            Variations = new List<string> { "Sun on Earth" },
            Explanation = "Le'et lue Ert = Light on Earth (sun shines on land)"
        },

        new Exercise
        {
            Id = 254,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa lue Ert",
            CorrectAnswer = "Water in Earth",
            Hints = new List<string> { "Waat'aa = water", "lue = in", "Rivers and lakes" },
            Variations = new List<string> { "Water on Earth" },
            Explanation = "Waat'aa lue Ert = Water in Earth (rivers, lakes)"
        },

        new Exercise
        {
            Id = 255,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ert e' rey",
            CorrectAnswer = "The land is vast",
            Hints = new List<string> { "Ert = land", "rey = big/great", "Large area" },
            Variations = new List<string> { "The earth is great" },
            Explanation = "Ert e' rey = The land is vast"
        },

        new Exercise
        {
            Id = 256,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I walk the land",
            CorrectAnswer = "Mii e' towo i Ert",
            Hints = new List<string> { "Mii = I", "towo = walk", "Ert = land" },
            Variations = new List<string>(),
            Explanation = "I walk the land = Mii e' towo i Ert"
        },

        new Exercise
        {
            Id = 257,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nuu've lue Ert",
            CorrectAnswer = "Nature on Earth",
            Hints = new List<string> { "Nuu've = nature", "lue = on", "Plants grow in land" },
            Variations = new List<string>(),
            Explanation = "Nuu've lue Ert = Nature on Earth (plants grow in land)"
        },

        new Exercise
        {
            Id = 258,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "How many elements are there total including Earth?",
            CorrectAnswer = "seven",
            Hints = new List<string> { "Six primary + Earth", "Seventh element", "Complete system" },
            Variations = new List<string> { "Seven", "7" },
            Explanation = "There are seven elements total: six primary plus Ert (Earth) as the foundation."
        },

        new Exercise
        {
            Id = 259,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek lue Ert",
            CorrectAnswer = "Fire on Earth",
            Hints = new List<string> { "Kek'ek = fire", "lue = on", "Flame on ground" },
            Variations = new List<string>(),
            Explanation = "Kek'ek lue Ert = Fire on Earth (flame on ground)"
        },

        new Exercise
        {
            Id = 260,
            LessonId = 26,
            Type = ExerciseType.Translation,
            Prompt = "Does Earth anchor spirit to matter?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Physical manifestation", "Divine to mortal", "Heaven to ground" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Earth anchors spirit to matter, divine to mortal, heaven to ground."
        },

        // ===========================================
        // LESSON 27: Celestial Bodies and the Heavens
        // Cumulative Vocab: Previous + Strae'aa, Selest
        // ===========================================

        new Exercise
        {
            Id = 261,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Strae'aa",
            CorrectAnswer = "moon",
            Hints = new List<string> { "Pronounced 'strah-eh-ah'", "Night light", "Celestial reflection" },
            Variations = new List<string>(),
            Explanation = "Strae'aa (strah-eh-ah) means 'moon' - the night light, celestial reflection."
        },

        new Exercise
        {
            Id = 262,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Selest",
            CorrectAnswer = "celestial",
            Hints = new List<string> { "Pronounced 'seh-lehst'", "Also means stars", "Divine realm" },
            Variations = new List<string> { "stars", "heavenly" },
            Explanation = "Selest (seh-lehst) means 'celestial', 'heavenly', 'stars', or 'planets'."
        },

        new Exercise
        {
            Id = 263,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Strae'aa lue Nii",
            CorrectAnswer = "The moon is above",
            Hints = new List<string> { "Strae'aa = moon", "lue = is", "Nii = above" },
            Variations = new List<string>(),
            Explanation = "Strae'aa lue Nii = The moon is above"
        },

        new Exercise
        {
            Id = 264,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' vaer i Strae'aa",
            CorrectAnswer = "I see the moon",
            Hints = new List<string> { "Mii = I", "vaer = see", "Strae'aa = moon" },
            Variations = new List<string>(),
            Explanation = "Mii e' vaer i Strae'aa = I see the moon"
        },

        new Exercise
        {
            Id = 265,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Selest lue Kesh",
            CorrectAnswer = "Stars in darkness",
            Hints = new List<string> { "Selest = stars", "lue = in", "Kesh = darkness" },
            Variations = new List<string>(),
            Explanation = "Selest lue Kesh = Stars in darkness (stars shine in the night)"
        },

        new Exercise
        {
            Id = 266,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: The heavens are vast",
            CorrectAnswer = "Selest e' rey",
            Hints = new List<string> { "Selest = heavens", "e' = separator", "rey = vast/great" },
            Variations = new List<string>(),
            Explanation = "The heavens are vast = Selest e' rey"
        },

        new Exercise
        {
            Id = 267,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "What does Strae'aa (moon) reflect?",
            CorrectAnswer = "Le'et",
            Hints = new List<string> { "Light", "Sun", "Shows darkness can hold light's reflection" },
            Variations = new List<string> { "light", "sun" },
            Explanation = "Strae'aa (moon) reflects Le'et (sun/light), showing how darkness can hold light's reflection."
        },

        new Exercise
        {
            Id = 268,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et e' rey",
            CorrectAnswer = "The sun is great",
            Hints = new List<string> { "Le'et = sun", "e' = is", "rey = great" },
            Variations = new List<string>(),
            Explanation = "Le'et e' rey = The sun is great"
        },

        new Exercise
        {
            Id = 269,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I see stars",
            CorrectAnswer = "Mii e' vaer i Selest",
            Hints = new List<string> { "Mii = I", "vaer = see", "Selest = stars" },
            Variations = new List<string>(),
            Explanation = "I see stars = Mii e' vaer i Selest"
        },

        new Exercise
        {
            Id = 270,
            LessonId = 27,
            Type = ExerciseType.Translation,
            Prompt = "Do celestial bodies represent divine presence?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Spiritual significance", "Boundary between realms", "Connection to heavens" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - celestial bodies represent divine presence, marking the boundary between mortal and divine realms."
        },

        // ===========================================
        // LESSON 28: Natural Materials and the Physical World
        // Cumulative Vocab: Previous + Rok, Titaa, Berrii, Tiem'et, lik'ek
        // ===========================================

        new Exercise
        {
            Id = 271,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rok",
            CorrectAnswer = "rock",
            Hints = new List<string> { "Pronounced 'rohk'", "Also stone or metal", "Hard material" },
            Variations = new List<string> { "stone", "metal" },
            Explanation = "Rok (rohk) means 'rock', 'stone', or 'metal'."
        },

        new Exercise
        {
            Id = 272,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Titaa",
            CorrectAnswer = "mountain",
            Hints = new List<string> { "Pronounced 'tee-tah'", "Also hill", "Raised land feature" },
            Variations = new List<string> { "hill" },
            Explanation = "Titaa (tee-tah) means 'mountain' or 'hill'."
        },

        new Exercise
        {
            Id = 273,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Berrii",
            CorrectAnswer = "fruit",
            Hints = new List<string> { "Pronounced 'beh-ree'", "Food from plants", "From Nuu've" },
            Variations = new List<string>(),
            Explanation = "Berrii (beh-ree) means 'fruit'."
        },

        new Exercise
        {
            Id = 274,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tiem'et",
            CorrectAnswer = "time",
            Hints = new List<string> { "Pronounced 'tee-ehm-eht'", "Also moment", "Temporal flow" },
            Variations = new List<string> { "moment" },
            Explanation = "Tiem'et (tee-ehm-eht) means 'time' or 'moment'."
        },

        new Exercise
        {
            Id = 275,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: lik'ek",
            CorrectAnswer = "eat",
            Hints = new List<string> { "Pronounced 'leek-ehk'", "Also means food", "Consuming" },
            Variations = new List<string> { "food" },
            Explanation = "lik'ek (leek-ehk) means 'eat' or 'food'."
        },

        new Exercise
        {
            Id = 276,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rok lue Ert",
            CorrectAnswer = "Stone in earth",
            Hints = new List<string> { "Rok = stone", "lue = in/on", "Ert = earth" },
            Variations = new List<string> { "Stone on earth" },
            Explanation = "Rok lue Ert = Stone in/on earth"
        },

        new Exercise
        {
            Id = 277,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Titaa rey",
            CorrectAnswer = "big mountain",
            Hints = new List<string> { "Titaa = mountain", "rey = big", "Tall mountain" },
            Variations = new List<string> { "great mountain" },
            Explanation = "Titaa rey = big mountain (tall mountain)"
        },

        new Exercise
        {
            Id = 278,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam e' lik'ek i Berrii",
            CorrectAnswer = "Animal eats fruit",
            Hints = new List<string> { "Maalaam = animal", "lik'ek = eat", "Berrii = fruit" },
            Variations = new List<string>(),
            Explanation = "Maalaam e' lik'ek i Berrii = Animal eats fruit"
        },

        new Exercise
        {
            Id = 279,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: The time is good",
            CorrectAnswer = "Tiem'et e' raast",
            Hints = new List<string> { "Tiem'et = time", "e' = is", "raast = good" },
            Variations = new List<string>(),
            Explanation = "The time is good = Tiem'et e' raast"
        },

        new Exercise
        {
            Id = 280,
            LessonId = 28,
            Type = ExerciseType.Translation,
            Prompt = "Where does Rok (stone) come from?",
            CorrectAnswer = "Ert",
            Hints = new List<string> { "Earth", "From the ground", "Natural material" },
            Variations = new List<string> { "earth", "Earth" },
            Explanation = "Rok (stone) comes from Ert (Earth)."
        },

        // ===========================================
        // LESSON 29: Describing Elements with Adjectives
        // Review lesson - applying modifiers to elements
        // ===========================================

        new Exercise
        {
            Id = 281,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Krii",
            CorrectAnswer = "cold",
            Hints = new List<string> { "Pronounced 'kree'", "Temperature descriptor", "You learned this in Lesson 11" },
            Variations = new List<string>(),
            Explanation = "Krii (kree) means 'cold'."
        },

        new Exercise
        {
            Id = 282,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa krii",
            CorrectAnswer = "cold water",
            Hints = new List<string> { "Waat'aa = water", "krii = cold", "Temperature descriptor" },
            Variations = new List<string> { "ice water", "Ice water", "frozen water", "ice", "Ice", "icy water" },
            Explanation = "Waat'aa krii = cold water (can also mean ice water or frozen water)"
        },

        new Exercise
        {
            Id = 283,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et rey",
            CorrectAnswer = "big sun",
            Hints = new List<string> { "Le'et = sun", "rey = big", "Bright powerful light" },
            Variations = new List<string> { "great sun" },
            Explanation = "Le'et rey = big sun (bright, powerful light)"
        },

        new Exercise
        {
            Id = 284,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kesh rey",
            CorrectAnswer = "great darkness",
            Hints = new List<string> { "Kesh = darkness", "rey = great", "Deep darkness" },
            Variations = new List<string>(),
            Explanation = "Kesh rey = great darkness (deep darkness)"
        },

        new Exercise
        {
            Id = 285,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek rey",
            CorrectAnswer = "great fire",
            Hints = new List<string> { "Kek'ek = fire", "rey = great", "Intense heat" },
            Variations = new List<string>(),
            Explanation = "Kek'ek rey = great fire (intense heat)"
        },

        new Exercise
        {
            Id = 286,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: good nature",
            CorrectAnswer = "Nuu've raast",
            Hints = new List<string> { "Nuu've = nature", "raast = good", "Healthy plants" },
            Variations = new List<string>(),
            Explanation = "Good nature = Nuu've raast (healthy plants)"
        },

        new Exercise
        {
            Id = 287,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ert maal",
            CorrectAnswer = "bad land",
            Hints = new List<string> { "Ert = land", "maal = bad", "Infertile or dangerous" },
            Variations = new List<string>(),
            Explanation = "Ert maal = bad land (infertile, dangerous)"
        },

        new Exercise
        {
            Id = 288,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i krii",
            CorrectAnswer = "I feel cold",
            Hints = new List<string> { "Mii = I", "ha'et = feel", "krii = cold" },
            Variations = new List<string>(),
            Explanation = "Mii e' ha'et i krii = I feel cold"
        },

        new Exercise
        {
            Id = 289,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et rey raast",
            CorrectAnswer = "great good sun",
            Hints = new List<string> { "Le'et = sun", "rey raast = great good", "Multiple modifiers" },
            Variations = new List<string> { "powerful benevolent light" },
            Explanation = "Le'et rey raast = great good sun (powerful benevolent light)"
        },

        new Exercise
        {
            Id = 290,
            LessonId = 29,
            Type = ExerciseType.Translation,
            Prompt = "Do modifiers follow nouns with elements?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Same pattern", "Le'et rey = big sun", "Modifier-follows-noun" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - modifiers follow nouns with elements, same as with people (Le'et rey = big sun)."
        },

        // ===========================================
        // LESSON 30: Elemental Magick and Spiritual Significance
        // Review lesson - spiritual meanings
        // ===========================================

        new Exercise
        {
            Id = 291,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "What does Le'et (Light) represent spiritually?",
            CorrectAnswer = "hope, truth, clarity",
            Hints = new List<string> { "Positive force", "Divine presence", "Illumination" },
            Variations = new List<string> { "hope", "truth", "clarity" },
            Explanation = "Le'et (Light) represents hope, truth, clarity, and divine presence."
        },

        new Exercise
        {
            Id = 292,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "What does Kesh (Darkness) represent spiritually?",
            CorrectAnswer = "mystery, potential",
            Hints = new List<string> { "Unknown", "Not evil", "Unexplored possibilities" },
            Variations = new List<string> { "mystery", "potential" },
            Explanation = "Kesh (Darkness) represents mystery and potential, not evil."
        },

        new Exercise
        {
            Id = 293,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "What does Kek'ek (Fire) represent spiritually?",
            CorrectAnswer = "passion, transformation",
            Hints = new List<string> { "Vitality", "Change", "Intensity" },
            Variations = new List<string> { "passion", "transformation", "vitality" },
            Explanation = "Kek'ek (Fire) represents passion, transformation, and vitality."
        },

        new Exercise
        {
            Id = 294,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "What does Waat'aa (Water) represent spiritually?",
            CorrectAnswer = "adaptation, flow",
            Hints = new List<string> { "Life's essence", "Flexibility", "Change" },
            Variations = new List<string> { "adaptation", "flow" },
            Explanation = "Waat'aa (Water) represents adaptation, flow, and life's essence."
        },

        new Exercise
        {
            Id = 295,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek lue ha'et, Kesh lue Rue",
            CorrectAnswer = "Fire in heart, shadow in mind",
            Hints = new List<string> { "Famous proverb", "Balance passion with wisdom", "Core teaching" },
            Variations = new List<string>(),
            Explanation = "Kek'ek lue ha'et, Kesh lue Rue = Fire in heart, shadow in mind (passion balanced with wisdom)"
        },

        new Exercise
        {
            Id = 296,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "Which elements form opposing pairs?",
            CorrectAnswer = "Light/Darkness, Fire/Water, Nature/Air",
            Hints = new List<string> { "Three pairs", "Balance each other", "Six elements" },
            Variations = new List<string> { "Le'et/Kesh, Kek'ek/Waat'aa, Nuu've/Aar'aa" },
            Explanation = "The six elements form three opposing pairs: Light/Darkness, Fire/Water, Nature/Air."
        },

        new Exercise
        {
            Id = 297,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa't lue Aar'aa",
            CorrectAnswer = "Wisdom in air",
            Hints = new List<string> { "Naa't = wisdom", "Aar'aa = air/soul", "Spiritual wisdom" },
            Variations = new List<string> { "Wisdom in soul" },
            Explanation = "Naa't lue Aar'aa = Wisdom in air/soul (spiritual wisdom)"
        },

        new Exercise
        {
            Id = 298,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Innaar lue Ert",
            CorrectAnswer = "Strength in earth",
            Hints = new List<string> { "Innaar = strength", "Ert = earth", "Physical strength" },
            Variations = new List<string>(),
            Explanation = "Innaar lue Ert = Strength in earth (physical strength)"
        },

        new Exercise
        {
            Id = 299,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "Do elements work on two levels?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Literal and metaphorical", "Physical and spiritual", "Dual meaning" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - elemental vocabulary works on two levels: literal physical elements and spiritual metaphors."
        },

        new Exercise
        {
            Id = 300,
            LessonId = 30,
            Type = ExerciseType.Translation,
            Prompt = "What represents life and growth?",
            CorrectAnswer = "Nuu've",
            Hints = new List<string> { "Nature", "Plants", "Third element" },
            Variations = new List<string> { "Nature", "nature" },
            Explanation = "Nuu've (Nature) represents life, growth, and natural balance."
        },

        // ===========================================
        // LESSON 31: Spiritual Phrases and Elemental Blessings
        // Cumulative Vocab: Previous + Innaar (from Lesson 31)
        // ===========================================

        new Exercise
        {
            Id = 301,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Innaar",
            CorrectAnswer = "energy",
            Hints = new List<string> { "Pronounced 'een-ahr'", "Also strength or power", "Physical and spiritual" },
            Variations = new List<string> { "strength", "power" },
            Explanation = "Innaar (een-ahr) means 'energy', 'strength', or 'power'."
        },

        new Exercise
        {
            Id = 302,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek Le'et, Mii e' wok i raast!",
            CorrectAnswer = "For the Light, I work for good!",
            Hints = new List<string> { "Battle cry", "Vek = for", "Dedication to righteousness" },
            Variations = new List<string> { "For the Light, I work for good" },
            Explanation = "Vek Le'et, Mii e' wok i raast! = For the Light, I work for good! (main battle cry)"
        },

        new Exercise
        {
            Id = 303,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et lue set",
            CorrectAnswer = "Light be with you",
            Hints = new List<string> { "Common blessing", "Le'et = light", "set = you" },
            Variations = new List<string> { "May light be with you" },
            Explanation = "Le'et lue set = Light be with you (most common greeting/farewell)"
        },

        new Exercise
        {
            Id = 304,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek lue ha'et, Kesh lue Rue",
            CorrectAnswer = "Fire in heart, shadow in mind",
            Hints = new List<string> { "Wisdom proverb", "Balance teaching", "Core philosophy" },
            Variations = new List<string>(),
            Explanation = "Kek'ek lue ha'et, Kesh lue Rue = Fire in heart, shadow in mind (passion balanced with wisdom)"
        },

        new Exercise
        {
            Id = 305,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Good nature on Earth",
            CorrectAnswer = "Nuu've raast lue Ert",
            Hints = new List<string> { "Nuu've = nature", "raast = good", "lue Ert = on Earth" },
            Variations = new List<string>(),
            Explanation = "Good nature on Earth = Nuu've raast lue Ert"
        },

        new Exercise
        {
            Id = 306,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa raast lue set",
            CorrectAnswer = "May good water be with you",
            Hints = new List<string> { "Blessing", "Safe travels", "Adaptation" },
            Variations = new List<string> { "Good water be with you" },
            Explanation = "Waat'aa raast lue set = May good water be with you (blessing for safe travels, adaptation)"
        },

        new Exercise
        {
            Id = 307,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "What is the pattern for elemental blessings?",
            CorrectAnswer = "Element lue set",
            Hints = new List<string> { "[Element] be with you", "lue = with", "Blessing format" },
            Variations = new List<string> { "[Element] lue set" },
            Explanation = "Pattern: [Element] lue set = May [Element] be with you"
        },

        new Exercise
        {
            Id = 308,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: For Fire, I feel energy!",
            CorrectAnswer = "Vek Kek'ek, Mii e' ha'et i Innaar!",
            Hints = new List<string> { "Vek = for", "Kek'ek = fire", "Innaar = energy" },
            Variations = new List<string> { "Vek Kek'ek, Mii e' ha'et i Innaar" },
            Explanation = "For Fire, I feel energy! = Vek Kek'ek, Mii e' ha'et i Innaar!"
        },

        new Exercise
        {
            Id = 309,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Aar'aa Tel set",
            CorrectAnswer = "May the spirit be with you",
            Hints = new List<string> { "Aar'aa = air/soul/spirit", "Tel = with", "Blessing" },
            Variations = new List<string> { "Spirit be with you" },
            Explanation = "Aar'aa Tel set = May the spirit be with you"
        },

        new Exercise
        {
            Id = 310,
            LessonId = 31,
            Type = ExerciseType.Translation,
            Prompt = "Are spiritual phrases used in ceremonies?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Rituals", "Prayers", "Daily life" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - spiritual phrases are used in ceremonies, prayers, and daily life."
        },

        // ===========================================
        // LESSON 32: Practice: Nature and Elements in Sentences
        // Comprehensive review lesson
        // ===========================================

        new Exercise
        {
            Id = 311,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et e' rey lue Nii",
            CorrectAnswer = "The sun is great above",
            Hints = new List<string> { "Le'et = sun", "rey = great", "Nii = above" },
            Variations = new List<string>(),
            Explanation = "Le'et e' rey lue Nii = The sun is great above"
        },

        new Exercise
        {
            Id = 312,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kek'ek e' kesh",
            CorrectAnswer = "Fire defeats darkness",
            Hints = new List<string> { "Kek'ek = fire", "kesh = darkness", "Elemental conflict" },
            Variations = new List<string>(),
            Explanation = "Kek'ek e' kesh = Fire defeats darkness"
        },

        new Exercise
        {
            Id = 313,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Waat'aa krii lue Ert",
            CorrectAnswer = "Cold water in earth",
            Hints = new List<string> { "Waat'aa = water", "krii = cold", "lue Ert = in earth" },
            Variations = new List<string>(),
            Explanation = "Waat'aa krii lue Ert = Cold water in earth"
        },

        new Exercise
        {
            Id = 314,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Strae'aa lue Kesh, Selest lue Nii",
            CorrectAnswer = "Moon in darkness, stars above",
            Hints = new List<string> { "Strae'aa = moon", "Selest = stars", "Night scene" },
            Variations = new List<string>(),
            Explanation = "Strae'aa lue Kesh, Selest lue Nii = Moon in darkness, stars above"
        },

        new Exercise
        {
            Id = 315,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Stone on the great mountain",
            CorrectAnswer = "Rok lue Titaa rey",
            Hints = new List<string> { "Rok = stone", "Titaa = mountain", "rey = great" },
            Variations = new List<string>(),
            Explanation = "Stone on the great mountain = Rok lue Titaa rey"
        },

        new Exercise
        {
            Id = 316,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I feel cold on the cold land",
            CorrectAnswer = "Mii e' ha'et i krii lue Ert krii",
            Hints = new List<string> { "Mii = I", "krii = cold", "Ert = land" },
            Variations = new List<string>(),
            Explanation = "I feel cold on the cold land = Mii e' ha'et i krii lue Ert krii"
        },

        new Exercise
        {
            Id = 317,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: For the Light, I work with good people!",
            CorrectAnswer = "Vek Le'et, Mii e' wok Tel Los raast!",
            Hints = new List<string> { "Vek = for", "Tel = with", "Los raast = good people" },
            Variations = new List<string> { "Vek Le'et, Mii e' wok Tel Los raast" },
            Explanation = "For the Light, I work with good people! = Vek Le'et, Mii e' wok Tel Los raast!"
        },

        new Exercise
        {
            Id = 318,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et lue Set, Kek'ek lue ha'et",
            CorrectAnswer = "Light be with you, fire in heart",
            Hints = new List<string> { "Le'et = light", "Kek'ek = fire", "Combined blessings" },
            Variations = new List<string>(),
            Explanation = "Le'et lue Set, Kek'ek lue ha'et = Light be with you, fire in heart"
        },

        new Exercise
        {
            Id = 319,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "How many nature and elements vocabulary words have you learned?",
            CorrectAnswer = "16+",
            Hints = new List<string> { "All six elements", "Plus Earth", "Plus celestial and materials" },
            Variations = new List<string> { "16", "over 16" },
            Explanation = "You've learned 16+ nature and elements vocabulary words!"
        },

        new Exercise
        {
            Id = 320,
            LessonId = 32,
            Type = ExerciseType.Translation,
            Prompt = "Can you use elements literally and metaphorically?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Based on context", "Physical and spiritual", "Dual use" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - use elements literally and metaphorically based on context."
        },

        // ===========================================
        // LESSON 33: Emotions and Feelings
        // Cumulative Vocab: Previous + Vaar'aa, aamonaa, haa'kaa
        // ===========================================

        new Exercise
        {
            Id = 321,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vaar'aa",
            CorrectAnswer = "deep love",
            Hints = new List<string> { "Pronounced 'vahr-ah'", "Also devotion", "Spiritual love" },
            Variations = new List<string> { "devotion", "cherish" },
            Explanation = "Vaar'aa (vahr-ah) means 'deep love', 'devotion', or 'cherish'."
        },

        new Exercise
        {
            Id = 322,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: aamonaa",
            CorrectAnswer = "peace",
            Hints = new List<string> { "Pronounced 'ah-moh-nah'", "Also harmony", "Calm state" },
            Variations = new List<string> { "harmony", "calm" },
            Explanation = "aamonaa (ah-moh-nah) means 'peace', 'harmony', or 'calm'."
        },

        new Exercise
        {
            Id = 323,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: haa'kaa",
            CorrectAnswer = "joy",
            Hints = new List<string> { "Pronounced 'hah-kah'", "Also happiness", "Delight" },
            Variations = new List<string> { "happiness", "delight" },
            Explanation = "haa'kaa (hah-kah) means 'joy', 'happiness', or 'delight'."
        },

        new Exercise
        {
            Id = 324,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i Kiki",
            CorrectAnswer = "I feel love",
            Hints = new List<string> { "Mii = I", "ha'et = feel", "Kiki = love" },
            Variations = new List<string>(),
            Explanation = "Mii e' ha'et i Kiki = I feel love"
        },

        new Exercise
        {
            Id = 325,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Raast",
            CorrectAnswer = "They are happy",
            Hints = new List<string> { "Set = they", "Raast = good/happy", "Emotional state" },
            Variations = new List<string> { "He is happy", "She is happy" },
            Explanation = "Set e' Raast = They are happy"
        },

        new Exercise
        {
            Id = 326,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: ha'et raast",
            CorrectAnswer = "good feelings",
            Hints = new List<string> { "ha'et = feelings", "raast = good", "Happy heart" },
            Variations = new List<string> { "happy heart" },
            Explanation = "ha'et raast = good feelings (happy heart)"
        },

        new Exercise
        {
            Id = 327,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I feel peace",
            CorrectAnswer = "Mii e' ha'et i aamonaa",
            Hints = new List<string> { "Mii = I", "ha'et = feel", "aamonaa = peace" },
            Variations = new List<string>(),
            Explanation = "I feel peace = Mii e' ha'et i aamonaa"
        },

        new Exercise
        {
            Id = 328,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: ha'et maal",
            CorrectAnswer = "bad feelings",
            Hints = new List<string> { "ha'et = feelings", "maal = bad", "Sad heart" },
            Variations = new List<string> { "sad heart" },
            Explanation = "ha'et maal = bad feelings (sad heart)"
        },

        new Exercise
        {
            Id = 329,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "What is the center of spiritual life?",
            CorrectAnswer = "ha'et",
            Hints = new List<string> { "Heart", "Feelings", "Emotions" },
            Variations = new List<string> { "heart", "feelings" },
            Explanation = "ha'et (heart/feelings) is the center of spiritual life in Premortal culture."
        },

        new Exercise
        {
            Id = 330,
            LessonId = 33,
            Type = ExerciseType.Translation,
            Prompt = "Can emotions be subjects or objects?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Flexible usage", "Both roles", "Context determines" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - emotions can be subjects or objects in sentences."
        },

        // ===========================================
        // LESSON 34: Mental States and Wisdom
        // Cumulative Vocab: Previous + Naa't, Wil, Pensaa
        // ===========================================

        new Exercise
        {
            Id = 331,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa't",
            CorrectAnswer = "knowledge",
            Hints = new List<string> { "Pronounced 'naht'", "Also wisdom", "Spiritual knowing" },
            Variations = new List<string> { "wisdom", "understanding" },
            Explanation = "Naa't (naht) means 'knowledge', 'wisdom', or 'understanding'."
        },

        new Exercise
        {
            Id = 332,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wil",
            CorrectAnswer = "desire",
            Hints = new List<string> { "Pronounced 'weel'", "Also will", "What the mind wants" },
            Variations = new List<string> { "will", "want", "need" },
            Explanation = "Wil (weel) means 'desire', 'will', or 'need'."
        },

        new Exercise
        {
            Id = 333,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Pensaa",
            CorrectAnswer = "think",
            Hints = new List<string> { "Pronounced 'pen-sah'", "Also thought", "Mental process" },
            Variations = new List<string> { "thought", "consider" },
            Explanation = "Pensaa (pen-sah) means 'think', 'thought', or 'consider'."
        },

        new Exercise
        {
            Id = 334,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rue e' raast",
            CorrectAnswer = "The mind is good",
            Hints = new List<string> { "Rue = mind", "e' = is", "raast = good" },
            Variations = new List<string> { "Clear thinking" },
            Explanation = "Rue e' raast = The mind is good (clear thinking)"
        },

        new Exercise
        {
            Id = 335,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa't rey",
            CorrectAnswer = "great wisdom",
            Hints = new List<string> { "Naa't = wisdom", "rey = great", "Deep knowledge" },
            Variations = new List<string>(),
            Explanation = "Naa't rey = great wisdom"
        },

        new Exercise
        {
            Id = 336,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Wil i Naa't",
            CorrectAnswer = "I desire knowledge",
            Hints = new List<string> { "Mii = I", "Wil = desire", "Naa't = knowledge" },
            Variations = new List<string>(),
            Explanation = "Mii e' Wil i Naa't = I desire knowledge"
        },

        new Exercise
        {
            Id = 337,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They think good thoughts",
            CorrectAnswer = "Set e' Pensaa i raast",
            Hints = new List<string> { "Set = they", "Pensaa = think", "raast = good" },
            Variations = new List<string>(),
            Explanation = "They think good thoughts = Set e' Pensaa i raast"
        },

        new Exercise
        {
            Id = 338,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "What must balance in Premortal philosophy?",
            CorrectAnswer = "Rue and ha'et",
            Hints = new List<string> { "Mind and heart", "From the proverb", "Wisdom and passion" },
            Variations = new List<string> { "mind and heart", "Rue (mind) and ha'et (heart)" },
            Explanation = "Rue (mind) and ha'et (heart) must balance - passion and wisdom together."
        },

        new Exercise
        {
            Id = 339,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Can Rue be used as noun or verb?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Mind (noun)", "To lead (verb)", "Dual usage" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Rue is used as noun (mind) or verb (to lead)."
        },

        new Exercise
        {
            Id = 340,
            LessonId = 34,
            Type = ExerciseType.Translation,
            Prompt = "Does Naa't represent just facts?",
            CorrectAnswer = "no",
            Hints = new List<string> { "Spiritual wisdom", "Not just information", "Deep understanding" },
            Variations = new List<string> { "No" },
            Explanation = "No - Naa't represents spiritual wisdom, not just facts or information."
        },

        // ===========================================
        // LESSON 35: Power, Energy, and Strength
        // Cumulative Vocab: Previous + Elem (Innaar was in Lesson 31)
        // ===========================================

        new Exercise
        {
            Id = 341,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Elem",
            CorrectAnswer = "magic",
            Hints = new List<string> { "Pronounced 'eh-lehm'", "Mystical power", "Elemental magick" },
            Variations = new List<string> { "mystical", "mysterious" },
            Explanation = "Elem (eh-lehm) means 'magic', 'mystical', or 'mysterious'."
        },

        new Exercise
        {
            Id = 342,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Innaar rey",
            CorrectAnswer = "great power",
            Hints = new List<string> { "Innaar = power/energy", "rey = great", "Intense strength" },
            Variations = new List<string> { "great energy", "great strength" },
            Explanation = "Innaar rey = great power/energy"
        },

        new Exercise
        {
            Id = 343,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Elem lue ha'et",
            CorrectAnswer = "magic in the heart",
            Hints = new List<string> { "Elem = magic", "lue = in", "ha'et = heart" },
            Variations = new List<string>(),
            Explanation = "Elem lue ha'et = magic in the heart"
        },

        new Exercise
        {
            Id = 344,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i Innaar",
            CorrectAnswer = "I feel energy",
            Hints = new List<string> { "Mii = I", "ha'et = feel", "Innaar = energy/strength" },
            Variations = new List<string> { "I feel strength" },
            Explanation = "Mii e' ha'et i Innaar = I feel energy/strength"
        },

        new Exercise
        {
            Id = 345,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They have good power",
            CorrectAnswer = "Set e' Innaar raast",
            Hints = new List<string> { "Set = they", "Innaar = power", "raast = good" },
            Variations = new List<string>(),
            Explanation = "They have good power = Set e' Innaar raast"
        },

        new Exercise
        {
            Id = 346,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Does Elem connect to the Six Elements?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Elemental magick", "From Lessons 25-31", "Magical system" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Elem (magic) connects to the Six Elements from Lessons 25-31."
        },

        new Exercise
        {
            Id = 347,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Can Innaar mean energy, strength, or power?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Context dependent", "All three meanings", "Flexible word" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Innaar can mean energy, strength, or power depending on context."
        },

        new Exercise
        {
            Id = 348,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vaar'aa",
            CorrectAnswer = "deep love",
            Hints = new List<string> { "Spiritual love", "Also devotion", "Power through connection" },
            Variations = new List<string> { "devotion" },
            Explanation = "Vaar'aa = deep love (spiritual power through connection)"
        },

        new Exercise
        {
            Id = 349,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Is Innaar both physical and spiritual?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Dual nature", "Vitality and force", "Complete power" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Innaar is both physical vitality and spiritual force."
        },

        new Exercise
        {
            Id = 350,
            LessonId = 35,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek Le'et, Mii e' wok i raast!",
            CorrectAnswer = "For the Light, I work for good!",
            Hints = new List<string> { "Battle cry", "Expressing power", "Dedication" },
            Variations = new List<string> { "For the Light, I work for good" },
            Explanation = "Vek Le'et, Mii e' wok i raast! = For the Light, I work for good! (expressing spiritual power)"
        },

        // ===========================================
        // LESSON 36: Common Action Verbs: Daily Activities
        // Review lesson - reinforcing Wok, Het, lik'ek, Ve
        // ===========================================

        new Exercise
        {
            Id = 351,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Wok",
            CorrectAnswer = "I work",
            Hints = new List<string> { "Mii = I", "Wok = work", "Basic action" },
            Variations = new List<string> { "I do" },
            Explanation = "Mii e' Wok = I work (or I do)"
        },

        new Exercise
        {
            Id = 352,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Het i Naa't",
            CorrectAnswer = "They speak wisdom",
            Hints = new List<string> { "Set = they", "Het = speak", "Naa't = wisdom" },
            Variations = new List<string>(),
            Explanation = "Set e' Het i Naa't = They speak wisdom"
        },

        new Exercise
        {
            Id = 353,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los e' Lik'ek i Berrii",
            CorrectAnswer = "Person eats fruit",
            Hints = new List<string> { "Los = person", "Lik'ek = eat", "Berrii = fruit" },
            Variations = new List<string> { "People eat fruit" },
            Explanation = "Los e' Lik'ek i Berrii = Person eats fruit"
        },

        new Exercise
        {
            Id = 354,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Ve?",
            CorrectAnswer = "Do you sleep?",
            Hints = new List<string> { "Wvae = you", "Ve = sleep", "Question" },
            Variations = new List<string> { "Are you sleeping?", "Do you sleep", "Are you sleeping" },
            Explanation = "Wvae e' Ve? = Do you sleep?"
        },

        new Exercise
        {
            Id = 355,
            LessonId = 36,
            Type = ExerciseType.Grammar,
            Prompt = "Which particle comes before action verbs?",
            CorrectAnswer = "e'",
            GrammarOptions = new List<string>
            {
                "e'",
                "i",
                "a",
                "o"
            },
            Hints = new List<string> { "Verb marker", "After subject", "Mii e' Wok" },
            Explanation = "The particle 'e'' comes before action verbs (Mii e' Wok = I work)."
        },

        new Exercise
        {
            Id = 356,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Can Wok mean work, do, make, or create?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Most common verb", "Flexible meaning", "Context determines" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Wok can mean work, do, make, or create depending on context."
        },

        new Exercise
        {
            Id = 357,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I speak",
            CorrectAnswer = "Mii e' Het",
            Hints = new List<string> { "Mii = I", "e' = verb marker", "Het = speak" },
            Variations = new List<string>(),
            Explanation = "I speak = Mii e' Het"
        },

        new Exercise
        {
            Id = 358,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Can lik'ek be both verb and noun?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "To eat (verb)", "Food (noun)", "Dual use" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - lik'ek can be verb (to eat) or noun (food)."
        },

        new Exercise
        {
            Id = 359,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They sleep",
            CorrectAnswer = "Set e' Ve",
            Hints = new List<string> { "Set = they", "e' = verb marker", "Ve = sleep" },
            Variations = new List<string>(),
            Explanation = "They sleep = Set e' Ve"
        },

        new Exercise
        {
            Id = 360,
            LessonId = 36,
            Type = ExerciseType.Translation,
            Prompt = "Is Wok considered spiritual practice?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Not just labor", "Cultural value", "Spiritual dimension" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - Wok (work) is spiritual practice in Premortal culture, not just labor."
        },

        // ===========================================
        // LESSON 37: Movement and Action: Go, Come, Stay, Give, Take
        // Cumulative Vocab: Previous + Towo, Hir, Hek, Taebae, Ten
        // ===========================================

        new Exercise
        {
            Id = 361,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Towo",
            CorrectAnswer = "go",
            Hints = new List<string> { "Pronounced 'toh-woh'", "Also move or walk", "Movement verb" },
            Variations = new List<string> { "move", "walk", "travel" },
            Explanation = "Towo (toh-woh) means 'go', 'move', 'walk', or 'travel'."
        },

        new Exercise
        {
            Id = 362,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Hir",
            CorrectAnswer = "come",
            Hints = new List<string> { "Pronounced 'heer'", "Also arrive", "Approaching" },
            Variations = new List<string> { "arrive", "approach" },
            Explanation = "Hir (heer) means 'come', 'arrive', or 'approach'."
        },

        new Exercise
        {
            Id = 363,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Hek",
            CorrectAnswer = "stay",
            Hints = new List<string> { "Pronounced 'hehk'", "Also wait or remain", "Not moving" },
            Variations = new List<string> { "wait", "remain" },
            Explanation = "Hek (hehk) means 'stay', 'wait', or 'remain'."
        },

        new Exercise
        {
            Id = 364,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Taebae",
            CorrectAnswer = "give",
            Hints = new List<string> { "Pronounced 'tah-eh-bah-eh'", "Also put or place", "Transfer" },
            Variations = new List<string> { "put", "place" },
            Explanation = "Taebae (tah-eh-bah-eh) means 'give', 'put', or 'place'."
        },

        new Exercise
        {
            Id = 365,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ten",
            CorrectAnswer = "take",
            Hints = new List<string> { "Pronounced 'tehn'", "Also get or receive", "Acquiring" },
            Variations = new List<string> { "get", "receive" },
            Explanation = "Ten (tehn) means 'take', 'get', or 'receive'."
        },

        new Exercise
        {
            Id = 366,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Towo i Ert",
            CorrectAnswer = "I walk the land",
            Hints = new List<string> { "Mii = I", "Towo = walk", "Ert = land" },
            Variations = new List<string>(),
            Explanation = "Mii e' Towo i Ert = I walk the land"
        },

        new Exercise
        {
            Id = 367,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Hir Tel Mii",
            CorrectAnswer = "They come with me",
            Hints = new List<string> { "Set = they", "Hir = come", "Tel Mii = with me" },
            Variations = new List<string>(),
            Explanation = "Set e' Hir Tel Mii = They come with me"
        },

        new Exercise
        {
            Id = 368,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I give fruit with them",
            CorrectAnswer = "Mii e' Taebae i Berrii Tel Set",
            Hints = new List<string> { "Taebae = give", "Berrii = fruit", "Tel Set = with them" },
            Variations = new List<string>(),
            Explanation = "I give fruit with them = Mii e' Taebae i Berrii Tel Set"
        },

        new Exercise
        {
            Id = 369,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Ten i Naa't",
            CorrectAnswer = "They receive wisdom",
            Hints = new List<string> { "Set = they", "Ten = receive/take", "Naa't = wisdom" },
            Variations = new List<string> { "They take wisdom" },
            Explanation = "Set e' Ten i Naa't = They receive wisdom"
        },

        new Exercise
        {
            Id = 370,
            LessonId = 37,
            Type = ExerciseType.Translation,
            Prompt = "What does Towo (walk) represent spiritually?",
            CorrectAnswer = "life's path",
            Hints = new List<string> { "Spiritual journey", "Het'kaa raast", "Walk the good path" },
            Variations = new List<string> { "life's path", "spiritual journey" },
            Explanation = "Towo (walk) represents life's path - spiritual journey."
        },

        // ===========================================
        // LESSON 38: Perception: See, Hear, and Feel
        // Review lesson - reinforcing vaer, ii'ee, ha'et
        // ===========================================

        new Exercise
        {
            Id = 371,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Vaer i Le'et",
            CorrectAnswer = "I see the sun",
            Hints = new List<string> { "Mii = I", "Vaer = see", "Le'et = sun" },
            Variations = new List<string>(),
            Explanation = "Mii e' Vaer i Le'et = I see the sun"
        },

        new Exercise
        {
            Id = 372,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' ii'ee i Het",
            CorrectAnswer = "They listen to speech",
            Hints = new List<string> { "Set = they", "ii'ee = listen", "Het = speech" },
            Variations = new List<string>(),
            Explanation = "Set e' ii'ee i Het = They listen to speech"
        },

        new Exercise
        {
            Id = 373,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i Krii",
            CorrectAnswer = "I feel cold",
            Hints = new List<string> { "Mii = I", "ha'et = feel", "Krii = cold" },
            Variations = new List<string>(),
            Explanation = "Mii e' ha'et i Krii = I feel cold"
        },

        new Exercise
        {
            Id = 374,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Do you see the moon?",
            CorrectAnswer = "Wvae e' Vaer i Strae'aa?",
            Hints = new List<string> { "Wvae = you", "Vaer = see", "Strae'aa = moon" },
            Variations = new List<string> { "Wvae e' Vaer i Strae'aa" },
            Explanation = "Do you see the moon? = Wvae e' Vaer i Strae'aa?"
        },

        new Exercise
        {
            Id = 375,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los e' ha'et i Kiki",
            CorrectAnswer = "Person feels love",
            Hints = new List<string> { "Los = person", "ha'et = feel", "Kiki = love" },
            Variations = new List<string> { "People feel love" },
            Explanation = "Los e' ha'et i Kiki = Person feels love"
        },

        new Exercise
        {
            Id = 376,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "What does Vaer mean spiritually?",
            CorrectAnswer = "seeing truth",
            Hints = new List<string> { "Beyond physical sight", "Perceiving truth", "Spiritual awareness" },
            Variations = new List<string> { "perceiving truth", "spiritual seeing" },
            Explanation = "Vaer means seeing truth beyond physical sight - spiritual perception."
        },

        new Exercise
        {
            Id = 377,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "What does ii'ee represent spiritually?",
            CorrectAnswer = "hearing divine wisdom",
            Hints = new List<string> { "Active listening", "Not passive hearing", "Spiritual practice" },
            Variations = new List<string> { "listening to wisdom", "divine hearing" },
            Explanation = "ii'ee represents hearing divine wisdom - active listening, not passive hearing."
        },

        new Exercise
        {
            Id = 378,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I listen to wisdom",
            CorrectAnswer = "Mii e' ii'ee i Naa't",
            Hints = new List<string> { "Mii = I", "ii'ee = listen", "Naa't = wisdom" },
            Variations = new List<string>(),
            Explanation = "I listen to wisdom = Mii e' ii'ee i Naa't"
        },

        new Exercise
        {
            Id = 379,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Can ha'et be noun and verb?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Feelings (noun)", "To feel (verb)", "Dual usage" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - ha'et works as noun (feelings) or verb (to feel)."
        },

        new Exercise
        {
            Id = 380,
            LessonId = 38,
            Type = ExerciseType.Translation,
            Prompt = "Is perception spiritual awareness in Premortal?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Beyond physical senses", "Spiritual forces", "Deep connection" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - perception is spiritual awareness, connecting senses to spiritual forces."
        },

        // ===========================================
        // LESSON 39: Expressing Emotions: Complex Emotional Sentences
        // Review lesson - repetition and interjections
        // ===========================================

        new Exercise
        {
            Id = 381,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' ha'et i Kiki kiki",
            CorrectAnswer = "I feel really deep love",
            Hints = new List<string> { "Repetition intensifies", "kiki kiki = really love", "Emphasis" },
            Variations = new List<string> { "I feel very deep love" },
            Explanation = "Mii e' ha'et i Kiki kiki = I feel really deep love (repetition intensifies)"
        },

        new Exercise
        {
            Id = 382,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: aaw! Set e' Maal",
            CorrectAnswer = "Oh! They are sad",
            Hints = new List<string> { "aaw = oh", "Interjection", "Set e' Maal = they are sad" },
            Variations = new List<string>(),
            Explanation = "aaw! Set e' Maal = Oh! They are sad"
        },

        new Exercise
        {
            Id = 383,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raast! Mii e' ha'et i haa'kaa",
            CorrectAnswer = "Good! I feel joy",
            Hints = new List<string> { "Raast! = Good!", "haa'kaa = joy", "Interjection + sentence" },
            Variations = new List<string>(),
            Explanation = "Raast! Mii e' ha'et i haa'kaa = Good! I feel joy"
        },

        new Exercise
        {
            Id = 384,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Wil i Vaar'aa",
            CorrectAnswer = "They desire deep love",
            Hints = new List<string> { "Set = they", "Wil = desire", "Vaar'aa = deep love" },
            Variations = new List<string>(),
            Explanation = "Set e' Wil i Vaar'aa = They desire deep love"
        },

        new Exercise
        {
            Id = 385,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I am very happy",
            CorrectAnswer = "Mii e' Raast raast",
            Hints = new List<string> { "Mii = I", "raast raast = very good/happy", "Repetition" },
            Variations = new List<string>(),
            Explanation = "I am very happy = Mii e' Raast raast"
        },

        new Exercise
        {
            Id = 386,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Pensaa i ha'et raast",
            CorrectAnswer = "I think happy thoughts",
            Hints = new List<string> { "Pensaa = think", "ha'et raast = good feelings", "Mental emotion" },
            Variations = new List<string> { "I think good feelings" },
            Explanation = "Mii e' Pensaa i ha'et raast = I think happy thoughts"
        },

        new Exercise
        {
            Id = 387,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rue maal, ha'et raast",
            CorrectAnswer = "Mind is bad, heart is good",
            Hints = new List<string> { "Conflicted feelings", "Rue = mind", "ha'et = heart" },
            Variations = new List<string>(),
            Explanation = "Rue maal, ha'et raast = Mind is bad, heart is good (conflicted feelings)"
        },

        new Exercise
        {
            Id = 388,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They speak with love",
            CorrectAnswer = "Set e' Het Tel Kiki",
            Hints = new List<string> { "Set = they", "Het = speak", "Tel Kiki = with love" },
            Variations = new List<string>(),
            Explanation = "They speak with love = Set e' Het Tel Kiki"
        },

        new Exercise
        {
            Id = 389,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "Is hiding emotions seen as dishonest?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Direct expression valued", "Authenticity", "Cultural value" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - hiding emotions is seen as dishonest; direct expression is valued."
        },

        new Exercise
        {
            Id = 390,
            LessonId = 39,
            Type = ExerciseType.Translation,
            Prompt = "How do you intensify emotions in Premortal?",
            CorrectAnswer = "repetition",
            Hints = new List<string> { "kiki kiki", "raast raast", "2-3 times" },
            Variations = new List<string> { "repeat words", "through repetition" },
            Explanation = "Intensify emotions through repetition (kiki kiki = really love)."
        },

        // ===========================================
        // LESSON 40: Practice: Emotions and Actions in Complex Sentences
        // Comprehensive review lesson
        // ===========================================

        new Exercise
        {
            Id = 391,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Wok Tel Kiki",
            CorrectAnswer = "I work with love",
            Hints = new List<string> { "Mii = I", "Wok = work", "Tel Kiki = with love" },
            Variations = new List<string>(),
            Explanation = "Mii e' Wok Tel Kiki = I work with love"
        },

        new Exercise
        {
            Id = 392,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Het i Naa't Tel ha'et raast",
            CorrectAnswer = "They speak wisdom with good feelings",
            Hints = new List<string> { "Set = they", "Naa't = wisdom", "ha'et raast = good feelings" },
            Variations = new List<string>(),
            Explanation = "Set e' Het i Naa't Tel ha'et raast = They speak wisdom with good feelings"
        },

        new Exercise
        {
            Id = 393,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Vaer i Le'et, Mii e' ha'et i Raast",
            CorrectAnswer = "I see the sun, I feel happy",
            Hints = new List<string> { "Two clauses", "Vaer = see", "ha'et i Raast = feel happy" },
            Variations = new List<string>(),
            Explanation = "Mii e' Vaer i Le'et, Mii e' ha'et i Raast = I see the sun, I feel happy"
        },

        new Exercise
        {
            Id = 394,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I walk the land for the Light",
            CorrectAnswer = "Mii e' Towo i Ert Vek Le'et",
            Hints = new List<string> { "Towo = walk", "Ert = land", "Vek Le'et = for the Light" },
            Variations = new List<string>(),
            Explanation = "I walk the land for the Light = Mii e' Towo i Ert Vek Le'et"
        },

        new Exercise
        {
            Id = 395,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: aaw! Raa'maa e' Ve, Los sil e' Kiki kiki",
            CorrectAnswer = "Oh! Parent sleeps, young person loves deeply",
            Hints = new List<string> { "aaw = oh", "Raa'maa = parent", "Kiki kiki = really love" },
            Variations = new List<string> { "Oh! Parent sleeps, young people love deeply", "Oh! Parent sleeps, small person loves deeply", "Oh! Parent sleeps, small people love deeply" },
            Explanation = "aaw! Raa'maa e' Ve, Los sil e' Kiki kiki = Oh! Parent sleeps, young person loves deeply"
        },

        new Exercise
        {
            Id = 396,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Set e' Wil i Naa't, Mii e' Taebae i Naa't Tel Set",
            CorrectAnswer = "They desire wisdom, I give wisdom with them",
            Hints = new List<string> { "Set = they", "Wil = desire", "Taebae = give" },
            Variations = new List<string>(),
            Explanation = "Set e' Wil i Naa't, Mii e' Taebae i Naa't Tel Set = They desire wisdom, I give wisdom with them"
        },

        new Exercise
        {
            Id = 397,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I walk with love in my heart",
            CorrectAnswer = "Mii e' Towo Tel Kiki lue Mii ha'et",
            Hints = new List<string> { "Towo = walk", "Kiki lue ha'et = love in heart", "Mii = my" },
            Variations = new List<string>(),
            Explanation = "I walk with love in my heart = Mii e' Towo Tel Kiki lue Mii ha'et"
        },

        new Exercise
        {
            Id = 398,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "How many emotions and mental state vocabulary words have you learned?",
            CorrectAnswer = "19+",
            Hints = new List<string> { "Emotions", "Mental states", "Many words" },
            Variations = new List<string> { "19", "over 19" },
            Explanation = "You've learned 19+ emotions and mental state vocabulary words!"
        },

        new Exercise
        {
            Id = 399,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "How many common action verbs have you learned?",
            CorrectAnswer = "13+",
            Hints = new List<string> { "Work, speak, eat", "Movement, perception", "Daily activities" },
            Variations = new List<string> { "13", "over 13" },
            Explanation = "You've learned 13+ common action verbs!"
        },

        new Exercise
        {
            Id = 400,
            LessonId = 40,
            Type = ExerciseType.Translation,
            Prompt = "Can you now express feelings, thoughts, and activities?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Complete vocabulary", "Emotions, mind, actions", "Comprehensive expression" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - you can now express feelings, thoughts, and describe activities in Premortal!"
        },

        // ===========================================
        // LESSON 41: Complex Sentences: Combining All Grammar
        // Cumulative Vocab: Previous + Sol, Key'sol, Dae, Thense, Besat, Wil'dae, Rosu
        // ===========================================

        new Exercise
        {
            Id = 401,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Sol",
            CorrectAnswer = "but",
            Hints = new List<string> { "Pronounced 'sohl'", "Shows contrast", "Also means however" },
            Variations = new List<string> { "however" },
            Explanation = "Sol (sohl) means 'but' or 'however' - shows contrast between ideas."
        },

        new Exercise
        {
            Id = 402,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'sol",
            CorrectAnswer = "or",
            Hints = new List<string> { "Pronounced 'keh-sohl'", "Shows alternative", "Choice between options" },
            Variations = new List<string> { "alternative" },
            Explanation = "Key'sol (keh-sohl) means 'or' - presents alternatives."
        },

        new Exercise
        {
            Id = 403,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Dae",
            CorrectAnswer = "if",
            Hints = new List<string> { "Pronounced 'dah-eh'", "Conditional marker", "Introduces condition" },
            Variations = new List<string> { "conditional" },
            Explanation = "Dae (dah-eh) means 'if' - introduces conditional clauses."
        },

        new Exercise
        {
            Id = 404,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Thense",
            CorrectAnswer = "then",
            Hints = new List<string> { "Pronounced 'thehn-seh'", "Shows consequence", "Result of condition" },
            Variations = new List<string> { "consequence" },
            Explanation = "Thense (thehn-seh) means 'then' - shows consequence in if-then statements."
        },

        new Exercise
        {
            Id = 405,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Besat",
            CorrectAnswer = "when",
            Hints = new List<string> { "Pronounced 'beh-saht'", "Time conditional", "When something happens" },
            Variations = new List<string> { "time conditional" },
            Explanation = "Besat (beh-saht) means 'when' - temporal conditional."
        },

        new Exercise
        {
            Id = 406,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wil'dae",
            CorrectAnswer = "until",
            Hints = new List<string> { "Pronounced 'weel-dah-eh'", "Endpoint marker", "Up to a point" },
            Variations = new List<string> { "endpoint" },
            Explanation = "Wil'dae (weel-dah-eh) means 'until' - marks temporal endpoint."
        },

        new Exercise
        {
            Id = 407,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rosu",
            CorrectAnswer = "home",
            Hints = new List<string> { "Pronounced 'roh-soo'", "Also house or dwelling", "Where you live" },
            Variations = new List<string> { "house", "dwelling" },
            Explanation = "Rosu (roh-soo) means 'home', 'house', or 'dwelling'."
        },

        new Exercise
        {
            Id = 408,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Towo i Ert, sol Set e' Hek lue Rosu",
            CorrectAnswer = "I walk the land, but they stay at home",
            Hints = new List<string> { "Mii e' Towo = I walk", "sol = but", "Set e' Hek = they stay" },
            Variations = new List<string>(),
            Explanation = "Mii e' Towo i Ert, sol Set e' Hek lue Rosu = I walk the land, but they stay at home"
        },

        new Exercise
        {
            Id = 409,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Dae Wvae e' Het i Naa't, thense Mii e' ii'ee",
            CorrectAnswer = "If you speak wisdom, then I listen",
            Hints = new List<string> { "Dae = if", "thense = then", "Conditional statement" },
            Variations = new List<string>(),
            Explanation = "Dae Wvae e' Het i Naa't, thense Mii e' ii'ee = If you speak wisdom, then I listen"
        },

        new Exercise
        {
            Id = 410,
            LessonId = 41,
            Type = ExerciseType.Translation,
            Prompt = "What pattern is used for if-then statements?",
            CorrectAnswer = "Dae...thense",
            Hints = new List<string> { "Dae = if", "thense = then", "Conditional consequence" },
            Variations = new List<string> { "Dae ... thense" },
            Explanation = "Use Dae...thense for conditionals (if...then): Dae [condition], thense [result]"
        },

        // ===========================================
        // LESSON 42: Proverbs and Traditional Sayings
        // Cumulative Vocab: Previous + Het'kaa, Mune
        // ===========================================

        new Exercise
        {
            Id = 411,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het'kaa",
            CorrectAnswer = "path",
            Hints = new List<string> { "Pronounced 'heht-kah'", "Also road or way", "Life's journey" },
            Variations = new List<string> { "road", "way" },
            Explanation = "Het'kaa (heht-kah) means 'path', 'road', or 'way'."
        },

        new Exercise
        {
            Id = 412,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mune",
            CorrectAnswer = "all",
            Hints = new List<string> { "Pronounced 'moo-neh'", "Also whole or every", "Complete totality" },
            Variations = new List<string> { "whole", "every" },
            Explanation = "Mune (moo-neh) means 'all', 'whole', or 'every'."
        },

        new Exercise
        {
            Id = 413,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het'kaa raast, lue Rue",
            CorrectAnswer = "Walk the good path, in mind",
            Hints = new List<string> { "Het'kaa = path", "raast = good", "Famous proverb" },
            Variations = new List<string> { "Good path, in mind" },
            Explanation = "Het'kaa raast, lue Rue = Walk the good path, in mind (farewell blessing)"
        },

        new Exercise
        {
            Id = 414,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et e' rey, Kesh e' rey",
            CorrectAnswer = "Light is great, Darkness is great",
            Hints = new List<string> { "Le'et = light", "Kesh = darkness", "Balance proverb" },
            Variations = new List<string>(),
            Explanation = "Le'et e' rey, Kesh e' rey = Light is great, Darkness is great (both are powerful; balance is key)"
        },

        new Exercise
        {
            Id = 415,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa't lue Aar'aa, Innaar lue Ert",
            CorrectAnswer = "Wisdom in air, Strength in earth",
            Hints = new List<string> { "Naa't = wisdom", "Innaar = strength", "Dual sources" },
            Variations = new List<string> { "Wisdom in soul, Strength in earth" },
            Explanation = "Naa't lue Aar'aa, Innaar lue Ert = Wisdom in air/soul, Strength in earth (spiritual and physical)"
        },

        new Exercise
        {
            Id = 416,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tel Kiki, Mune e' raast",
            CorrectAnswer = "With love, all is good",
            Hints = new List<string> { "Tel = with", "Kiki = love", "Mune = all" },
            Variations = new List<string>(),
            Explanation = "Tel Kiki, Mune e' raast = With love, all is good (love transforms everything)"
        },

        new Exercise
        {
            Id = 417,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Do proverbs often omit particles?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Poetic brevity", "Compressed wisdom", "Artistic expression" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - proverbs often omit particles for poetic brevity."
        },

        new Exercise
        {
            Id = 418,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "What structure do proverbs use?",
            CorrectAnswer = "parallelism",
            Hints = new List<string> { "A lue X, B lue Y", "Mirrored structure", "Balanced phrases" },
            Variations = new List<string> { "parallel structure" },
            Explanation = "Proverbs use parallelism: A lue X, B lue Y (e.g., Kek'ek lue ha'et, Kesh lue Rue)"
        },

        new Exercise
        {
            Id = 419,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Fire in heart, shadow in mind",
            CorrectAnswer = "Kek'ek lue ha'et, Kesh lue Rue",
            Hints = new List<string> { "Kek'ek = fire", "Kesh = shadow", "Most famous proverb" },
            Variations = new List<string>(),
            Explanation = "Fire in heart, shadow in mind = Kek'ek lue ha'et, Kesh lue Rue"
        },

        new Exercise
        {
            Id = 420,
            LessonId = 42,
            Type = ExerciseType.Translation,
            Prompt = "Are proverbs part of oral tradition?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Passed down through generations", "Ancestral knowledge", "Spiritual practice" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - proverbs are the heart of Premortal oral tradition, passed down through generations."
        },

        // ===========================================
        // LESSON 43: Spiritual Phrases and Blessings
        // Cumulative Vocab: Previous + Het'maa, Maa, Maa'raast, Maa'vik, Saewy, Kol'naa, Vwr'mem, en
        // ===========================================

        new Exercise
        {
            Id = 421,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het'maa",
            CorrectAnswer = "prayer",
            Hints = new List<string> { "Pronounced 'heht-mah'", "Communion with divine", "Spiritual communication" },
            Variations = new List<string> { "communion" },
            Explanation = "Het'maa (heht-mah) means 'prayer' or 'communion with divine'."
        },

        new Exercise
        {
            Id = 422,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maa",
            CorrectAnswer = "god",
            Hints = new List<string> { "Pronounced 'mah'", "Also deity or spirit", "Divine being" },
            Variations = new List<string> { "deity", "spirit" },
            Explanation = "Maa (mah) means 'god', 'deity', or 'spirit'."
        },

        new Exercise
        {
            Id = 423,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maa'raast",
            CorrectAnswer = "blessing",
            Hints = new List<string> { "Pronounced 'mah-rahst'", "Divine favor", "From Maa + raast" },
            Variations = new List<string> { "divine favor" },
            Explanation = "Maa'raast (mah-rahst) means 'blessing' or 'divine favor'."
        },

        new Exercise
        {
            Id = 424,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maa'vik",
            CorrectAnswer = "sacred",
            Hints = new List<string> { "Pronounced 'mah-veek'", "Also holy or divine", "Set apart" },
            Variations = new List<string> { "holy", "divine" },
            Explanation = "Maa'vik (mah-veek) means 'sacred', 'holy', or 'divine'."
        },

        new Exercise
        {
            Id = 425,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Saewy",
            CorrectAnswer = "ritual",
            Hints = new List<string> { "Pronounced 'sah-wee'", "Also ceremony", "Sacred practice" },
            Variations = new List<string> { "ceremony" },
            Explanation = "Saewy (sah-wee) means 'ritual' or 'ceremony'."
        },

        new Exercise
        {
            Id = 426,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kol'naa",
            CorrectAnswer = "symbol",
            Hints = new List<string> { "Pronounced 'kohl-nah'", "Also sign", "Representation" },
            Variations = new List<string> { "sign" },
            Explanation = "Kol'naa (kohl-nah) means 'symbol' or 'sign'."
        },

        new Exercise
        {
            Id = 427,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vwr'mem",
            CorrectAnswer = "tradition",
            Hints = new List<string> { "Pronounced 'vvr-mehm'", "Also custom", "Ancestral practices" },
            Variations = new List<string> { "custom" },
            Explanation = "Vwr'mem (vvr-mehm) means 'tradition' or 'custom'."
        },

        new Exercise
        {
            Id = 428,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: en",
            CorrectAnswer = "and",
            Hints = new List<string> { "Pronounced 'ehn'", "Conjunction", "Connects ideas" },
            Variations = new List<string>(),
            Explanation = "en (ehn) means 'and' - connects words and clauses."
        },

        new Exercise
        {
            Id = 429,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kiki en aamonaa",
            CorrectAnswer = "Love and peace",
            Hints = new List<string> { "Kiki = love", "en = and", "aamonaa = peace" },
            Variations = new List<string>(),
            Explanation = "Kiki en aamonaa = Love and peace (blessing for unity)"
        },

        new Exercise
        {
            Id = 430,
            LessonId = 43,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maa'raast lue Mune Los",
            CorrectAnswer = "Blessing on all people",
            Hints = new List<string> { "Maa'raast = blessing", "Mune = all", "Los = people" },
            Variations = new List<string> { "Blessing on all person" },
            Explanation = "Maa'raast lue Mune Los = Blessing on all people"
        },

        // ===========================================
        // LESSON 44: Battle Cries and Cultural Expressions
        // Cumulative Vocab: Previous + Bravek, Ferek, Angrek, Lirmaa'towo, Simaa'towo, Lue'siit, Lue'vwr, Om'tel, Kill'en, Un, naa, yaa
        // ===========================================

        new Exercise
        {
            Id = 431,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Bravek",
            CorrectAnswer = "courage",
            Hints = new List<string> { "Pronounced 'brah-vehk'", "Also brave or bold", "Facing fear" },
            Variations = new List<string> { "brave", "bold" },
            Explanation = "Bravek (brah-vehk) means 'courage', 'brave', or 'bold'."
        },

        new Exercise
        {
            Id = 432,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ferek",
            CorrectAnswer = "fear",
            Hints = new List<string> { "Pronounced 'feh-rehk'", "Also dread", "Apprehension" },
            Variations = new List<string> { "dread", "apprehension" },
            Explanation = "Ferek (feh-rehk) means 'fear', 'dread', or 'apprehension'."
        },

        new Exercise
        {
            Id = 433,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Angrek",
            CorrectAnswer = "anger",
            Hints = new List<string> { "Pronounced 'ahn-grehk'", "Also rage or fury", "Intense emotion" },
            Variations = new List<string> { "rage", "fury" },
            Explanation = "Angrek (ahn-grehk) means 'anger', 'rage', or 'fury'."
        },

        new Exercise
        {
            Id = 434,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Lirmaa'towo",
            CorrectAnswer = "forward",
            Hints = new List<string> { "Pronounced 'leer-mah-toh-woh'", "Also ahead", "Moving front" },
            Variations = new List<string> { "ahead" },
            Explanation = "Lirmaa'towo (leer-mah-toh-woh) means 'forward' or 'ahead'."
        },

        new Exercise
        {
            Id = 435,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Kill'en",
            CorrectAnswer = "fight",
            Hints = new List<string> { "Pronounced 'keel-ehn'", "Also conflict or battle", "Combat" },
            Variations = new List<string> { "conflict", "battle" },
            Explanation = "Kill'en (keel-ehn) means 'fight', 'conflict', or 'battle'."
        },

        new Exercise
        {
            Id = 436,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Un",
            CorrectAnswer = "one",
            Hints = new List<string> { "Pronounced 'oon'", "Also single or alone", "Unity" },
            Variations = new List<string> { "single", "alone" },
            Explanation = "Un (oon) means 'one', 'single', or 'alone'."
        },

        new Exercise
        {
            Id = 437,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Innaar rey! Bravek rey!",
            CorrectAnswer = "Great strength! Great courage!",
            Hints = new List<string> { "Innaar = strength", "Bravek = courage", "Battle cry" },
            Variations = new List<string> { "Great strength Great courage" },
            Explanation = "Innaar rey! Bravek rey! = Great strength! Great courage! (battle cry)"
        },

        new Exercise
        {
            Id = 438,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Angrek naa, Bravek yaa!",
            CorrectAnswer = "Anger no, Courage yes!",
            Hints = new List<string> { "Angrek = anger", "naa = no", "Bravek = courage", "yaa = yes" },
            Variations = new List<string> { "Anger no, Courage yes" },
            Explanation = "Angrek naa, Bravek yaa! = Anger no, Courage yes! (warrior expression)"
        },

        new Exercise
        {
            Id = 439,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mune e' Un!",
            CorrectAnswer = "All are one!",
            Hints = new List<string> { "Mune = all", "Un = one", "Unity expression" },
            Variations = new List<string> { "All are one" },
            Explanation = "Mune e' Un! = All are one! (unity rallying cry)"
        },

        new Exercise
        {
            Id = 440,
            LessonId = 44,
            Type = ExerciseType.Translation,
            Prompt = "Do battle cries affirm spiritual values?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "Not bloodlust", "Fighting for community", "Courage over fear" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - battle cries affirm spiritual values and unity, fighting for community not personal glory."
        },

        // ===========================================
        // LESSON 45: Comprehensive Review: Master All Categories
        // Cumulative Vocab: Previous + Vek'rue, Nevwae, Yaamo, Mem'rii, Saavi'naa, prii
        // ===========================================

        new Exercise
        {
            Id = 441,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek'rue",
            CorrectAnswer = "purpose",
            Hints = new List<string> { "Pronounced 'vehk-roo-eh'", "Also reason", "Why something exists" },
            Variations = new List<string> { "reason" },
            Explanation = "Vek'rue (vehk-roo-eh) means 'purpose' or 'reason'."
        },

        new Exercise
        {
            Id = 442,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nevwae",
            CorrectAnswer = "new",
            Hints = new List<string> { "Pronounced 'nehv-wah-eh'", "Also fresh", "Not old" },
            Variations = new List<string> { "fresh" },
            Explanation = "Nevwae (nehv-wah-eh) means 'new' or 'fresh'."
        },

        new Exercise
        {
            Id = 443,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Yaamo",
            CorrectAnswer = "word",
            Hints = new List<string> { "Pronounced 'yah-moh'", "Also name or language", "Spoken expression" },
            Variations = new List<string> { "name", "language" },
            Explanation = "Yaamo (yah-moh) means 'word', 'name', or 'language'."
        },

        new Exercise
        {
            Id = 444,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mem'rii",
            CorrectAnswer = "remember",
            Hints = new List<string> { "Pronounced 'mehm-ree'", "Also recall", "Bring to mind" },
            Variations = new List<string> { "recall" },
            Explanation = "Mem'rii (mehm-ree) means 'remember' or 'recall'."
        },

        new Exercise
        {
            Id = 445,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Saavi'naa",
            CorrectAnswer = "lesson",
            Hints = new List<string> { "Pronounced 'sah-vee-nah'", "Also teaching", "Unit of learning" },
            Variations = new List<string> { "teaching" },
            Explanation = "Saavi'naa (sah-vee-nah) means 'lesson' or 'teaching'."
        },

        new Exercise
        {
            Id = 446,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: prii",
            CorrectAnswer = "now",
            Hints = new List<string> { "Pronounced 'pree'", "Present moment", "Currently" },
            Variations = new List<string> { "currently" },
            Explanation = "prii (pree) means 'now' - present moment."
        },

        new Exercise
        {
            Id = 447,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "What is the basic sentence structure in Premortal?",
            CorrectAnswer = "SVO",
            Hints = new List<string> { "Subject e' Verb i Object", "Subject-Verb-Object", "Basic pattern" },
            Variations = new List<string> { "Subject-Verb-Object", "Subject e' Verb i Object" },
            Explanation = "The basic sentence structure is SVO: Subject e' Verb i Object"
        },

        new Exercise
        {
            Id = 448,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "How many vocabulary words have you learned by Lesson 45?",
            CorrectAnswer = "238+",
            Hints = new List<string> { "Over 200 words", "7 thematic categories", "Comprehensive vocabulary" },
            Variations = new List<string> { "238", "over 238", "over 200" },
            Explanation = "You have learned 238+ vocabulary words across 7 thematic categories!"
        },

        new Exercise
        {
            Id = 449,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek Naa't, Vek Innaar, Vek Le'et! Mune e' Un!",
            CorrectAnswer = "For wisdom, for strength, for light! All are one!",
            Hints = new List<string> { "Triple dedication", "Vek = for", "Unity expression" },
            Variations = new List<string> { "For wisdom, for strength, for light All are one" },
            Explanation = "Vek Naa't, Vek Innaar, Vek Le'et! Mune e' Un! = For wisdom, for strength, for light! All are one!"
        },

        new Exercise
        {
            Id = 450,
            LessonId = 45,
            Type = ExerciseType.Translation,
            Prompt = "Can you now construct complex sentences with conditionals and causation?",
            CorrectAnswer = "yes",
            Hints = new List<string> { "All grammar mastered", "Multiple clauses", "Full fluency" },
            Variations = new List<string> { "Yes" },
            Explanation = "Yes - you can now construct complex sentences with conditionals, causation, and express spiritual concepts!"
        },

        // ===========================================
        // LESSON 46: Essential Numbers: Counting Three to Ten
        // New vocabulary: Tri, Fov, Fiv, Siks, Lev, Aet, Nien, Den
        // Cumulative: All vocabulary from Lessons 1-45 + new numbers
        // ===========================================

        new Exercise
        {
            Id = 451,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tri",
            CorrectAnswer = "three",
            Hints = new List<string> { "Pronounced 'tree'", "The number after two", "Count: Un, Tut, ?" },
            Variations = new List<string> { "3" },
            Explanation = "Tri (tree) means 'three' or '3' - the third number in Premortal counting."
        },

        new Exercise
        {
            Id = 452,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Siks",
            CorrectAnswer = "six",
            Hints = new List<string> { "Pronounced 'seeks'", "The MOST SACRED number", "Represents the Six Elements" },
            Variations = new List<string> { "6" },
            Explanation = "Siks (seeks) means 'six' or '6' - the most sacred number representing the Six Elements."
        },

        new Exercise
        {
            Id = 453,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Lev",
            CorrectAnswer = "seven",
            Hints = new List<string> { "Pronounced 'lehv'", "The number after Siks", "Represents the Seven Elements (including Earth)" },
            Variations = new List<string> { "7" },
            Explanation = "Lev (lehv) means 'seven' or '7' - represents all seven elements including sacred Earth."
        },

        new Exercise
        {
            Id = 454,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I have five books",
            CorrectAnswer = "Mii e' Ten i Fiv Im'tae",
            Hints = new List<string> { "Fiv = five", "Ten = take/have", "Im'tae = book" },
            Variations = new List<string>(),
            Explanation = "Mii e' Ten i Fiv Im'tae = I have five books. Numbers can modify nouns for quantity."
        },

        new Exercise
        {
            Id = 455,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Six elements",
            CorrectAnswer = "Siks Elem",
            Hints = new List<string> { "Siks = six", "Elem = element", "Number can follow noun for emphasis" },
            Variations = new List<string> { "Elem Siks" },
            Explanation = "Siks Elem = Six elements. The sacred number six represents cosmic completeness."
        },

        new Exercise
        {
            Id = 456,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Vaer i Aet Tss",
            CorrectAnswer = "I see eight birds",
            Hints = new List<string> { "Aet = eight", "Vaer = see", "Tss = bird" },
            Variations = new List<string>(),
            Explanation = "Mii e' Vaer i Aet Tss = I see eight birds. Numbers modify nouns for counting."
        },

        new Exercise
        {
            Id = 457,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los Den e' Towo",
            CorrectAnswer = "Ten people go",
            Hints = new List<string> { "Den = ten", "Los = person/people", "Towo = go" },
            Variations = new List<string> { "Ten person go" },
            Explanation = "Los Den e' Towo = Ten people go. Den (dehn) is the number ten."
        },

        new Exercise
        {
            Id = 458,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Fov",
            CorrectAnswer = "four",
            Hints = new List<string> { "Pronounced 'fohv'", "Between three and five", "Tri, ?, Fiv" },
            Variations = new List<string> { "4" },
            Explanation = "Fov (fohv) means 'four' or '4' - the fourth number."
        },

        new Exercise
        {
            Id = 459,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nien",
            CorrectAnswer = "nine",
            Hints = new List<string> { "Pronounced 'nee-ehn'", "Between Aet and Den", "The ninth number" },
            Variations = new List<string> { "9" },
            Explanation = "Nien (nee-ehn) means 'nine' or '9' - the number before ten."
        },

        new Exercise
        {
            Id = 460,
            LessonId = 46,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Siks e' Mune' mean, and why is it culturally significant?",
            CorrectAnswer = "Six is all - represents cosmic completeness",
            Hints = new List<string> { "Siks = six", "Mune = all/whole/every", "Six Elements form reality" },
            Variations = new List<string> { "Six is all", "Six is everything" },
            Explanation = "'Siks e' Mune' (Six is all) reflects that six encompasses cosmic wholeness through the Six Elements."
        },

        // ===========================================
        // LESSON 47: Question Words: Where, Why, How, Who
        // New vocabulary: Key'lue, Key'vek, Key'wok, Key'los
        // Cumulative: Lessons 1-46 + question words
        // ===========================================

        new Exercise
        {
            Id = 461,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'lue",
            CorrectAnswer = "where",
            Hints = new List<string> { "Pronounced 'kay-loo-eh'", "Literally 'what-located'", "Asks about location" },
            Variations = new List<string> { "at what place" },
            Explanation = "Key'lue (kay-loo-eh) means 'where' - literally 'what-located' (key + Lue)."
        },

        new Exercise
        {
            Id = 462,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'vek",
            CorrectAnswer = "why",
            Hints = new List<string> { "Pronounced 'kay-vehk'", "Literally 'what-for'", "Asks about reason" },
            Variations = new List<string> { "for what reason" },
            Explanation = "Key'vek (kay-vehk) means 'why' - literally 'what-for' (key + Vek)."
        },

        new Exercise
        {
            Id = 463,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'wok",
            CorrectAnswer = "how",
            Hints = new List<string> { "Pronounced 'kay-wohk'", "Literally 'what-do'", "Asks about manner" },
            Variations = new List<string> { "in what way" },
            Explanation = "Key'wok (kay-wohk) means 'how' - literally 'what-do' (key + Wok)."
        },

        new Exercise
        {
            Id = 464,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'los",
            CorrectAnswer = "who",
            Hints = new List<string> { "Pronounced 'kay-lohs'", "Literally 'what-person'", "Asks about identity" },
            Variations = new List<string> { "what person" },
            Explanation = "Key'los (kay-lohs) means 'who' - literally 'what-person' (key + Los)."
        },

        new Exercise
        {
            Id = 465,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Where are you?",
            CorrectAnswer = "Key'lue e' Wvae?",
            Hints = new List<string> { "Key'lue = where", "Question word starts the sentence", "Rising intonation for questions" },
            Variations = new List<string> { "Key'lue e' Wvae" },
            Explanation = "Key'lue e' Wvae? = Where are you? Question words typically start sentences."
        },

        new Exercise
        {
            Id = 466,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Why do they go?",
            CorrectAnswer = "Key'vek e' Set Towo?",
            Hints = new List<string> { "Key'vek = why", "Set = they", "Towo = go" },
            Variations = new List<string> { "Key'vek e' Set Towo" },
            Explanation = "Key'vek e' Set Towo? = Why do they go? Questions maintain verb-subject-object order."
        },

        new Exercise
        {
            Id = 467,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'wok e' Mii Wok i Si?",
            CorrectAnswer = "How do I do this?",
            Hints = new List<string> { "Key'wok = how", "Wok = do/work", "Si = this" },
            Variations = new List<string> { "How do I work this?", "How do I do this", "How do I work this" },
            Explanation = "Key'wok e' Mii Wok i Si? = How do I do this? Key'wok asks about manner or method."
        },

        new Exercise
        {
            Id = 468,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'los e' Het?",
            CorrectAnswer = "Who speaks?",
            Hints = new List<string> { "Key'los = who", "Het = speak", "Asking about identity" },
            Variations = new List<string> { "Who is speaking?", "Who speaks", "Who is speaking" },
            Explanation = "Key'los e' Het? = Who speaks? Key'los asks about person identity."
        },

        new Exercise
        {
            Id = 469,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Where is the light?",
            CorrectAnswer = "Key'lue e' Le'et?",
            Hints = new List<string> { "Key'lue = where", "Le'et = light/sun", "Simple location question" },
            Variations = new List<string> { "Key'lue e' Le'et" },
            Explanation = "Key'lue e' Le'et? = Where is the light? A basic where-question."
        },

        new Exercise
        {
            Id = 470,
            LessonId = 47,
            Type = ExerciseType.Translation,
            Prompt = "What is the cultural significance of Key'vek (why) in Premortal culture?",
            CorrectAnswer = "Asking why is seen as wisdom-seeking and is highly valued",
            Hints = new List<string> { "Children encouraged to ask 'why'", "Develops Naa't (wisdom)", "Teachers honor questions" },
            Variations = new List<string> { "Questions are valued", "Wisdom-seeking is honored" },
            Explanation = "Key'vek (why) is especially valued - children are encouraged to ask 'why' to develop Naa't (wisdom)."
        },

        // ===========================================
        // LESSON 48: Temporal Connectors: Before, After, When, While, Then
        // New vocabulary: Prii'vek, Tik'vek, Key'tiem, Tel'tiem, Tik'en
        // Cumulative: Lessons 1-47 + temporal connectors
        // ===========================================

        new Exercise
        {
            Id = 471,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Prii'vek",
            CorrectAnswer = "before",
            Hints = new List<string> { "Pronounced 'pree-vehk'", "Literally 'first-for'", "Earlier in time" },
            Variations = new List<string> { "earlier than" },
            Explanation = "Prii'vek (pree-vehk) means 'before' or 'earlier than' - literally 'first-for' (prii + Vek)."
        },

        new Exercise
        {
            Id = 472,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tik'vek",
            CorrectAnswer = "after",
            Hints = new List<string> { "Pronounced 'teek-vehk'", "Literally 'finish-for'", "Later in time" },
            Variations = new List<string> { "later than" },
            Explanation = "Tik'vek (teek-vehk) means 'after' or 'later than' - literally 'finish-for' (Tik + Vek)."
        },

        new Exercise
        {
            Id = 473,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'tiem",
            CorrectAnswer = "when",
            Hints = new List<string> { "Pronounced 'kay-tee-ehm'", "Literally 'what-time'", "Questions or conjunctions about time" },
            Variations = new List<string> { "at what time" },
            Explanation = "Key'tiem (kay-tee-ehm) means 'when' - literally 'what-time' (key + Tiem'et)."
        },

        new Exercise
        {
            Id = 474,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tel'tiem",
            CorrectAnswer = "while",
            Hints = new List<string> { "Pronounced 'tehl-tee-ehm'", "Literally 'with-time'", "Simultaneous actions" },
            Variations = new List<string> { "during" },
            Explanation = "Tel'tiem (tehl-tee-ehm) means 'while' or 'during' - literally 'with-time' (Tel + Tiem'et)."
        },

        new Exercise
        {
            Id = 475,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tik'en",
            CorrectAnswer = "then",
            Hints = new List<string> { "Pronounced 'teek-ehn'", "Literally 'finish-and'", "Sequential actions" },
            Variations = new List<string> { "next" },
            Explanation = "Tik'en (teek-ehn) means 'then' or 'next' - literally 'finish-and' (Tik + en)."
        },

        new Exercise
        {
            Id = 476,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Before I go, I speak with you",
            CorrectAnswer = "Prii'vek Mii e' Towo, Mii e' Het Tel Wvae",
            Hints = new List<string> { "Prii'vek = before", "Towo = go", "Het Tel = speak with" },
            Variations = new List<string>(),
            Explanation = "Prii'vek Mii e' Towo, Mii e' Het Tel Wvae = Before I go, I speak with you."
        },

        new Exercise
        {
            Id = 477,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tik'vek Set e' Lik'ek, Set e' Ve",
            CorrectAnswer = "After they eat, they sleep",
            Hints = new List<string> { "Tik'vek = after", "Lik'ek = eat", "Ve = sleep" },
            Variations = new List<string>(),
            Explanation = "Tik'vek Set e' Lik'ek, Set e' Ve = After they eat, they sleep. Temporal connector begins the clause."
        },

        new Exercise
        {
            Id = 478,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tel'tiem Mii e' Wok, Set e' Het",
            CorrectAnswer = "While I work, they speak",
            Hints = new List<string> { "Tel'tiem = while", "Wok = work", "Simultaneous actions" },
            Variations = new List<string>(),
            Explanation = "Tel'tiem Mii e' Wok, Set e' Het = While I work, they speak. Tel'tiem shows parallel actions."
        },

        new Exercise
        {
            Id = 479,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I go, then I arrive",
            CorrectAnswer = "Mii e' Towo, Tik'en Mii e' Hir",
            Hints = new List<string> { "Towo = go", "Tik'en = then", "Hir = come/arrive" },
            Variations = new List<string>(),
            Explanation = "Mii e' Towo, Tik'en Mii e' Hir = I go, then I arrive. Tik'en connects sequential clauses."
        },

        new Exercise
        {
            Id = 480,
            LessonId = 48,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Prii'vek en Tik'vek' represent in Premortal culture?",
            CorrectAnswer = "The full span of time and consequence - before and after",
            Hints = new List<string> { "Prii'vek = before", "Tik'vek = after", "Understanding sequence reflects wisdom" },
            Variations = new List<string> { "Before and after", "Complete timeline" },
            Explanation = "'Prii'vek en Tik'vek' (before and after) represents the full span of time and consequence."
        },

        // ===========================================
        // LESSON 49: Time Expressions: Now, Yesterday, Tomorrow
        // New vocabulary: Siit, Tiem'tik, Tiem'hir
        // Cumulative: Lessons 1-48 + time expressions
        // ===========================================

        new Exercise
        {
            Id = 481,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Siit",
            CorrectAnswer = "now",
            Hints = new List<string> { "Pronounced 'seet'", "Present moment", "The point of power" },
            Variations = new List<string> { "currently", "present moment" },
            Explanation = "Siit (seet) means 'now' or 'present moment' - the point of power in Premortal philosophy."
        },

        new Exercise
        {
            Id = 482,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tiem'tik",
            CorrectAnswer = "yesterday",
            Hints = new List<string> { "Pronounced 'tee-ehm-teek'", "Literally 'time-past'", "The previous day" },
            Variations = new List<string> { "the previous day" },
            Explanation = "Tiem'tik (tee-ehm-teek) means 'yesterday' - literally 'time-past' (Tiem'et + Tik)."
        },

        new Exercise
        {
            Id = 483,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tiem'hir",
            CorrectAnswer = "tomorrow",
            Hints = new List<string> { "Pronounced 'tee-ehm-heer'", "Literally 'time-coming'", "The next day" },
            Variations = new List<string> { "the next day" },
            Explanation = "Tiem'hir (tee-ehm-heer) means 'tomorrow' - literally 'time-coming' (Tiem'et + Hir)."
        },

        new Exercise
        {
            Id = 484,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Now, I work",
            CorrectAnswer = "Siit, Mii e' Wok",
            Hints = new List<string> { "Siit = now", "Time expressions at start", "Wok = work" },
            Variations = new List<string>(),
            Explanation = "Siit, Mii e' Wok = Now, I work. Time expressions typically appear at sentence start."
        },

        new Exercise
        {
            Id = 485,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tiem'tik, Mii e' Vaer i Set",
            CorrectAnswer = "Yesterday, I saw them",
            Hints = new List<string> { "Tiem'tik = yesterday", "Vaer = see", "Set = them/they" },
            Variations = new List<string>(),
            Explanation = "Tiem'tik, Mii e' Vaer i Set = Yesterday, I saw them. Tiem'tik frames past events."
        },

        new Exercise
        {
            Id = 486,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Tomorrow, I go to community",
            CorrectAnswer = "Tiem'hir, Mii e' Towo Lue Vor",
            Hints = new List<string> { "Tiem'hir = tomorrow", "Towo = go", "Vor = community" },
            Variations = new List<string>(),
            Explanation = "Tiem'hir, Mii e' Towo Lue Vor = Tomorrow, I go to community. Tiem'hir frames future."
        },

        new Exercise
        {
            Id = 487,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Siit, Mii e' ha'et i Kiki",
            CorrectAnswer = "Now, I feel love",
            Hints = new List<string> { "Siit = now", "ha'et = feel", "Kiki = love" },
            Variations = new List<string>(),
            Explanation = "Siit, Mii e' ha'et i Kiki = Now, I feel love. Siit emphasizes present continuous."
        },

        new Exercise
        {
            Id = 488,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Yesterday I remembered. Now I understand. Tomorrow I will teach.",
            CorrectAnswer = "Tiem'tik, Mii e' Mem'rii. Siit, Mii e' Naa't. Tiem'hir, Mii e' Naa't'taebae.",
            Hints = new List<string> { "Three-time narrative", "Mem'rii = remember", "Naa't = know/understand", "Naa't'taebae = teach" },
            Variations = new List<string>(),
            Explanation = "Tiem'tik, Mii e' Mem'rii. Siit, Mii e' Naa't. Tiem'hir, Mii e' Naa't'taebae. = Yesterday I remembered. Now I understand. Tomorrow I will teach."
        },

        new Exercise
        {
            Id = 489,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Hir Tiem'hir?",
            CorrectAnswer = "Will you come tomorrow?",
            Hints = new List<string> { "Hir = come", "Tiem'hir = tomorrow", "Question about future" },
            Variations = new List<string> { "Do you come tomorrow?", "Will you come tomorrow", "Do you come tomorrow" },
            Explanation = "Wvae e' Hir Tiem'hir? = Will you come tomorrow? Time expressions don't change verb form."
        },

        new Exercise
        {
            Id = 490,
            LessonId = 49,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Siit lue Innaar' mean and what principle does it teach?",
            CorrectAnswer = "Now holds strength - encourages presence and mindful action",
            Hints = new List<string> { "Siit = now", "Innaar = strength", "Present moment has power" },
            Variations = new List<string> { "Now holds power", "Present moment is power" },
            Explanation = "'Siit lue Innaar' (Now holds strength) encourages presence and mindful action in the present."
        },

        // ===========================================
        // LESSON 50: Logical Connectors I: Because, If, Or
        // New vocabulary: Vek'key, Si'key, Ku
        // Cumulative: Lessons 1-49 + logical connectors
        // ===========================================

        new Exercise
        {
            Id = 491,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek'key",
            CorrectAnswer = "because",
            Hints = new List<string> { "Pronounced 'vehk-kay'", "Literally 'for-what'", "Explains reason or cause" },
            Variations = new List<string> { "for the reason that" },
            Explanation = "Vek'key (vehk-kay) means 'because' - literally 'for-what' (Vek + key)."
        },

        new Exercise
        {
            Id = 492,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'key",
            CorrectAnswer = "if",
            Hints = new List<string> { "Pronounced 'see-kay'", "Literally 'that-what'", "Introduces conditional clauses" },
            Variations = new List<string> { "in case", "supposing that" },
            Explanation = "Si'key (see-kay) means 'if' - literally 'that-what' (Si + key)."
        },

        new Exercise
        {
            Id = 493,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Ku",
            CorrectAnswer = "or",
            Hints = new List<string> { "Pronounced 'koo'", "Presents alternatives", "Binary choice" },
            Variations = new List<string> { "alternatively", "either" },
            Explanation = "Ku (koo) means 'or' - presents alternatives or choices."
        },

        new Exercise
        {
            Id = 494,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I feel joy, because light is present",
            CorrectAnswer = "Mii e' ha'et i haa'kaa, Vek'key Le'et e' Lue",
            Hints = new List<string> { "haa'kaa = joy", "Vek'key = because", "Le'et = light", "Lue = present/truth" },
            Variations = new List<string>(),
            Explanation = "Mii e' ha'et i haa'kaa, Vek'key Le'et e' Lue = I feel joy, because light is present."
        },

        new Exercise
        {
            Id = 495,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'key Wvae e' Hir, Tik'en Mii e' haa'kaa",
            CorrectAnswer = "If you come, then I am joyful",
            Hints = new List<string> { "Si'key = if", "Tik'en = then", "If-then pattern" },
            Variations = new List<string> { "If you come, then I feel joy" },
            Explanation = "Si'key Wvae e' Hir, Tik'en Mii e' haa'kaa = If you come, then I am joyful. Classic conditional."
        },

        new Exercise
        {
            Id = 496,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Do you work or sleep?",
            CorrectAnswer = "Wvae e' Wok Ku Ve?",
            Hints = new List<string> { "Wok = work", "Ku = or", "Ve = sleep" },
            Variations = new List<string> { "Wvae e' Wok Ku Ve" },
            Explanation = "Wvae e' Wok Ku Ve? = Do you work or sleep? Ku presents binary alternatives."
        },

        new Exercise
        {
            Id = 497,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'key Wvae e' Naa't, Tik'en Wvae e' Innaar",
            CorrectAnswer = "If you know, then you have strength",
            Hints = new List<string> { "Naa't = know/wisdom", "Innaar = strength", "Conditional relationship" },
            Variations = new List<string> { "If you have wisdom, then you have strength" },
            Explanation = "Si'key Wvae e' Naa't, Tik'en Wvae e' Innaar = If you know, then you have strength."
        },

        new Exercise
        {
            Id = 498,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: If the sun rises, I go. Because I have work, I cannot rest.",
            CorrectAnswer = "Si'key Le'et e' Risu, Mii e' Towo. Vek'key Mii e' Ten i Wok, Mii e' Naa Ve.",
            Hints = new List<string> { "Si'key = if", "Risu = rise", "Vek'key = because", "Naa = not" },
            Variations = new List<string>(),
            Explanation = "Si'key Le'et e' Risu, Mii e' Towo. Vek'key Mii e' Ten i Wok, Mii e' Naa Ve. = If the sun rises, I go. Because I have work, I cannot rest."
        },

        new Exercise
        {
            Id = 499,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Ten i Si Ku Si?",
            CorrectAnswer = "Do I take this or that?",
            Hints = new List<string> { "Ten = take/have", "Si = this/that", "Ku = or" },
            Variations = new List<string> { "Do I have this or that?", "Do I take this or that", "Do I have this or that" },
            Explanation = "Mii e' Ten i Si Ku Si? = Do I take this or that? Ku presents choice between options."
        },

        new Exercise
        {
            Id = 500,
            LessonId = 50,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Si'key Wil, Tik'en Het'kaa' mean and what principle does it teach?",
            CorrectAnswer = "If will, then path - means intention creates destiny",
            Hints = new List<string> { "Wil = desire/will", "Het'kaa = path", "Choice creates consequence" },
            Variations = new List<string> { "If desire, then path", "Will creates path" },
            Explanation = "'Si'key Wil, Tik'en Het'kaa' (If will, then path) means intention creates destiny - core spiritual principle."
        },

        // ===========================================
        // LESSON 51: Logical Connectors II: But, Although
        // New vocabulary: Maa'en, Si'maa
        // Cumulative: Lessons 1-50 + contrast connectors
        // ===========================================

        new Exercise
        {
            Id = 501,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maa'en",
            CorrectAnswer = "but",
            Hints = new List<string> { "Pronounced 'mah-ehn'", "Literally 'bad-and'", "Shows contrast" },
            Variations = new List<string> { "however", "yet" },
            Explanation = "Maa'en (mah-ehn) means 'but' or 'however' - literally 'bad-and' (Maal + en)."
        },

        new Exercise
        {
            Id = 502,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'maa",
            CorrectAnswer = "although",
            Hints = new List<string> { "Pronounced 'see-mah'", "Literally 'that-bad'", "Acknowledges contrary fact" },
            Variations = new List<string> { "even though", "despite" },
            Explanation = "Si'maa (see-mah) means 'although' or 'even though' - literally 'that-bad' (Si + Maal)."
        },

        new Exercise
        {
            Id = 503,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I want to go, but I stay",
            CorrectAnswer = "Mii e' Wil i Towo, Maa'en Mii e' Hek",
            Hints = new List<string> { "Wil = desire/want", "Maa'en = but", "Hek = stay" },
            Variations = new List<string>(),
            Explanation = "Mii e' Wil i Towo, Maa'en Mii e' Hek = I want to go, but I stay."
        },

        new Exercise
        {
            Id = 504,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'maa Mii e' Sil, Mii e' Innaar",
            CorrectAnswer = "Although I am small, I have strength",
            Hints = new List<string> { "Si'maa = although", "Sil = small", "Innaar = strength" },
            Variations = new List<string>(),
            Explanation = "Si'maa Mii e' Sil, Mii e' Innaar = Although I am small, I have strength."
        },

        new Exercise
        {
            Id = 505,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They are good people, but they speak badly",
            CorrectAnswer = "Set e' Los raast, Maa'en Set e' Het i Maal",
            Hints = new List<string> { "Los raast = good people", "Maa'en = but", "Het i Maal = speak badly" },
            Variations = new List<string>(),
            Explanation = "Set e' Los raast, Maa'en Set e' Het i Maal = They are good people, but they speak badly."
        },

        new Exercise
        {
            Id = 506,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Vaer, Maa'en Naa Naa't",
            CorrectAnswer = "I see, but I do not know",
            Hints = new List<string> { "Vaer = see", "Naa = not", "Naa't = know" },
            Variations = new List<string>(),
            Explanation = "Mii e' Vaer, Maa'en Naa Naa't = I see, but I do not know."
        },

        new Exercise
        {
            Id = 507,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Although cold is present, I feel warmth",
            CorrectAnswer = "Si'maa Krii e' Lue, Mii e' ha'et i S'aa",
            Hints = new List<string> { "Si'maa = although", "Krii = cold", "S'aa = warm/warmth" },
            Variations = new List<string>(),
            Explanation = "Si'maa Krii e' Lue, Mii e' ha'et i S'aa = Although cold is present, I feel warmth."
        },

        new Exercise
        {
            Id = 508,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et e' Lue, Maa'en Kesh e' Rey",
            CorrectAnswer = "Light is present, but darkness is great",
            Hints = new List<string> { "Le'et = light", "Kesh = darkness", "Rey = great/big" },
            Variations = new List<string>(),
            Explanation = "Le'et e' Lue, Maa'en Kesh e' Rey = Light is present, but darkness is great."
        },

        new Exercise
        {
            Id = 509,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Although the night is dark, the stars give light. But I feel fear.",
            CorrectAnswer = "Si'maa Kesh e' Rey, Selest e' Taebae i Le'et. Maa'en Mii e' ha'et i Ferek.",
            Hints = new List<string> { "Complex sentence", "Use both Si'maa and Maa'en", "Selest = stars" },
            Variations = new List<string>(),
            Explanation = "Si'maa Kesh e' Rey, Selest e' Taebae i Le'et. Maa'en Mii e' ha'et i Ferek. = Although the night is dark, the stars give light. But I feel fear."
        },

        new Exercise
        {
            Id = 510,
            LessonId = 51,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Si'maa Maal, raast' mean and what spiritual practice does it represent?",
            CorrectAnswer = "Although bad, good - finding positive meaning in hardship",
            Hints = new List<string> { "Si'maa = although", "Resilience practice", "Light in shadow" },
            Variations = new List<string> { "Finding good in bad", "Resilience" },
            Explanation = "'Si'maa Maal, raast' (Although bad, good) expresses finding positive meaning in hardship - a core spiritual practice."
        },

        // ===========================================
        // LESSON 52: Transformation: Become and Change
        // New vocabulary: Hir'nevwae, Nevwae'wok
        // Cumulative: Lessons 1-51 + transformation verbs
        // ===========================================

        new Exercise
        {
            Id = 511,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Hir'nevwae",
            CorrectAnswer = "become",
            Hints = new List<string> { "Pronounced 'heer-nehv-wah-eh'", "Literally 'come-new'", "Transform into" },
            Variations = new List<string> { "transform into", "evolve" },
            Explanation = "Hir'nevwae (heer-nehv-wah-eh) means 'become' or 'transform into' - literally 'come-new' (Hir + Nevwae)."
        },

        new Exercise
        {
            Id = 512,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Nevwae'wok",
            CorrectAnswer = "change",
            Hints = new List<string> { "Pronounced 'nehv-wah-eh-wohk'", "Literally 'new-do'", "Make different" },
            Variations = new List<string> { "alter", "make different" },
            Explanation = "Nevwae'wok (nehv-wah-eh-wohk) means 'change' or 'alter' - literally 'new-do' (Nevwae + Wok)."
        },

        new Exercise
        {
            Id = 513,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I become a good person",
            CorrectAnswer = "Mii e' Hir'nevwae i Los raast",
            Hints = new List<string> { "Hir'nevwae = become", "Los raast = good person", "Use 'i' for object" },
            Variations = new List<string>(),
            Explanation = "Mii e' Hir'nevwae i Los raast = I become a good person. Hir'nevwae takes object with 'i'."
        },

        new Exercise
        {
            Id = 514,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Nevwae'wok i ha'et",
            CorrectAnswer = "I change my heart",
            Hints = new List<string> { "Nevwae'wok = change", "ha'et = heart/feelings", "Active transformation" },
            Variations = new List<string> { "I change my feelings" },
            Explanation = "Mii e' Nevwae'wok i ha'et = I change my heart/feelings. Active transformation of self."
        },

        new Exercise
        {
            Id = 515,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Light changes darkness",
            CorrectAnswer = "Le'et e' Nevwae'wok i Kesh",
            Hints = new List<string> { "Le'et = light", "Nevwae'wok = change", "Kesh = darkness" },
            Variations = new List<string>(),
            Explanation = "Le'et e' Nevwae'wok i Kesh = Light changes darkness. Transformative power of light."
        },

        new Exercise
        {
            Id = 516,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam e' Hir'nevwae i Los rey",
            CorrectAnswer = "The child becomes a great person",
            Hints = new List<string> { "Maalaam = child", "Hir'nevwae = become", "Los rey = great person" },
            Variations = new List<string> { "The child becomes great people", "The child becomes a big person", "The child becomes big people" },
            Explanation = "Maalaam e' Hir'nevwae i Los rey = The child becomes a great person. Growth and transformation."
        },

        new Exercise
        {
            Id = 517,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Fire changes wood with earth",
            CorrectAnswer = "Kek'ek e' Nevwae'wok i Taa'aal Tel Ert",
            Hints = new List<string> { "Kek'ek = fire", "Taa'aal = wood", "Ert = earth (makes ash)" },
            Variations = new List<string>(),
            Explanation = "Kek'ek e' Nevwae'wok i Taa'aal Tel Ert = Fire changes wood with earth (makes ash)."
        },

        new Exercise
        {
            Id = 518,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Prii, Mii e' Maalaam. Siit, Mii e' Hir'nevwae. Tiem'hir, Mii e' Los rey.",
            CorrectAnswer = "Before, I was a child. Now, I am becoming. Tomorrow, I am a great person.",
            Hints = new List<string> { "Three-stage transformation", "Prii = before", "Tiem'hir = tomorrow" },
            Variations = new List<string> { "Before, I was a child. Now, I am becoming. Tomorrow, I am great people.", "Before, I was a child. Now, I am becoming. Tomorrow, I am a big person.", "Before, I was a child. Now, I am becoming. Tomorrow, I am big people." },
            Explanation = "Prii, Mii e' Maalaam. Siit, Mii e' Hir'nevwae. Tiem'hir, Mii e' Los rey. = The spiritual journey of becoming."
        },

        new Exercise
        {
            Id = 519,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I was afraid, but I became brave. Now I change my path.",
            CorrectAnswer = "Prii, Mii e' Ferek. Maa'en Mii e' Hir'nevwae i Bravek. Siit, Mii e' Nevwae'wok i Het'kaa.",
            Hints = new List<string> { "Three sentences", "Ferek = fear", "Bravek = courage" },
            Variations = new List<string>(),
            Explanation = "Prii, Mii e' Ferek. Maa'en Mii e' Hir'nevwae i Bravek. Siit, Mii e' Nevwae'wok i Het'kaa. = Personal transformation narrative."
        },

        new Exercise
        {
            Id = 520,
            LessonId = 52,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Mune e' Hir'nevwae' mean and what philosophy does it represent?",
            CorrectAnswer = "All is becoming - change is the nature of existence",
            Hints = new List<string> { "Mune = all", "Hir'nevwae = becoming", "Constant transformation" },
            Variations = new List<string> { "Everything is becoming", "All transforms" },
            Explanation = "'Mune e' Hir'nevwae' (All is becoming) reflects that change is the nature of existence. Central philosophy."
        },

        // ===========================================
        // LESSON 53: Memory & Learning: Sacred Knowledge Transmission
        // New vocabulary: Rue'ten, Rue'taebae, Naa't'ten, Naa't'taebae
        // Cumulative: Lessons 1-52 + memory/learning verbs
        // ===========================================

        new Exercise
        {
            Id = 521,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rue'ten",
            CorrectAnswer = "remember",
            Hints = new List<string> { "Pronounced 'roo-eh-tehn'", "Literally 'mind-take'", "Hold in memory" },
            Variations = new List<string> { "recall", "hold in memory" },
            Explanation = "Rue'ten (roo-eh-tehn) means 'remember' - literally 'mind-take' (Rue + Ten)."
        },

        new Exercise
        {
            Id = 522,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Rue'taebae",
            CorrectAnswer = "forget",
            Hints = new List<string> { "Pronounced 'roo-eh-tah-eh-bah-eh'", "Literally 'mind-give'", "Let go from memory" },
            Variations = new List<string> { "let go from memory" },
            Explanation = "Rue'taebae (roo-eh-tah-eh-bah-eh) means 'forget' - literally 'mind-give' (Rue + Taebae)."
        },

        new Exercise
        {
            Id = 523,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa't'ten",
            CorrectAnswer = "learn",
            Hints = new List<string> { "Pronounced 'naht-tehn'", "Literally 'knowledge-take'", "Acquire knowledge" },
            Variations = new List<string> { "acquire knowledge" },
            Explanation = "Naa't'ten (naht-tehn) means 'learn' - literally 'knowledge-take' (Naa't + Ten)."
        },

        new Exercise
        {
            Id = 524,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Naa't'taebae",
            CorrectAnswer = "teach",
            Hints = new List<string> { "Pronounced 'naht-tah-eh-bah-eh'", "Literally 'knowledge-give'", "Give knowledge" },
            Variations = new List<string> { "give knowledge" },
            Explanation = "Naa't'taebae (naht-tah-eh-bah-eh) means 'teach' - literally 'knowledge-give' (Naa't + Taebae)."
        },

        new Exercise
        {
            Id = 525,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I remember my parent",
            CorrectAnswer = "Mii e' Rue'ten i Raa'maa",
            Hints = new List<string> { "Rue'ten = remember", "Raa'maa = parent", "Use 'i' for object" },
            Variations = new List<string>(),
            Explanation = "Mii e' Rue'ten i Raa'maa = I remember my parent. Sacred act of memory."
        },

        new Exercise
        {
            Id = 526,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Rue'taebae i Yaamo",
            CorrectAnswer = "I forget the word",
            Hints = new List<string> { "Rue'taebae = forget", "Yaamo = word/name", "Loss of memory" },
            Variations = new List<string> { "I forget the name" },
            Explanation = "Mii e' Rue'taebae i Yaamo = I forget the word/name."
        },

        new Exercise
        {
            Id = 527,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: The child learns with parent",
            CorrectAnswer = "Maalaam e' Naa't'ten Tel Raa'maa",
            Hints = new List<string> { "Maalaam = child", "Naa't'ten = learn", "Tel = with" },
            Variations = new List<string>(),
            Explanation = "Maalaam e' Naa't'ten Tel Raa'maa = The child learns with parent. Sacred relationship."
        },

        new Exercise
        {
            Id = 528,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raa'maa e' Naa't'taebae i Yaamo",
            CorrectAnswer = "The parent teaches language",
            Hints = new List<string> { "Raa'maa = parent", "Naa't'taebae = teach", "Yaamo = language/words" },
            Variations = new List<string> { "The parent teaches words" },
            Explanation = "Raa'maa e' Naa't'taebae i Yaamo = The parent teaches language/words."
        },

        new Exercise
        {
            Id = 529,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I teach wisdom to you",
            CorrectAnswer = "Mii e' Naa't'taebae i Naa't vek Wvae",
            Hints = new List<string> { "Naa't'taebae = teach", "Naa't = wisdom", "vek = to/for" },
            Variations = new List<string>(),
            Explanation = "Mii e' Naa't'taebae i Naa't vek Wvae = I teach wisdom to you. Uses 'vek' for recipient."
        },

        new Exercise
        {
            Id = 530,
            LessonId = 53,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Rue'ten vek hir' mean and when is it used?",
            CorrectAnswer = "Remember for future - blessing on children",
            Hints = new List<string> { "Rue'ten = remember", "vek hir = for future", "Elder blessing" },
            Variations = new List<string> { "Remember for the future", "Blessing on children" },
            Explanation = "'Rue'ten vek hir' (remember for future) is spoken by elders as a blessing on children."
        },

        // ===========================================
        // LESSON 54: Communication Verbs: Ask, Answer, Write
        // New vocabulary: Het'key, Het'raast, Im'wok
        // Cumulative: Lessons 1-53 + communication verbs
        // ===========================================

        new Exercise
        {
            Id = 531,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het'key",
            CorrectAnswer = "ask",
            Hints = new List<string> { "Pronounced 'heht-kay'", "Literally 'speak-what'", "Question, inquire" },
            Variations = new List<string> { "question", "inquire" },
            Explanation = "Het'key (heht-kay) means 'ask' or 'question' - literally 'speak-what' (Het + key)."
        },

        new Exercise
        {
            Id = 532,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Het'raast",
            CorrectAnswer = "answer",
            Hints = new List<string> { "Pronounced 'heht-rahst'", "Literally 'speak-right'", "Respond, reply" },
            Variations = new List<string> { "respond", "reply" },
            Explanation = "Het'raast (heht-rahst) means 'answer' or 'respond' - literally 'speak-right' (Het + Raast)."
        },

        new Exercise
        {
            Id = 533,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Im'wok",
            CorrectAnswer = "write",
            Hints = new List<string> { "Pronounced 'eem-wohk'", "Literally 'book-do'", "Inscribe, record" },
            Variations = new List<string> { "inscribe", "record" },
            Explanation = "Im'wok (eem-wohk) means 'write' - literally 'book-do' (Im'tae + Wok)."
        },

        new Exercise
        {
            Id = 534,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I ask why",
            CorrectAnswer = "Mii e' Het'key i Key'vek",
            Hints = new List<string> { "Het'key = ask", "Key'vek = why", "Question as object" },
            Variations = new List<string>(),
            Explanation = "Mii e' Het'key i Key'vek = I ask why. Question words can be objects of Het'key."
        },

        new Exercise
        {
            Id = 535,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Het'raast i Lue",
            CorrectAnswer = "I answer truthfully",
            Hints = new List<string> { "Het'raast = answer", "Lue = truth/truthfully", "Honest response" },
            Variations = new List<string> { "I answer with truth" },
            Explanation = "Mii e' Het'raast i Lue = I answer truthfully. Speaking truth in response."
        },

        new Exercise
        {
            Id = 536,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: They answer with wisdom",
            CorrectAnswer = "Set e' Het'raast Tel Naa't",
            Hints = new List<string> { "Set = they", "Het'raast = answer", "Tel = with" },
            Variations = new List<string>(),
            Explanation = "Set e' Het'raast Tel Naa't = They answer with wisdom. Uses Tel for manner."
        },

        new Exercise
        {
            Id = 537,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Im'wok i Yaamo",
            CorrectAnswer = "I write words",
            Hints = new List<string> { "Im'wok = write", "Yaamo = words", "Creating text" },
            Variations = new List<string>(),
            Explanation = "Mii e' Im'wok i Yaamo = I write words. Creating written text."
        },

        new Exercise
        {
            Id = 538,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I ask where the light is. You answer with truth.",
            CorrectAnswer = "Mii e' Het'key i Key'lue e' Le'et. Wvae e' Het'raast Tel Lue.",
            Hints = new List<string> { "Two sentences", "Key'lue = where", "Complex question" },
            Variations = new List<string>(),
            Explanation = "Mii e' Het'key i Key'lue e' Le'et. Wvae e' Het'raast Tel Lue. = Dialogue exchange with question and answer."
        },

        new Exercise
        {
            Id = 539,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Im'wok e' Maa'vik",
            CorrectAnswer = "Writing is sacred",
            Hints = new List<string> { "Im'wok = write/writing", "Maa'vik = sacred", "Cultural value" },
            Variations = new List<string>(),
            Explanation = "Im'wok e' Maa'vik = Writing is sacred. Preserves knowledge for future generations."
        },

        new Exercise
        {
            Id = 540,
            LessonId = 54,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Het'key en Het'raast' represent in Premortal culture?",
            CorrectAnswer = "Ask and answer - dialogue as the path to understanding",
            Hints = new List<string> { "Het'key = ask", "Het'raast = answer", "Sacred exchange" },
            Variations = new List<string> { "Dialogue as understanding", "Question and answer" },
            Explanation = "'Het'key en Het'raast' (ask and answer) represents dialogue as the path to understanding."
        },

        // ===========================================
        // LESSON 55: Discovery & Help: Find, Lose, Help, Begin
        // New vocabulary: Vaer'ten, Vaer'taebae, Innaar'taebae, Prii'wok
        // Cumulative: Lessons 1-54 + discovery/help verbs
        // ===========================================

        new Exercise
        {
            Id = 541,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vaer'ten",
            CorrectAnswer = "find",
            Hints = new List<string> { "Pronounced 'vah-ehr-tehn'", "Literally 'see-take'", "Discover, locate" },
            Variations = new List<string> { "discover", "locate" },
            Explanation = "Vaer'ten (vah-ehr-tehn) means 'find' or 'discover' - literally 'see-take' (Vaer + Ten)."
        },

        new Exercise
        {
            Id = 542,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vaer'taebae",
            CorrectAnswer = "lose",
            Hints = new List<string> { "Pronounced 'vah-ehr-tah-eh-bah-eh'", "Literally 'see-give'", "Misplace" },
            Variations = new List<string> { "misplace" },
            Explanation = "Vaer'taebae (vah-ehr-tah-eh-bah-eh) means 'lose' - literally 'see-give' (Vaer + Taebae)."
        },

        new Exercise
        {
            Id = 543,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Innaar'taebae",
            CorrectAnswer = "help",
            Hints = new List<string> { "Pronounced 'een-ahr-tah-eh-bah-eh'", "Literally 'strength-give'", "Assist, aid" },
            Variations = new List<string> { "assist", "aid" },
            Explanation = "Innaar'taebae (een-ahr-tah-eh-bah-eh) means 'help' - literally 'strength-give' (Innaar + Taebae)."
        },

        new Exercise
        {
            Id = 544,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Prii'wok",
            CorrectAnswer = "begin",
            Hints = new List<string> { "Pronounced 'pree-wohk'", "Literally 'first-do'", "Start, initiate" },
            Variations = new List<string> { "start", "initiate" },
            Explanation = "Prii'wok (pree-wohk) means 'begin' or 'start' - literally 'first-do' (prii + Wok)."
        },

        new Exercise
        {
            Id = 545,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I find the path",
            CorrectAnswer = "Mii e' Vaer'ten i Het'kaa",
            Hints = new List<string> { "Vaer'ten = find", "Het'kaa = path", "Discovery" },
            Variations = new List<string>(),
            Explanation = "Mii e' Vaer'ten i Het'kaa = I find the path. Discovery of one's way."
        },

        new Exercise
        {
            Id = 546,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' Vaer'taebae i Yaamo",
            CorrectAnswer = "I lose the word",
            Hints = new List<string> { "Vaer'taebae = lose", "Yaamo = word/name", "Forgetting" },
            Variations = new List<string> { "I lose the name" },
            Explanation = "Mii e' Vaer'taebae i Yaamo = I lose the word/name."
        },

        new Exercise
        {
            Id = 547,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I help you",
            CorrectAnswer = "Mii e' Innaar'taebae vek Wvae",
            Hints = new List<string> { "Innaar'taebae = help", "vek = to/for", "Uses vek for recipient" },
            Variations = new List<string>(),
            Explanation = "Mii e' Innaar'taebae vek Wvae = I help you. Uses 'vek' for recipient."
        },

        new Exercise
        {
            Id = 548,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Los e' Innaar'taebae vek Los",
            CorrectAnswer = "People help people",
            Hints = new List<string> { "Los = people/person", "Innaar'taebae = help", "Community value" },
            Variations = new List<string> { "Person helps person", "People help person", "Person helps people" },
            Explanation = "Los e' Innaar'taebae vek Los = People help people. Core community value."
        },

        new Exercise
        {
            Id = 549,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Now, I begin",
            CorrectAnswer = "Siit, Mii e' Prii'wok",
            Hints = new List<string> { "Siit = now", "Prii'wok = begin", "Starting point" },
            Variations = new List<string>(),
            Explanation = "Siit, Mii e' Prii'wok = Now, I begin. Every moment offers a chance to start."
        },

        new Exercise
        {
            Id = 550,
            LessonId = 55,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Los e' Innaar'taebae vek Los' mean culturally?",
            CorrectAnswer = "People help people - spoken before community work",
            Hints = new List<string> { "Community duty", "Shared strength", "Before collective work" },
            Variations = new List<string> { "Community helping", "Mutual aid" },
            Explanation = "'Los e' Innaar'taebae vek Los' (People help people) is spoken before community work begins."
        },

        // ===========================================
        // LESSON 56: Family Expanded: Parents, Children, Siblings
        // New vocabulary: Raa'naa, Maalaam'maa, Maalaam'naa, Tut'maalaam, Tut'maa, Tut'naa
        // Cumulative: Lessons 1-55 + expanded family terms
        // ===========================================

        new Exercise
        {
            Id = 551,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raa'naa",
            CorrectAnswer = "mother",
            Hints = new List<string> { "Pronounced 'rah-nah'", "Female parent", "Life-giver" },
            Variations = new List<string> { "female parent" },
            Explanation = "Raa'naa (rah-nah) means 'mother' or 'female parent'."
        },

        new Exercise
        {
            Id = 552,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam'maa",
            CorrectAnswer = "son",
            Hints = new List<string> { "Pronounced 'mah-lahm-mah'", "Male child", "Maalaam + maa" },
            Variations = new List<string> { "male child" },
            Explanation = "Maalaam'maa (mah-lahm-mah) means 'son' or 'male child'."
        },

        new Exercise
        {
            Id = 553,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam'naa",
            CorrectAnswer = "daughter",
            Hints = new List<string> { "Pronounced 'mah-lahm-nah'", "Female child", "Maalaam + naa" },
            Variations = new List<string> { "female child" },
            Explanation = "Maalaam'naa (mah-lahm-nah) means 'daughter' or 'female child'."
        },

        new Exercise
        {
            Id = 554,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tut'maa",
            CorrectAnswer = "brother",
            Hints = new List<string> { "Pronounced 'toot-mah'", "Male sibling", "Tut + maa" },
            Variations = new List<string> { "male sibling" },
            Explanation = "Tut'maa (toot-mah) means 'brother' or 'male sibling'."
        },

        new Exercise
        {
            Id = 555,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tut'naa",
            CorrectAnswer = "sister",
            Hints = new List<string> { "Pronounced 'toot-nah'", "Female sibling", "Tut + naa" },
            Variations = new List<string> { "female sibling" },
            Explanation = "Tut'naa (toot-nah) means 'sister' or 'female sibling'."
        },

        new Exercise
        {
            Id = 556,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Mother teaches with love",
            CorrectAnswer = "Raa'naa e' Naa't'taebae Tel Kiki",
            Hints = new List<string> { "Raa'naa = mother", "Naa't'taebae = teach", "Tel Kiki = with love" },
            Variations = new List<string>(),
            Explanation = "Raa'naa e' Naa't'taebae Tel Kiki = Mother teaches with love."
        },

        new Exercise
        {
            Id = 557,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Raa'maa e' Wok vek Vor",
            CorrectAnswer = "Father works for community",
            Hints = new List<string> { "Raa'maa = father", "Wok = work", "Vor = community" },
            Variations = new List<string>(),
            Explanation = "Raa'maa e' Wok vek Vor = Father works for community."
        },

        new Exercise
        {
            Id = 558,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Brother helps sister",
            CorrectAnswer = "Tut'maa e' Innaar'taebae vek Tut'naa",
            Hints = new List<string> { "Tut'maa = brother", "Innaar'taebae = help", "Tut'naa = sister" },
            Variations = new List<string>(),
            Explanation = "Tut'maa e' Innaar'taebae vek Tut'naa = Brother helps sister. Sibling bond."
        },

        new Exercise
        {
            Id = 559,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Maalaam'naa e' Naa't'ten i Yaamo",
            CorrectAnswer = "The daughter learns language",
            Hints = new List<string> { "Maalaam'naa = daughter", "Naa't'ten = learn", "Yaamo = language" },
            Variations = new List<string>(),
            Explanation = "Maalaam'naa e' Naa't'ten i Yaamo = The daughter learns language."
        },

        new Exercise
        {
            Id = 560,
            LessonId = 56,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Vor e' Raa'maa rey' mean and what does it teach about community?",
            CorrectAnswer = "Community is great parent - community shares responsibility for children",
            Hints = new List<string> { "Vor = community", "Raa'maa = parent", "Collective responsibility" },
            Variations = new List<string> { "Community as parent", "Collective child-rearing" },
            Explanation = "'Vor e' Raa'maa rey' (Community is great parent) - the entire community shares responsibility for raising children."
        },

        // ===========================================
        // LESSON 57: Complex Sentences: Integrating Connectors
        // Review lesson - no new vocabulary
        // Cumulative: All vocabulary from Lessons 1-56
        // ===========================================

        new Exercise
        {
            Id = 561,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'key Le'et e' Hir, Tik'en Mii e' Towo, Vek'key Mii e' Wil i Vaer i Nuu've.",
            CorrectAnswer = "If light comes, then I go, because I want to see nature.",
            Hints = new List<string> { "Si'key = if", "Tik'en = then", "Vek'key = because" },
            Variations = new List<string>(),
            Explanation = "Si'key Le'et e' Hir, Tik'en Mii e' Towo, Vek'key Mii e' Wil i Vaer i Nuu've. = Conditional with reason."
        },

        new Exercise
        {
            Id = 562,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Before I was a small child, I was afraid. Now I am a great person, but I remember yesterday.",
            CorrectAnswer = "Prii'vek Mii e' Maalaam Sil, Mii e' Ferek. Siit Mii e' Los rey, Maa'en Mii e' Rue'ten i Tiem'tik.",
            Hints = new List<string> { "Prii'vek = before", "Siit = now", "Maa'en = but" },
            Variations = new List<string>(),
            Explanation = "Prii'vek Mii e' Maalaam Sil, Mii e' Ferek. Siit Mii e' Los rey, Maa'en Mii e' Rue'ten i Tiem'tik. = Temporal with contrast."
        },

        new Exercise
        {
            Id = 563,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'maa Het'kaa e' Het'kaa vwr, Mii e' Prii'wok i Towo, Tik'en Mii e' Vaer'ten i Lue.",
            CorrectAnswer = "Although the path is an old path, I begin to walk, then I find truth.",
            Hints = new List<string> { "Si'maa = although", "Prii'wok = begin", "Vaer'ten = find" },
            Variations = new List<string>(),
            Explanation = "Si'maa Het'kaa e' Het'kaa vwr, Mii e' Prii'wok i Towo, Tik'en Mii e' Vaer'ten i Lue. = Concession with sequence."
        },

        new Exercise
        {
            Id = 564,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: While mother teaches, children learn or ask questions.",
            CorrectAnswer = "Tel'tiem Raa'naa e' Naa't'taebae, Maalaam e' Naa't'ten Ku Het'key.",
            Hints = new List<string> { "Tel'tiem = while", "Ku = or", "Simultaneous with choice" },
            Variations = new List<string>(),
            Explanation = "Tel'tiem Raa'naa e' Naa't'taebae, Maalaam e' Naa't'ten Ku Het'key. = Simultaneity with choice."
        },

        new Exercise
        {
            Id = 565,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Create a sentence using at least 3 different connectors.",
            CorrectAnswer = "Various answers accepted",
            Hints = new List<string> { "Use Si'key, Tik'en, Vek'key", "Or Prii'vek, Maa'en, Si'maa", "Combine temporal and logical" },
            Variations = new List<string>(),
            Explanation = "Complex sentences require multiple connectors to show relationships between clauses."
        },

        new Exercise
        {
            Id = 566,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tiem'tik, Mii e' Vaer'taebae i Het'kaa. Mii e' Het'key vek Los vwr.",
            CorrectAnswer = "Yesterday, I lost the path. I asked an old person.",
            Hints = new List<string> { "Tiem'tik = yesterday", "Vaer'taebae = lost", "Los vwr = old person" },
            Variations = new List<string> { "Yesterday, I lost the path. I asked old people." },
            Explanation = "Tiem'tik, Mii e' Vaer'taebae i Het'kaa. Mii e' Het'key vek Los vwr. = Narrative sequence."
        },

        new Exercise
        {
            Id = 567,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Although I was young, I learned from my mother. When she taught, I listened.",
            CorrectAnswer = "Si'maa Mii e' Maalaam nevwae, Mii e' Naa't'ten Tel Raa'naa. Key'tiem Set e' Naa't'taebae, Mii e' ii'ee.",
            Hints = new List<string> { "Si'maa = although", "Key'tiem = when", "ii'ee = listen" },
            Variations = new List<string>(),
            Explanation = "Si'maa Mii e' Maalaam nevwae, Mii e' Naa't'ten Tel Raa'naa. Key'tiem Set e' Naa't'taebae, Mii e' ii'ee. = Complex narrative."
        },

        new Exercise
        {
            Id = 568,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek'key Naa't e' Taebae, Naa't e' Nevwae'wok i Mune.",
            CorrectAnswer = "Because knowledge is given, knowledge changes everything.",
            Hints = new List<string> { "Vek'key = because", "Taebae = given", "Nevwae'wok = change" },
            Variations = new List<string>(),
            Explanation = "Vek'key Naa't e' Taebae, Naa't e' Nevwae'wok i Mune. = Causation and transformation."
        },

        new Exercise
        {
            Id = 569,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "When constructing multi-clause sentences, which time markers typically start the sequence?",
            CorrectAnswer = "Tiem'tik, Siit, Tiem'hir - to frame the temporal sequence",
            Hints = new List<string> { "Yesterday, now, tomorrow", "Frame the timeline", "Start with time" },
            Variations = new List<string> { "Time markers", "Temporal framing" },
            Explanation = "Time markers (Tiem'tik, Siit, Tiem'hir) often start complex sentences to frame the temporal sequence."
        },

        new Exercise
        {
            Id = 570,
            LessonId = 57,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Het e' Nevwae Tel Pensaa' mean and what does it honor?",
            CorrectAnswer = "Speech changes with thought - honors linguistic sophistication",
            Hints = new List<string> { "Het = speech", "Pensaa = thought", "Mature expression" },
            Variations = new List<string> { "Language reflects thought", "Sophisticated speech" },
            Explanation = "'Het e' Nevwae Tel Pensaa' (Speech changes with thought) honors linguistic sophistication."
        },

        // ===========================================
        // LESSON 58: Storytelling with Temporal Flow
        // Review lesson - no new vocabulary
        // Cumulative: All vocabulary from Lessons 1-57
        // ===========================================

        new Exercise
        {
            Id = 571,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "What are the 5 elements of Premortal narrative structure?",
            CorrectAnswer = "Beginning, Inciting Event, Journey, Transformation, Resolution",
            Hints = new List<string> { "Prii, Key'tiem, Tel'tiem/Tik'en", "Hir'nevwae, Siit", "Five stages" },
            Variations = new List<string>(),
            Explanation = "Narrative structure: Beginning (Prii), Inciting Event (Key'tiem), Journey (Tel'tiem/Tik'en), Transformation (Hir'nevwae), Resolution (Siit)."
        },

        new Exercise
        {
            Id = 572,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Prii Lev Tiem'et, Los Sil e' Towo lue Kesh.",
            CorrectAnswer = "Long ago, a small person walked in darkness.",
            Hints = new List<string> { "Prii Lev Tiem'et = before seven times (long ago)", "Los Sil = small person", "Story opening" },
            Variations = new List<string> { "Before seven times, a small person walked in darkness", "Long ago, small people walked in darkness", "Before seven times, small people walked in darkness", "Long ago, a young person walked in darkness", "Long ago, young people walked in darkness" },
            Explanation = "Prii Lev Tiem'et, Los Sil e' Towo lue Kesh. = Long ago, a small person walked in darkness. Narrative opening."
        },

        new Exercise
        {
            Id = 573,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: When they lost the path, they felt great fear.",
            CorrectAnswer = "Key'tiem Set e' Vaer'taebae i Het'kaa, Set e' ha'et i Ferek rey.",
            Hints = new List<string> { "Key'tiem = when", "Vaer'taebae = lost", "Inciting event" },
            Variations = new List<string>(),
            Explanation = "Key'tiem Set e' Vaer'taebae i Het'kaa, Set e' ha'et i Ferek rey. = The crisis moment in the story."
        },

        new Exercise
        {
            Id = 574,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Tel'tiem Set e' Hek en Pensaa, Selest e' Hir lue Nii.",
            CorrectAnswer = "While they stayed and thought, stars came above.",
            Hints = new List<string> { "Tel'tiem = while", "Pensaa = think", "Journey moment" },
            Variations = new List<string>(),
            Explanation = "Tel'tiem Set e' Hek en Pensaa, Selest e' Hir lue Nii. = During the journey, help arrives."
        },

        new Exercise
        {
            Id = 575,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Then they remembered their parent's prayer.",
            CorrectAnswer = "Tik'en Set e' Rue'ten i Het'maa vek Raa'maa.",
            Hints = new List<string> { "Tik'en = then", "Rue'ten = remembered", "Het'maa = prayer" },
            Variations = new List<string>(),
            Explanation = "Tik'en Set e' Rue'ten i Het'maa vek Raa'maa. = The moment of insight."
        },

        new Exercise
        {
            Id = 576,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Siit, Set e' Hir'nevwae i Los Bravek, Vek'key Set e' Naa't i Lue.",
            CorrectAnswer = "Now, they became a brave person, because they learned truth.",
            Hints = new List<string> { "Siit = now", "Hir'nevwae = became", "Resolution" },
            Variations = new List<string> { "Now, they became brave people, because they learned truth.", "Now, they became a courageous person, because they learned truth.", "Now, they became courageous people, because they learned truth." },
            Explanation = "Siit, Set e' Hir'nevwae i Los Bravek, Vek'key Set e' Naa't i Lue. = Transformation and resolution."
        },

        new Exercise
        {
            Id = 577,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Complete: Tiem'tik, Maalaam _____ i Tut'naa Sil. (lose sister)",
            CorrectAnswer = "e' Vaer'taebae",
            Hints = new List<string> { "Vaer'taebae = lose", "Past tense context", "Story opening" },
            Variations = new List<string>(),
            Explanation = "Tiem'tik, Maalaam e' Vaer'taebae i Tut'naa Sil. = Yesterday, child lost little sister."
        },

        new Exercise
        {
            Id = 578,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "Complete: _____ Set e' Het'key vek Los, Los e' _____. (When they ask people, people help)",
            CorrectAnswer = "Key'tiem ... Innaar'taebae",
            Hints = new List<string> { "Key'tiem = when", "Innaar'taebae = help", "Community response" },
            Variations = new List<string>(),
            Explanation = "Key'tiem Set e' Het'key vek Los, Los e' Innaar'taebae. = When they asked people, people helped."
        },

        new Exercise
        {
            Id = 579,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "What narrative pattern does 'Prii... Key'tiem... Tik'en... Siit' represent spiritually?",
            CorrectAnswer = "Innocence, catalyst, struggle, transformation, wisdom - the spiritual journey",
            Hints = new List<string> { "Before, when, then, now", "Five-stage journey", "Mirrors spiritual path" },
            Variations = new List<string> { "Spiritual journey pattern", "Transformation arc" },
            Explanation = "'Prii... Key'tiem... Tik'en... Siit' mirrors the spiritual journey: innocence, catalyst, struggle, transformation, wisdom."
        },

        new Exercise
        {
            Id = 580,
            LessonId = 58,
            Type = ExerciseType.Translation,
            Prompt = "In storytelling, why is repetition valued in Premortal culture?",
            CorrectAnswer = "Repetition is not weakness but artistic choice - creates rhythm and emphasis",
            Hints = new List<string> { "Rey rey rey", "Artistic technique", "Emphasis through repetition" },
            Variations = new List<string> { "Rhythm and emphasis", "Artistic repetition" },
            Explanation = "Repetition creates rhythm and emphasis - it's an artistic choice, not a weakness."
        },

        // ===========================================
        // LESSON 59: Dialogue & Questions Practice
        // Review lesson - no new vocabulary
        // Cumulative: All vocabulary from Lessons 1-58
        // ===========================================

        new Exercise
        {
            Id = 581,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Light with you! What is your name?",
            CorrectAnswer = "Le'et lue set! Key e' Yaamo vek Wvae?",
            Hints = new List<string> { "Le'et lue set = light with you", "Key = what", "Greeting" },
            Variations = new List<string> { "Le'et lue set Key e' Yaamo vek Wvae" },
            Explanation = "Le'et lue set! Key e' Yaamo vek Wvae? = Traditional greeting and introduction."
        },

        new Exercise
        {
            Id = 582,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Mii e' haa'kaa i Het Tel Wvae!",
            CorrectAnswer = "I am joyful to speak with you!",
            Hints = new List<string> { "haa'kaa = joyful", "Het = speak", "Positive expression" },
            Variations = new List<string> { "I am joyful to speak with you" },
            Explanation = "Mii e' haa'kaa i Het Tel Wvae! = I am joyful to speak with you! Warm greeting."
        },

        new Exercise
        {
            Id = 583,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Where is your home? Why do you ask?",
            CorrectAnswer = "Key'lue e' Rosu vek Wvae? Key'vek e' Wvae Het'key?",
            Hints = new List<string> { "Key'lue = where", "Rosu = home", "Question exchange" },
            Variations = new List<string> { "Key'lue e' Rosu vek Wvae Key'vek e' Wvae Het'key" },
            Explanation = "Key'lue e' Rosu vek Wvae? Key'vek e' Wvae Het'key? = Natural conversational flow."
        },

        new Exercise
        {
            Id = 584,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Innaar'taebae vek Mii? Yaa! Key'wok e' Mii Innaar'taebae?",
            CorrectAnswer = "Will you help me? Yes! How do I help?",
            Hints = new List<string> { "Innaar'taebae = help", "Key'wok = how", "Helpful response" },
            Variations = new List<string> { "Will you help me Yes How do I help" },
            Explanation = "Wvae e' Innaar'taebae vek Mii? Yaa! Key'wok e' Mii Innaar'taebae? = Asking for and offering help."
        },

        new Exercise
        {
            Id = 585,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: The good path is in heart. See with mind.",
            CorrectAnswer = "Het'kaa raast e' Lue ha'et. Vaer Tel Rue.",
            Hints = new List<string> { "Het'kaa raast = good path", "Lue ha'et = in heart", "Wisdom teaching" },
            Variations = new List<string>(),
            Explanation = "Het'kaa raast e' Lue ha'et. Vaer Tel Rue. = Teaching wisdom through direct advice."
        },

        new Exercise
        {
            Id = 586,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Key'vek e' Mune Los e' Hir'nevwae?",
            CorrectAnswer = "Why do all people become?",
            Hints = new List<string> { "Key'vek = why", "Mune Los = all people", "Philosophical question" },
            Variations = new List<string> { "Why do all people transform?", "Why do all person become?", "Why do all person transform?", "Why do all people become", "Why do all people transform", "Why do all person become", "Why do all person transform" },
            Explanation = "Key'vek e' Mune Los e' Hir'nevwae? = Deep philosophical question about transformation."
        },

        new Exercise
        {
            Id = 587,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Because becoming is nature for all.",
            CorrectAnswer = "Vek'key Hir'nevwae e' Nuu've vek Mune.",
            Hints = new List<string> { "Vek'key = because", "Hir'nevwae = becoming", "Nuu've = nature" },
            Variations = new List<string>(),
            Explanation = "Vek'key Hir'nevwae e' Nuu've vek Mune. = Philosophical response about universal transformation."
        },

        new Exercise
        {
            Id = 588,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Si'key Los e' Hek, Los e' Naa Hir'nevwae.",
            CorrectAnswer = "If people stay, people do not become.",
            Hints = new List<string> { "Si'key = if", "Hek = stay", "Naa = not" },
            Variations = new List<string> { "If person stays, person does not become.", "If people stay, person does not become.", "If person stays, people do not become." },
            Explanation = "Si'key Los e' Hek, Los e' Naa Hir'nevwae. = Stagnation prevents transformation."
        },

        new Exercise
        {
            Id = 589,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "What makes a question polite in Premortal dialogue?",
            CorrectAnswer = "Using indirect questions like 'Wvae e' Het'raast?' - Would you answer?",
            Hints = new List<string> { "Indirect phrasing", "Respectful inquiry", "Offers choice" },
            Variations = new List<string> { "Indirect questions", "Polite phrasing", "Using indirect questions like 'Wvae e' Het'raast' - Would you answer" },
            Explanation = "Politeness uses indirect questions: 'Wvae e' Het'raast?' (Would you answer?) offers choice and shows respect."
        },

        new Exercise
        {
            Id = 590,
            LessonId = 59,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Het'key en Het'raast' represent in philosophical discussion?",
            CorrectAnswer = "The dialectic process of learning through conversation",
            Hints = new List<string> { "Ask and answer", "Co-creation", "Learning together" },
            Variations = new List<string> { "Dialectic learning", "Collaborative understanding" },
            Explanation = "'Het'key en Het'raast' represents the dialectic process where both participants co-create understanding."
        },

        // ===========================================
        // LESSON 60: Final Integration: Master All 283 Words
        // Review lesson - no new vocabulary (celebrates mastery)
        // Cumulative: All vocabulary from Lessons 1-59
        // ===========================================

        new Exercise
        {
            Id = 591,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "How many vocabulary words have you mastered through Lessons 1-60?",
            CorrectAnswer = "283 words",
            Hints = new List<string> { "238 from Lessons 1-45", "45 from Lessons 46-60", "Complete foundation" },
            Variations = new List<string> { "283", "All 283 words" },
            Explanation = "You have mastered 283 vocabulary words - the complete Premortal foundation vocabulary!"
        },

        new Exercise
        {
            Id = 592,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "What are the Six Elements in Premortal?",
            CorrectAnswer = "Le'et, Kesh, Aar'aa, Waat'aa, Kek'ek, Nuu've",
            Hints = new List<string> { "Light, Darkness, Air", "Water, Fire, Nature", "Siks Elem" },
            Variations = new List<string>(),
            Explanation = "The Six Elements: Le'et (Light), Kesh (Darkness), Aar'aa (Air), Waat'aa (Water), Kek'ek (Fire), Nuu've (Nature)."
        },

        new Exercise
        {
            Id = 593,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Wvae e' Naa't i Mune Yaamo!",
            CorrectAnswer = "You know all words!",
            Hints = new List<string> { "Naa't = know", "Mune = all", "Celebration" },
            Variations = new List<string> { "You know all the words!", "You know all words", "You know all the words" },
            Explanation = "Wvae e' Naa't i Mune Yaamo! = You know all words! - Celebrating complete vocabulary mastery."
        },

        new Exercise
        {
            Id = 594,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Now, you are a person who speaks Premortal language with truth and strength!",
            CorrectAnswer = "Siit, Wvae e' Los e' Het i Yaamo Premortal Tel Lue en Innaar!",
            Hints = new List<string> { "Los e' Het = person who speaks", "Tel Lue en Innaar = with truth and strength", "Achievement" },
            Variations = new List<string> { "Siit, Wvae e' Los e' Het i Yaamo Premortal Tel Lue en Innaar" },
            Explanation = "Siit, Wvae e' Los e' Het i Yaamo Premortal Tel Lue en Innaar! = Honoring fluency achievement."
        },

        new Exercise
        {
            Id = 595,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Vek Naa't, Vek Innaar, Vek Le'et!",
            CorrectAnswer = "For wisdom, for strength, for light!",
            Hints = new List<string> { "Vek = for", "Triple dedication", "Blessing formula" },
            Variations = new List<string> { "For wisdom, for strength, for light" },
            Explanation = "Vek Naa't, Vek Innaar, Vek Le'et! = For wisdom, for strength, for light! - Traditional blessing."
        },

        new Exercise
        {
            Id = 596,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Remember the path, teach future people!",
            CorrectAnswer = "Rue'ten i Het'kaa, Naa't'taebae vek Los hir!",
            Hints = new List<string> { "Rue'ten = remember", "Naa't'taebae = teach", "Los hir = future people" },
            Variations = new List<string> { "Rue'ten i Het'kaa, Naa't'taebae vek Los hir" },
            Explanation = "Rue'ten i Het'kaa, Naa't'taebae vek Los hir! = Sacred responsibility to remember and teach."
        },

        new Exercise
        {
            Id = 597,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: Le'et lue set, Tel'tiem Mune!",
            CorrectAnswer = "Light with you, for all time!",
            Hints = new List<string> { "Le'et lue set = light with you", "Tel'tiem Mune = for all time", "Eternal blessing" },
            Variations = new List<string> { "Light with you, for all time" },
            Explanation = "Le'et lue set, Tel'tiem Mune! = Light with you, for all time! - Final blessing."
        },

        new Exercise
        {
            Id = 598,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: Blessing on you! Walk the good path!",
            CorrectAnswer = "Maa'raast lue Wvae! Het'kaa raast!",
            Hints = new List<string> { "Maa'raast = blessing", "Het'kaa raast = good path", "Farewell" },
            Variations = new List<string> { "Maa'raast lue Wvae Het'kaa raast" },
            Explanation = "Maa'raast lue Wvae! Het'kaa raast! = Traditional farewell blessing."
        },

        new Exercise
        {
            Id = 599,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "What can you now express with Premortal fluency?",
            CorrectAnswer = "Time, questions, reasoning, stories, conversations, relationships, counting, transformation",
            Hints = new List<string> { "Eight major domains", "Complete expression", "Full fluency" },
            Variations = new List<string>(),
            Explanation = "You can express time (past/present/future), ask questions, explain reasoning, tell stories, hold conversations, express relationships, count, and describe transformation!"
        },

        new Exercise
        {
            Id = 600,
            LessonId = 60,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Mune e' Hir'nevwae' mean about the spiritual path?",
            CorrectAnswer = "All is becoming - life is about constant transformation, not static perfection",
            Hints = new List<string> { "Mune = all", "Hir'nevwae = becoming", "Core philosophy" },
            Variations = new List<string> { "Everything transforms", "Constant becoming" },
            Explanation = "'Mune e' Hir'nevwae' (All is becoming) - the spiritual path is about constant transformation, not static perfection."
        },

        // ===========================================
        // LESSONS 61-65: Advanced Fluency (Circumlocution, Compounds, Storytelling, Philosophy, Conversation)
        // Review lessons - no new vocabulary, focus on creative expression
        // Cumulative: All vocabulary from Lessons 1-60
        // ===========================================

        new Exercise
        {
            Id = 601,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "What is circumlocution and why is it valued in Premortal?",
            CorrectAnswer = "Describing concepts with creative composition - forces clarity of thought",
            Hints = new List<string> { "Missing vocabulary is a feature", "Break into elements", "Creative description" },
            Variations = new List<string> { "Creative description", "Compositional thinking" },
            Explanation = "Circumlocution means describing without direct words - forces you to think deeply about elemental concepts."
        },

        new Exercise
        {
            Id = 602,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "How would you describe a computer using Premortal?",
            CorrectAnswer = "Hu'aak wok i Naa't raast raast",
            Hints = new List<string> { "Hu'aak = tool", "Wok = works", "Naa't = knowledge", "Very fast" },
            Variations = new List<string> { "Hu'aak Selest vek Naa't", "Rey i Hu'aak e' Ten i Mune Naa't" },
            Explanation = "Hu'aak wok i Naa't raast raast = Tool that works knowledge very very fast (computer)."
        },

        new Exercise
        {
            Id = 603,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "Describe an airplane using Premortal.",
            CorrectAnswer = "Hu'aak rey e' towo lue Aar'aa",
            Hints = new List<string> { "Hu'aak = tool", "rey = big", "towo = moves", "Aar'aa = air" },
            Variations = new List<string>(),
            Explanation = "Hu'aak rey e' towo lue Aar'aa = Big tool moves in air (airplane)."
        },

        new Exercise
        {
            Id = 604,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "Describe a telescope using Premortal.",
            CorrectAnswer = "Hu'aak vek Vaer i Selest vwr",
            Hints = new List<string> { "Hu'aak = tool", "vek = for", "Vaer = seeing", "Selest vwr = stars far" },
            Variations = new List<string>(),
            Explanation = "Hu'aak vek Vaer i Selest vwr = Tool for seeing stars far (telescope)."
        },

        new Exercise
        {
            Id = 605,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "Describe democracy using Premortal.",
            CorrectAnswer = "Mune Los e' Het i Het'vek",
            Hints = new List<string> { "Mune Los = all people", "Het = speak", "vek = for purpose" },
            Variations = new List<string> { "Mune Los e' Het i Het'maa Un" },
            Explanation = "Mune Los e' Het i Het'vek = All people speak for speaking-purpose (democracy)."
        },

        new Exercise
        {
            Id = 606,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Tel Yaamo Sil, Mii e' Het i Mune' mean?",
            CorrectAnswer = "With small language, I speak everything - limitation is liberation",
            Hints = new List<string> { "Yaamo Sil = small language", "Het i Mune = speak everything", "Constraint frees" },
            Variations = new List<string>(),
            Explanation = "'Tel Yaamo Sil, Mii e' Het i Mune' - With small language, I speak everything. The limitation is the liberation."
        },

        new Exercise
        {
            Id = 607,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "Why does Premortal philosophy teach that language should force clarity of thought?",
            CorrectAnswer = "When you must describe concepts elementally, you understand them better",
            Hints = new List<string> { "Break complexity into truth", "No hiding behind jargon", "Elemental thinking" },
            Variations = new List<string>(),
            Explanation = "Describing 'democracy' as 'all people speaking' forces you to understand democracy better than using one word."
        },

        new Exercise
        {
            Id = 608,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "Describe a love letter using Premortal.",
            CorrectAnswer = "Im'tae vek Kiki",
            Hints = new List<string> { "Im'tae = book", "vek = for", "Kiki = love" },
            Variations = new List<string>(),
            Explanation = "Im'tae vek Kiki = Book for love (love letter)."
        },

        new Exercise
        {
            Id = 609,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "Describe justice using Premortal.",
            CorrectAnswer = "Raast lue Mune",
            Hints = new List<string> { "Raast = good", "lue = with/in", "Mune = all" },
            Variations = new List<string> { "Raast lue Mune Los" },
            Explanation = "Raast lue Mune = Good with all (justice, fairness for everyone)."
        },

        new Exercise
        {
            Id = 610,
            LessonId = 61,
            Type = ExerciseType.Translation,
            Prompt = "How do the Six Elements provide a framework for circumlocution?",
            CorrectAnswer = "Any concept relates to Light, Darkness, Air, Water, Fire, or Nature",
            Hints = new List<string> { "Elemental connection", "Universal framework", "Ground abstractions" },
            Variations = new List<string>(),
            Explanation = "The Six Elements provide a framework - any concept can be described by relating it to these fundamental elements."
        },

        new Exercise
        {
            Id = 611,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "What are three-element compounds and give an example?",
            CorrectAnswer = "Stack three roots for precise expression - Kuur'kesh'rey (sky-dark-thing = cloud)",
            Hints = new List<string> { "Three roots combined", "Precise meaning", "Kuur'kesh'rey" },
            Variations = new List<string>(),
            Explanation = "Three-element compounds stack three roots: Kuur'kesh'rey = sky-dark-thing (cloud)."
        },

        new Exercise
        {
            Id = 612,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "What does ha'et'Le'et mean?",
            CorrectAnswer = "heart-light (joy, enlightened heart)",
            Hints = new List<string> { "ha'et = heart", "Le'et = light", "Metaphorical compound" },
            Variations = new List<string> { "joy", "enlightened heart" },
            Explanation = "ha'et'Le'et = heart-light (joy, enlightened heart). Metaphorical compound using elements."
        },

        new Exercise
        {
            Id = 613,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "What does Rue'Kesh mean?",
            CorrectAnswer = "mind-shadow (doubt, shadowed thinking)",
            Hints = new List<string> { "Rue = mind", "Kesh = shadow", "Mental state" },
            Variations = new List<string> { "doubt", "shadowed thinking" },
            Explanation = "Rue'Kesh = mind-shadow (doubt, shadowed thinking). Describes troubled mental state."
        },

        new Exercise
        {
            Id = 614,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "Create a compound for bicycle.",
            CorrectAnswer = "Hu'aak'Silae'tut",
            Hints = new List<string> { "Hu'aak = tool", "Silae = circle", "Tut = two" },
            Variations = new List<string>(),
            Explanation = "Hu'aak'Silae'tut = tool-circle-two (bicycle). Creative compound construction."
        },

        new Exercise
        {
            Id = 615,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "Create a compound for rainbow.",
            CorrectAnswer = "Le'et'Kol'Mune",
            Hints = new List<string> { "Le'et = light", "Kol = color", "Mune = all" },
            Variations = new List<string>(),
            Explanation = "Le'et'Kol'Mune = light-color-all (rainbow). All colors of light."
        },

        new Exercise
        {
            Id = 616,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "Create a compound for library.",
            CorrectAnswer = "Rosu'Im'tae'Naa't",
            Hints = new List<string> { "Rosu = home", "Im'tae = book", "Naa't = knowledge" },
            Variations = new List<string>(),
            Explanation = "Rosu'Im'tae'Naa't = home-book-knowledge (library). Place of books and knowledge."
        },

        new Exercise
        {
            Id = 617,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "Create a compound for hospital.",
            CorrectAnswer = "Rosu'Innaar'taebae",
            Hints = new List<string> { "Rosu = home", "Innaar = strength", "taebae = give" },
            Variations = new List<string>(),
            Explanation = "Rosu'Innaar'taebae = home-strength-give (hospital). Place that gives health/strength."
        },

        new Exercise
        {
            Id = 618,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "How do Premortal compounds evolve in the community?",
            CorrectAnswer = "Someone creates spontaneously, if useful others adopt it, becomes standard",
            Hints = new List<string> { "Spontaneous creation", "Community adoption", "Living language" },
            Variations = new List<string>(),
            Explanation = "Compounds evolve organically: created spontaneously, adopted if useful, become standard through use."
        },

        new Exercise
        {
            Id = 619,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Yaamo e' Silae - Hir'nevwae tel'tiem' mean?",
            CorrectAnswer = "Language is a circle - becoming all time (language evolves like living things)",
            Hints = new List<string> { "Yaamo = language", "Silae = circle", "Constant change" },
            Variations = new List<string>(),
            Explanation = "'Yaamo e' Silae - Hir'nevwae tel'tiem' - Language is a circle, becoming all time. Compounds grow and reform like living things."
        },

        new Exercise
        {
            Id = 620,
            LessonId = 62,
            Type = ExerciseType.Translation,
            Prompt = "Why can all compounds be broken back into components?",
            CorrectAnswer = "For clarity - maintains transparency and understanding",
            Hints = new List<string> { "Reversibility", "Transparency", "Understanding preserved" },
            Variations = new List<string>(),
            Explanation = "All compounds can be broken back into components for clarity - maintains transparency in communication."
        },

        new Exercise
        {
            Id = 621,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "How does repetition create emphasis in Premortal storytelling?",
            CorrectAnswer = "Rey = big, Rey rey = very big, Rey rey rey = extremely big",
            Hints = new List<string> { "Stacking modifiers", "Intensity through repetition", "Not weakness" },
            Variations = new List<string>(),
            Explanation = "Repetition creates emphasis: Rey (big), Rey rey (very big), Rey rey rey (extremely big). Artistic choice."
        },

        new Exercise
        {
            Id = 622,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "What is the Yaamo Sil Vor and why is it culturally significant?",
            CorrectAnswer = "Small-language challenge - storytelling competition judged on emotional impact per unique word",
            Hints = new List<string> { "Yaamo Sil = small language", "Vor = challenge", "Economy of expression" },
            Variations = new List<string>(),
            Explanation = "Yaamo Sil Vor (small-language challenge) - annual competition where elders judge emotional impact per unique word used."
        },

        new Exercise
        {
            Id = 623,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "How do you show anger through action rather than stating it directly?",
            CorrectAnswer = "Set e' Het Tel Innaar rey, Set e' Vaer Tel Kek'ek lue ha'et",
            Hints = new List<string> { "Show, don't tell", "Action reveals emotion", "Fire in heart" },
            Variations = new List<string>(),
            Explanation = "Show through action: 'Set e' Het Tel Innaar rey, Set e' Vaer Tel Kek'ek lue ha'et' (He speaks with great strength, sees with fire in heart)."
        },

        new Exercise
        {
            Id = 624,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "How do you use environment to create tense mood in a story?",
            CorrectAnswer = "Kesh rey e' Lue. Aar'aa e' Krii. Mune Los e' ha'et i Ferek.",
            Hints = new List<string> { "Darkness present", "Wind is cold", "People feel fear" },
            Variations = new List<string>(),
            Explanation = "'Kesh rey e' Lue. Aar'aa e' Krii. Mune Los e' ha'et i Ferek.' = Great darkness present. Wind is cold. All people feel fear."
        },

        new Exercise
        {
            Id = 625,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "What do the Six Elements provide as metaphors in storytelling?",
            CorrectAnswer = "ha'et Tel Le'et (hopeful), Rue Tel Kesh (troubled), Aar'aa Wvae (profound spirit)",
            Hints = new List<string> { "Heart with light", "Mind with shadow", "Deep wind/soul" },
            Variations = new List<string>(),
            Explanation = "Six Elements as metaphors: ha'et Tel Le'et (heart with light = hopeful), Rue Tel Kesh (mind with darkness = troubled)."
        },

        new Exercise
        {
            Id = 626,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "What makes short sentences effective in storytelling?",
            CorrectAnswer = "Build tension and drama - quick pace creates suspense",
            Hints = new List<string> { "Kesh e' towo.", "Ferek e' Lue.", "Dramatic tension" },
            Variations = new List<string>(),
            Explanation = "Short sentences build tension: 'Kesh e' towo. Ferek e' Lue. Set e' Het naa.' Creates dramatic pace."
        },

        new Exercise
        {
            Id = 627,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "What makes long sentences effective in storytelling?",
            CorrectAnswer = "Create flow and reflection - chains actions together with 'en'",
            Hints = new List<string> { "Besat... en... en...", "Flowing narrative", "Contemplative pace" },
            Variations = new List<string>(),
            Explanation = "Long sentences create flow: 'Besat... en... en...' chains actions for reflective, flowing narrative."
        },

        new Exercise
        {
            Id = 628,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "Why do Premortal storytellers value economy of expression?",
            CorrectAnswer = "Life is finite (300 words), but meaning is infinite (all possible stories)",
            Hints = new List<string> { "Constraint forces intention", "Every word matters", "Spiritual teaching" },
            Variations = new List<string>(),
            Explanation = "Economy mirrors spiritual teaching: life is finite (300 words), but meaning is infinite (all possible stories)."
        },

        new Exercise
        {
            Id = 629,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "How should stories end in Premortal tradition?",
            CorrectAnswer = "With proverbs or wisdom sayings for powerful impact",
            Hints = new List<string> { "Wisdom teaching", "Memorable closing", "Lesson learned" },
            Variations = new List<string>(),
            Explanation = "Stories should end with proverbs or wisdom sayings - makes powerful, memorable endings that teach."
        },

        new Exercise
        {
            Id = 630,
            LessonId = 63,
            Type = ExerciseType.Translation,
            Prompt = "What does it mean that master storytellers can make an audience weep with 50 words?",
            CorrectAnswer = "Economy, repetition, rhythm, and elemental metaphor create powerful emotion",
            Hints = new List<string> { "Less is more", "Intentional words", "Emotional impact" },
            Variations = new List<string>(),
            Explanation = "Master storytellers use economy, repetition, rhythm, and elemental metaphor to create powerful emotional impact with minimal words."
        },

        new Exercise
        {
            Id = 631,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do you express 'freedom' using Premortal?",
            CorrectAnswer = "Aar'aa e' towo key'lue",
            Hints = new List<string> { "Aar'aa = wind/soul", "towo = goes", "key'lue = wherever" },
            Variations = new List<string> { "Naa i vek", "Aar'aa Naa Hu'aam" },
            Explanation = "Aar'aa e' towo key'lue = wind/soul goes wherever (freedom). Air/soul moves without constraint."
        },

        new Exercise
        {
            Id = 632,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do you express 'wisdom' deeply using Premortal?",
            CorrectAnswer = "Naa't lue Aar'aa",
            Hints = new List<string> { "Naa't = knowledge", "lue = in", "Aar'aa = spirit/wind" },
            Variations = new List<string> { "Naa't vek Siks Elem" },
            Explanation = "Naa't lue Aar'aa = knowledge in wind/spirit (wisdom). Knowledge integrated into soul."
        },

        new Exercise
        {
            Id = 633,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do you express 'courage' deeply using Premortal?",
            CorrectAnswer = "Kek'ek lue ha'et Tel Naa't i Ferek",
            Hints = new List<string> { "Kek'ek = fire", "ha'et = heart", "Naa't i Ferek = knowing fear" },
            Variations = new List<string> { "Ferek naa, Wok yaa" },
            Explanation = "Kek'ek lue ha'et Tel Naa't i Ferek = fire in heart with knowledge of fear (courage despite knowing fear)."
        },

        new Exercise
        {
            Id = 634,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do you express 'consciousness' using Premortal?",
            CorrectAnswer = "Rue e' Naa't i Set Rue",
            Hints = new List<string> { "Rue = mind", "Naa't = knows", "Set Rue = itself-mind" },
            Variations = new List<string>(),
            Explanation = "Rue e' Naa't i Set Rue = Mind knows itself-mind (consciousness, self-awareness)."
        },

        new Exercise
        {
            Id = 635,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do you express 'eternity' using Premortal?",
            CorrectAnswer = "Tel'tiem Mune",
            Hints = new List<string> { "Tel'tiem = with-time", "Mune = all", "For all time" },
            Variations = new List<string> { "Tiem'et Naa'en" },
            Explanation = "Tel'tiem Mune = with-time all (for all time, eternity). Or Tiem'et Naa'en (time without-end)."
        },

        new Exercise
        {
            Id = 636,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do you express 'beauty' using Premortal?",
            CorrectAnswer = "Hu'aam e' Taebae i ha'et i Kiki en Rey",
            Hints = new List<string> { "Hu'aam = thing", "Taebae = gives", "Kiki en Rey = love and awe" },
            Variations = new List<string>(),
            Explanation = "Hu'aam e' Taebae i ha'et i Kiki en Rey = Thing gives heart feeling-of-love and size (beauty creates love and awe)."
        },

        new Exercise
        {
            Id = 637,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: The unexamined life is not worth living.",
            CorrectAnswer = "Los naa Vaer i Set Rue e' Los Naa raast",
            Hints = new List<string> { "Los naa Vaer = person not-sees", "Set Rue = self-mind", "Not-good" },
            Variations = new List<string>(),
            Explanation = "Los naa Vaer i Set Rue e' Los Naa raast = Person not-sees self-mind is person not-good (unexamined life not worth living)."
        },

        new Exercise
        {
            Id = 638,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: I think, therefore I am.",
            CorrectAnswer = "Mii e' Rue, aat Mii e' Lue",
            Hints = new List<string> { "Rue = think", "aat = because/therefore", "Lue = am/exist" },
            Variations = new List<string>(),
            Explanation = "Mii e' Rue, aat Mii e' Lue = I think, because/therefore I am/exist."
        },

        new Exercise
        {
            Id = 639,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "Why does Premortal teach 'Yaamo Sil e' Key vek Naa't Rey'?",
            CorrectAnswer = "Small language is what/tool for big knowledge - limitation expands thought",
            Hints = new List<string> { "Yaamo Sil = small language", "Naa't Rey = big knowledge", "Constraint liberates" },
            Variations = new List<string>(),
            Explanation = "'Yaamo Sil e' Key vek Naa't Rey' - Small language is tool for big knowledge. Limitation creates expansion in thought."
        },

        new Exercise
        {
            Id = 640,
            LessonId = 64,
            Type = ExerciseType.Translation,
            Prompt = "How do all abstract concepts relate to the Seven Elements?",
            CorrectAnswer = "Every concept connects to Light, Shadow, Wind, Earth, Water, Fire, or Life",
            Hints = new List<string> { "Elemental framework", "Ground abstractions", "Universal connection" },
            Variations = new List<string>(),
            Explanation = "All abstract concepts ultimately relate to the Seven Elements - provides framework for grounding abstractions in reality."
        },

        new Exercise
        {
            Id = 641,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "How do you describe your job as a teacher using Premortal?",
            CorrectAnswer = "Mii e' Naa't'taebae vek Maalaam Sil",
            Hints = new List<string> { "Naa't'taebae = knowledge-giver", "Maalaam Sil = small children", "Job description" },
            Variations = new List<string>(),
            Explanation = "Mii e' Naa't'taebae vek Maalaam Sil = I am knowledge-giver for small children (teacher)."
        },

        new Exercise
        {
            Id = 642,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "How do you describe your job as a programmer using Premortal?",
            CorrectAnswer = "Mii e' Wok i Yaamo vek Hu'aak'Naa't",
            Hints = new List<string> { "Wok i Yaamo = work words/language", "Hu'aak'Naa't = tool-knowledge", "Code writing" },
            Variations = new List<string>(),
            Explanation = "Mii e' Wok i Yaamo vek Hu'aak'Naa't = I work words/language for tool-knowledge (programmer writing code for computers)."
        },

        new Exercise
        {
            Id = 643,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "How do you ask for clarification when you don't understand a compound?",
            CorrectAnswer = "Key e' Si?",
            Hints = new List<string> { "Key = what", "Si = this", "Simple question" },
            Variations = new List<string> { "Key e' Si" },
            Explanation = "'Key e' Si?' (What is this?) - simple clarification request when you don't understand a compound."
        },

        new Exercise
        {
            Id = 644,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Hu'aak'Het'maa Selest' mean?",
            CorrectAnswer = "tool-speaking celestial (phone)",
            Hints = new List<string> { "Hu'aak = tool", "Het'maa = speaking", "Selest = celestial/far" },
            Variations = new List<string>(),
            Explanation = "Hu'aak'Het'maa Selest = tool-speaking celestial (phone). Tool for speaking across distances."
        },

        new Exercise
        {
            Id = 645,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "What does 'Rosu'Innaar'taebae' mean?",
            CorrectAnswer = "home-strength-give (hospital)",
            Hints = new List<string> { "Rosu = home", "Innaar = strength", "taebae = give" },
            Variations = new List<string>(),
            Explanation = "Rosu'Innaar'taebae = home-strength-give (hospital). Place that gives health/strength."
        },

        new Exercise
        {
            Id = 646,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "What is the appropriate length for circumlocutions in conversation?",
            CorrectAnswer = "Balance brevity with clarity - not too short, not exhaustingly long",
            Hints = new List<string> { "Clear and compact", "Context matters", "Just right" },
            Variations = new List<string>(),
            Explanation = "Balance brevity with clarity: 'Hu'aak'Het'maa Selest' is just right - clear, compact, poetic."
        },

        new Exercise
        {
            Id = 647,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "How do conversation partners build shared vocabulary during dialogue?",
            CorrectAnswer = "First mention uses full description, later shortened because context established",
            Hints = new List<string> { "Full then short", "Context builds", "Collaborative" },
            Variations = new List<string>(),
            Explanation = "First mention: 'Rosu'Innaar'taebae', later: 'Rosu'Innaar' - shortened because context is established."
        },

        new Exercise
        {
            Id = 648,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "What is the natural rhythm of Premortal conversation?",
            CorrectAnswer = "Call-and-response: question, brief answer, follow-up creates natural flow",
            Hints = new List<string> { "Question-answer pattern", "Brief exchanges", "Natural flow" },
            Variations = new List<string>(),
            Explanation = "Call-and-response rhythm: question, brief answer, follow-up. Creates natural conversational flow."
        },

        new Exercise
        {
            Id = 649,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "Why is collaborative construction valued in Premortal conversation?",
            CorrectAnswer = "When someone struggles, others help find descriptions - cooperation over competition",
            Hints = new List<string> { "Help each other", "Not rude", "Shared understanding" },
            Variations = new List<string>(),
            Explanation = "Collaborative construction is cooperation, not interruption. When one struggles, others offer help to build shared understanding."
        },

        new Exercise
        {
            Id = 650,
            LessonId = 65,
            Type = ExerciseType.Translation,
            Prompt = "What is the ultimate goal of Premortal conversation?",
            CorrectAnswer = "Authentic connection, not perfect grammar - shared understanding through cooperation",
            Hints = new List<string> { "Connection over perfection", "Understanding unity", "Tel Yaamo Sil, Mii e' Ten i ha'et Un" },
            Variations = new List<string>(),
            Explanation = "Goal is authentic connection, not perfect grammar. 'Tel Yaamo Sil, Mii e' Ten i ha'et Un' - With small language, I take one heart (unity)."
        }

    };

    /// <summary>
    /// Gets all exercises for a specific lesson.
    /// </summary>
    public static List<Exercise> GetExercisesForLesson(int lessonId)
    {
        return _exercises.Where(e => e.LessonId == lessonId).ToList();
    }

    /// <summary>
    /// Gets a specific exercise by ID.
    /// </summary>
    public static Exercise? GetExercise(int exerciseId)
    {
        return _exercises.FirstOrDefault(e => e.Id == exerciseId);
    }

    /// <summary>
    /// Gets all exercises across all lessons.
    /// </summary>
    public static List<Exercise> GetAllExercises()
    {
        return _exercises.ToList();
    }
}
