using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static lesson content for the curriculum.
/// Contains 8 foundation lessons covering Premortal sounds, grammar, and basic sentence construction.
/// </summary>
public static class LessonData
{
    private static readonly Dictionary<int, Lesson> _lessons = new()
    {
        {
            1, new Lesson
            {
                Id = 1,
                Title = "Sounds of Premortal: Vowels",
                Content = @"Welcome to learning the sounds of Premortal!

The Premortal language uses Spanish-style vowel pronunciation. Every vowel is spoken clearly and consistently - there are no irregular pronunciations or silent letters.

**Vowel Pronunciation:**
- a = 'ah' as in 'father'
- e = 'eh' as in 'set'
- i = 'ee' as in 'see'
- o = 'oh' as in 'note'
- u = 'oo' as in 'boot'

**Example Words:**
- Raast (rahst) = good
- Le'et (leh-eht) = sun, light
- Mii (mee) = I, we
- Los (lohs) = person
- Nuu've (noo-veh) = nature, tree

**Practice:**
Read these words aloud and practice pronouncing each vowel clearly. Remember: what you see is what you say!",
                VocabularyWords = new List<string>
                {
                    "Raast (rahst) - good",
                    "Le'et (leh-eht) - sun, light",
                    "Mii (mee) - I, we",
                    "Los (lohs) - person",
                    "Nuu've (noo-veh) - nature, tree"
                },
                GrammarRules = new List<string>
                {
                    "Every letter in Premortal is pronounced - no silent letters",
                    "Vowels follow the Spanish pronunciation model consistently"
                },
                CulturalContext = "Premortal was designed with phonetic clarity so that sacred words could be spoken and understood by all, creating unity through consistent pronunciation.",
                OrderIndex = 1,
                RequiredForCompletion = true
            }
        },
        {
            2, new Lesson
            {
                Id = 2,
                Title = "Sounds of Premortal: Consonants and Glottal Stops",
                Content = @"Now let's learn about consonants and a special Premortal sound: the glottal stop.

**Consonants:**
Premortal consonants are pronounced as they appear in English, with no special rules or irregular sounds. The letters b, d, f, g, h, k, l, m, n, p, r, s, t, v, w are all pronounced consistently.

**The Apostrophe ('):**
The apostrophe represents a glottal stop - a brief pause or closure in the throat. It marks emphasis or separation between syllables. This is the one special sound in Premortal.

**Example:**
- Le'et (leh-eht) - The apostrophe creates a soft stop between syllables
- ha'et (hah-eht) - Feel, heart
- Aar'aa (ahr-ah) - Air, wind

**Words with Glottal Stops:**
- Le'et = sun, light
- ha'et = feel, heart
- Nuu've = nature, tree
- Aar'aa = air, wind
- Kek'ek = fire
- Waat'aa = water
- e' = grammar particle (separates subject from verb)
- i = grammar particle (marks object)

**Practice:**
Say each word slowly, pausing briefly at the apostrophe. The glottal stop is subtle but important!",
                VocabularyWords = new List<string>
                {
                    "Le'et (leh-eht) - sun, light",
                    "ha'et (hah-eht) - feel, heart",
                    "Nuu've (noo-veh) - nature, tree",
                    "Aar'aa (ahr-ah) - air, wind",
                    "Kek'ek (kek-ek) - fire",
                    "Waat'aa (waht-ah) - water",
                    "e' (eh) - particle: separates subject from verb",
                    "i (ee) - particle: marks object"
                },
                GrammarRules = new List<string>
                {
                    "The apostrophe (') marks a glottal stop - a brief pause in the throat",
                    "Glottal stops often mark emphasis or separate syllables for clarity"
                },
                CulturalContext = "The glottal stop connects Premortal to its spiritual origins, where pauses carried sacred meaning and emphasis revealed divine intention.",
                OrderIndex = 2,
                RequiredForCompletion = true
            }
        },
        {
            3, new Lesson
            {
                Id = 3,
                Title = "The Phonetic Nature of Premortal",
                Content = @"One of the most beautiful aspects of Premortal is its complete phonetic consistency.

**Phonetic Clarity:**
Premortal is 100% phonetic - every letter is spoken exactly as written. There are no silent letters or irregular pronunciations. The written form directly mirrors the spoken sound.

**What You See Is What You Say:**
- If you can read it, you can pronounce it
- If you can hear it, you can write it
- No memorization of irregular spellings needed

**Example Words:**
- Raast = pronounced exactly as 'rahst'
- Le'et = pronounced exactly as 'leh-eht'
- Mii = pronounced exactly as 'mee'
- Wok = pronounced exactly as 'wohk'
- Het = pronounced exactly as 'heht'

**Why This Matters:**
This phonetic clarity was essential for Premortal's role as a celestial language. Sacred knowledge could not be obscured by irregular pronunciation or confusing spelling rules.

**Practice:**
Read any Premortal word aloud using the vowel rules from Lesson 1. Quick recap: a='ah', e='eh', i='ee', o='oh', u='oo'. You'll pronounce it correctly every time!",
                VocabularyWords = new List<string>
                {
                    "Raast (rahst) - good",
                    "Le'et (leh-eht) - sun, light",
                    "Mii (mee) - I, we",
                    "Los (lohs) - person, people, human",
                    "Wok (wohk) - work, do, make",
                    "Het (heht) - speak, language"
                },
                GrammarRules = new List<string>
                {
                    "Premortal is always written phonetically",
                    "Each word is spoken exactly as it is seen - what you see is what you say"
                },
                CulturalContext = "Phonetic clarity was essential for Premortal's role as a celestial language - sacred knowledge could not be obscured by irregular pronunciation.",
                OrderIndex = 3,
                RequiredForCompletion = true
            }
        },
        {
            4, new Lesson
            {
                Id = 4,
                Title = "Basic Sentence Structure: Subject-Verb-Object",
                Content = @"Now that you understand Premortal sounds, let's learn how to build sentences!

**SVO Structure:**
Premortal follows a Subject-Verb-Object (SVO) pattern, similar to English and Spanish.

**The Pattern:**
1. Subject (who/what is doing the action)
2. Verb (the action)
3. Object (who/what receives the action)

**Modifiers Follow Nouns:**
In Premortal, descriptive words come AFTER the noun they describe.

**Example:**
- Los raast = person good = 'good person'
- Not 'raast Los' (this would be incorrect)

**Simple Examples:**
- Los raast = person good = 'good person' (modifier follows noun)
- Nuu've raast = nature good = 'healthy tree' (modifier follows noun)

**Note:**
Complete sentences in Premortal use grammar particles (e' and i) to separate sentence parts. We'll learn these particles in Lesson 5, which will help you build full sentences like 'Mii e' wok' (I work) and 'Set e' het' (They speak).

**Why This Order:**
SVO structure reflects the natural flow of thought - actor, action, recipient. Modifiers following nouns creates a rhythm from general to specific.

**Practice:**
Try building simple sentences: pick a subject (who), add a verb (action), then describe with a modifier (quality).",
                VocabularyWords = new List<string>
                {
                    "Mii (mee) - I, we",
                    "Set (seht) - he, she, they",
                    "Wvae (wvah-eh) - you",
                    "Los (lohs) - person",
                    "Wok (wohk) - work, do",
                    "Het (heht) - speak"
                },
                GrammarRules = new List<string>
                {
                    "Premortal follows Subject-Verb-Object (SVO) word order",
                    "Modifiers always follow the noun they describe (Los raast = person good = good person)"
                },
                CulturalContext = "SVO structure reflects the natural flow of thought in the heavenly realm - actor, action, recipient - a rhythm that guided all existence.",
                OrderIndex = 4,
                RequiredForCompletion = true
            }
        },
        {
            5, new Lesson
            {
                Id = 5,
                Title = "Grammar Particles: e' and i",
                Content = @"Premortal uses two essential grammar particles to clarify sentence structure.

**The Two Key Particles:**

**e' (eh):**
Separates the subject from the verb. Think of it as a bridge between 'who' and 'what they do'.

**i (ee):**
Introduces the direct object. It signals 'this is what receives the action'.

**Examples:**
- Mii e' wok = I work (subject + separator + verb)
- Mii e' het = I speak (subject + separator + verb)
- Mii e' wok i yaamo = I work words = 'I speak' (subject + separator + verb + object-marker + object)
- Mii e' het i yaamo mii Matthew = I speak my name: Matthew

**Breaking Down a Sentence:**
'Mii e' wok i yaamo'
- Mii = I (subject)
- e' = [separates subject from verb]
- wok = work/do (verb)
- i = [introduces object]
- yaamo = words (object)
- Translation: 'I make words' = 'I speak'

**Why Particles Matter:**
Without these particles, sentence meaning becomes unclear. They create order and prevent ambiguity in Premortal communication.

**Practice:**
Try adding e' and i to simple sentences:
- Mii e' het = I speak
- Set e' wok i Los = They work (with) person",
                VocabularyWords = new List<string>
                {
                    "e' (eh) - particle: separates subject from verb",
                    "i (ee) - particle: introduces direct object",
                    "Mii (mee) - I, we",
                    "Wok (wohk) - work, do, make",
                    "Het (heht) - speak",
                    "Yaamo (yah-moh) - word, name",
                    "Los (lohs) - person"
                },
                GrammarRules = new List<string>
                {
                    "e' separates subject from verb",
                    "i introduces the direct object",
                    "Particles are essential for sentence clarity in Premortal"
                },
                CulturalContext = "Particles act as sacred separators, creating order and meaning in the divine language - without them, chaos would replace clarity.",
                OrderIndex = 5,
                RequiredForCompletion = true
            }
        },
        {
            6, new Lesson
            {
                Id = 6,
                Title = "Pronouns: I, You, and They",
                Content = @"Premortal pronouns are elegant and simple - they never change form.

**The Three Core Pronouns:**

**Mii (mee):**
I, we, my, our
- Covers first person (singular and plural)
- Context determines exact meaning

**Set (seht):**
he, she, it, they, their
- Covers third person (all genders)
- Context determines singular vs plural

**Wvae (wvah-eh):**
you, your
- Covers second person (singular and plural)
- Context determines exact meaning

**Key Feature:**
Pronouns don't inflect - they stay the same regardless of use. Context tells you whether it's singular/plural or possessive/subject.

**Examples:**
- Mii e' wok i yaamo = I make words (I speak)
- Mii e' het i yaamo mii Matthew = I speak my name: Matthew
- Wvae e' ha'et i raast? = Are you feeling good? (How are you?)
- Set e' lik'ek i berii = He eats fruit
- Wvae e' Los raast = You are a good person

**Cultural Significance:**
Premortal pronouns blur boundaries between singular and plural, reflecting the unity of all beings in the celestial realm.",
                VocabularyWords = new List<string>
                {
                    "Mii (mee) - I, we, my, our",
                    "Set (seht) - he, she, it, they, their",
                    "Wvae (wvah-eh) - you, your"
                },
                GrammarRules = new List<string>
                {
                    "Pronouns are fixed and do not change form",
                    "Context determines singular vs plural and possessive vs subject"
                },
                CulturalContext = "Premortal pronouns blur boundaries between singular and plural, reflecting the unity of all beings in the celestial realm.",
                OrderIndex = 6,
                RequiredForCompletion = true
            }
        },
        {
            7, new Lesson
            {
                Id = 7,
                Title = "Essential Vocabulary: People and Actions",
                Content = @"Let's learn the most important words in Premortal - words about people and what they do.

**Core Vocabulary:**

**Los (lohs):**
person, people, human
- Can also be used as a verb: to personify, humanize
- Example: 'Wvae e' Los raast' = You are a good person

**Het (heht):**
speak, language, communication
- Also used as a greeting: 'Het!' = Hello!
- Example: 'Mii e' het i yaamo mii Matthew' = I speak my name: Matthew

**Wok (wohk):**
work, do, make, create
- Very versatile verb for any productive action
- Example: 'Mii e' wok i yaamo' = I work words = I speak

**Yaamo (yah-moh):**
word, name
- Used for both spoken words and personal names

**Raast (rahst):**
good, positive, simple
- Common modifier for positive quality
- Example: 'Los raast' = good person

**Maal (mahl):**
bad, negative, sad
- Opposite of raast
- Example: 'Los maal' = bad person, 'Mii e' ha'et i maal' = I feel sad

**ha'et (hah-eht):**
feel, heart, emotion
- Used to express feelings and emotions
- Example: 'Mii e' ha'et i kiki' = I feel love, 'Wvae e' ha'et i raast?' = How are you feeling?

**Flexibility:**
Many Premortal words serve multiple functions (noun, verb, modifier). Context determines usage. This simplicity and flexibility are core to Premortal design.

**Practice Sentence:**
'Mii e' wok i yaamo' = I work words = I speak

These words form the foundation of all Premortal expression!",
                VocabularyWords = new List<string>
                {
                    "Los (lohs) - person, people, human",
                    "Het (heht) - speak, language (also: Hello!)",
                    "Wok (wohk) - work, do, make, create",
                    "Yaamo (yah-moh) - word, name",
                    "Raast (rahst) - good, positive, simple",
                    "Maal (mahl) - bad, negative, sad",
                    "ha'et (hah-eht) - feel, heart, emotion",
                    "Kiki (kee-kee) - affection, love"
                },
                GrammarRules = new List<string>
                {
                    "Many Premortal words serve multiple functions (noun, verb, modifier) - context determines usage",
                    "Simplicity and flexibility are core to Premortal design"
                },
                CulturalContext = "These words form the foundation of all Premortal expression - speaking of people, actions, and moral quality.",
                OrderIndex = 7,
                RequiredForCompletion = true
            }
        },
        {
            8, new Lesson
            {
                Id = 8,
                Title = "Building Your First Sentences",
                Content = @"Now let's put everything together and build complete Premortal sentences!

**Combining What You've Learned:**
- Pronouns (Mii, Set, Wvae)
- Particles (e', i)
- Verbs (wok, het, ha'et)
- Nouns and modifiers (Los, yaamo, raast)

**Example Sentences:**

**1. Greetings:**
Het!
= Hello!

**2. Asking How Someone Is:**
Wvae e' ha'et i raast?
= Are you feeling good? = How are you?

**3. Introducing Yourself:**
Mii e' het i yaamo mii Matthew
= I speak my name: Matthew

**4. Saying Someone Is Good:**
Wvae e' Los raast
= You are a good person

**5. Expressing Action:**
Mii e' wok i yaamo
= I make words = I speak

**Breaking Down Sentence #5:**
- Mii = I
- e' = [separator]
- wok = work/make
- i = [object marker]
- yaamo = words
- Result: 'I make words' = 'I speak'

**Your First Complete Sentences:**
You can now introduce yourself, greet others, and express basic actions in Premortal! These sentences connect you to the ancient speakers of this celestial tongue.

**Practice:**
Try creating your own introduction using 'Mii e' het i yaamo mii [your name]'!",
                VocabularyWords = new List<string>
                {
                    "Mii (mee) - I, we, my, our",
                    "Set (seht) - he, she, it, they",
                    "Wvae (wvah-eh) - you, your",
                    "e' (eh) - particle: separator",
                    "i (ee) - particle: object marker",
                    "Het (heht) - speak, hello",
                    "ha'et (hah-eht) - feel, heart",
                    "Wok (wohk) - work, do, make",
                    "Yaamo (yah-moh) - word, name",
                    "Los (lohs) - person",
                    "Raast (rahst) - good"
                },
                GrammarRules = new List<string>
                {
                    "Combine pronouns, particles (e', i), verbs, and nouns to build meaningful sentences",
                    "SVO order with particles creates clear, unambiguous meaning"
                },
                CulturalContext = "Your first complete sentences in Premortal connect you to the ancient speakers of this celestial tongue.",
                OrderIndex = 8,
                RequiredForCompletion = true
            }
        },
        {
            9, new Lesson
            {
                Id = 9,
                Title = "Asking Questions with 'key'",
                Content = @"Now let's learn how to ask questions in Premortal!

**The Question Word 'key':**
In Premortal, 'key' means 'what' or 'which'. Use it to form questions that seek information.

**Question Formation:**
- 'key' can appear at the start of the sentence
- Or 'key' can appear in the relevant position within the sentence
- Tone and context help interpret the question
- Questions are direct and purposeful in Premortal

**Examples:**
- Key wok e' set? = What does he do?
- Set e' wok i hu'aak? = Is he working with a tool?
- Key yaamo e' Los? = What is the person's name?

**Yes/No Questions:**
Questions that need yes/no answers don't require 'key'. Use rising intonation or context instead.
- Wvae e' ha'et i raast? = Are you feeling good? (Yes/no question)

**Practice:**
Try forming questions using 'key' with the vocabulary you've learned. Remember: clarity of inquiry is valued over politeness rituals.",
                VocabularyWords = new List<string>
                {
                    "key (kay) - what, which",
                    "Set (seht) - he, she, they",
                    "wok (wohk) - work, do",
                    "hu'aak (hoo-ahk) - tool",
                    "Mii (mee) - I, we",
                    "yaamo (yah-moh) - word, name",
                    "Los (lohs) - person",
                    "Wvae (wvah-eh) - you"
                },
                GrammarRules = new List<string>
                {
                    "Use 'key' to form 'what' or 'which' questions",
                    "Yes/no questions rely on context and tone",
                    "'key' can be placed at sentence start or within the sentence"
                },
                CulturalContext = "Questions in Premortal are direct and purposeful - the language values clarity of inquiry over politeness rituals.",
                OrderIndex = 9,
                RequiredForCompletion = true
            }
        },
        {
            10, new Lesson
            {
                Id = 10,
                Title = "Negation with 'Naa'",
                Content = @"Learn to express negation and refusal in Premortal.

**The Negation Word 'Naa':**
'Naa' means 'no' or 'not'. It's used to negate verbs, adjectives, and entire statements.

**Negation Rules:**
- 'Naa' typically appears BEFORE the verb or adjective being negated
- 'Naa' can be standalone (""No!"") or part of a sentence
- Double negatives don't exist - single negation is clear
- Negation is direct and carries finality

**Examples:**
- Mii naa wok = I am not working
- Naa! Los maal = No! Bad person
- Set naa raast = He/She is not good
- Mii naa ha'et i kiki = I do not feel love

**Standalone Negation:**
- Naa! = No!
- Naa, Mii naa wok = No, I am not working

**Practice:**
Practice negating sentences you've learned. Place 'Naa' before the word you want to negate. Remember: negation in Premortal is direct and unambiguous.",
                VocabularyWords = new List<string>
                {
                    "Naa (nah) - no, not",
                    "Mii (mee) - I, we",
                    "wok (wohk) - work, do",
                    "Set (seht) - he, she, they",
                    "Los (lohs) - person",
                    "raast (rahst) - good",
                    "maal (mahl) - bad, negative",
                    "ha'et (hah-eht) - feel, heart",
                    "kiki (kee-kee) - love"
                },
                GrammarRules = new List<string>
                {
                    "'Naa' negates verbs and adjectives",
                    "'Naa' can be standalone or within sentence",
                    "Place 'Naa' before the word being negated"
                },
                CulturalContext = "Negation in Premortal is direct - 'Naa' carries finality and clarity, reflecting the celestial value of truth over ambiguity.",
                OrderIndex = 10,
                RequiredForCompletion = true
            }
        },
        {
            11, new Lesson
            {
                Id = 11,
                Title = "Chaining Modifiers for Description",
                Content = @"Let's expand your ability to describe things with multiple modifiers!

**Review: Modifiers Follow Nouns**
In Lesson 4, you learned that modifiers come AFTER the noun they describe. Now we'll learn to chain multiple modifiers.

**Chaining Modifiers:**
- Multiple modifiers can be chained after a noun
- Order flows from general to specific
- Modifiers can describe verbs too (Het raast = speak well/kindly)
- Each modifier adds another layer of description

**Examples:**
- Los raast sil = good small person = good young person
- Het raast = to speak well / kindly
- Nuu've rey raast = big good tree = great healthy tree
- Le'et rey krii = big cold sun (large sun in cold/winter)

**Modifier Order:**
Noun + quality + size + other attributes
- Los (person) + raast (good) + sil (small) = good young person
- Nuu've (tree) + rey (big) + raast (good) = great healthy tree

**Practice:**
Try chaining modifiers with the nouns you know. Start with the noun, add a quality, then add size or other attributes. Remember: the flow from general to specific reveals truth progressively.",
                VocabularyWords = new List<string>
                {
                    "Los (lohs) - person",
                    "Nuu've (noo-veh) - nature, tree",
                    "Het (heht) - speak, language",
                    "raast (rahst) - good",
                    "maal (mahl) - bad",
                    "rey (reh) - big, large",
                    "sil (seel) - small, little",
                    "krii (kree) - cold",
                    "Le'et (leh-eht) - sun, light"
                },
                GrammarRules = new List<string>
                {
                    "Modifiers always follow the noun/verb they describe",
                    "Multiple modifiers chain from general to specific",
                    "Modifier order: noun + quality + size + other attributes"
                },
                CulturalContext = "The flow from general to specific mirrors the Premortal philosophy of revealing truth progressively - the essence first, then the details.",
                OrderIndex = 11,
                RequiredForCompletion = true
            }
        },
        {
            12, new Lesson
            {
                Id = 12,
                Title = "Building Compound Concepts",
                Content = @"Learn to express complex ideas through elegant word combinations!

**Compound Concept Formation:**
Premortal combines two words to form compound meanings that express complex ideas with simplicity.

**Compound Rules:**
- Two words combined to form compound meaning
- First term = main concept
- Second term = refines or modifies the first
- No spaces or separators - words flow together as one phrase
- Order matters: main concept first, modifier second

**Examples:**
- Le'et kesh = sun darkness = eclipse (darkness of the sun)
- Hu'aak wok = tool work = machine (work-tool)
- Het los = speak person = human language (person-speech)
- yaamo rey = word big = important word

**More Compounds:**
- Kek'ek Le'et = fire light = flame/blaze
- Waat'aa krii = water cold = ice

**Practice:**
Try creating compound concepts by combining vocabulary words. Think about what main concept you want to express, then add a refining word. Remember: complex ideas emerge from simple combinations, just as all creation emerges from fundamental elements.",
                VocabularyWords = new List<string>
                {
                    "Le'et (leh-eht) - sun, light",
                    "kesh (kesh) - darkness, shadow",
                    "Hu'aak (hoo-ahk) - tool",
                    "wok (wohk) - work, do",
                    "Het (heht) - speak, language",
                    "Los (lohs) - person",
                    "yaamo (yah-moh) - word, name",
                    "Kek'ek (kek-ek) - fire",
                    "Waat'aa (waht-ah) - water"
                },
                GrammarRules = new List<string>
                {
                    "Compound words combine main concept + refining concept",
                    "First word establishes core meaning, second word narrows it",
                    "No spaces or separators in compounds - they flow as one phrase"
                },
                CulturalContext = "Compound formation reflects Premortal's elegance - complex ideas expressed through simple combinations, mirroring how all creation emerges from fundamental elements.",
                OrderIndex = 12,
                RequiredForCompletion = true
            }
        },
        {
            13, new Lesson
            {
                Id = 13,
                Title = "Prepositions: Space and Relationships",
                Content = @"Learn the five core prepositions that define relationships in space and meaning!

**The Five Core Prepositions:**

**Tel** (tehl) = with, next to, beside
- Indicates accompaniment or proximity
- Example: Mii e' wok tel Wvae = I work with you

**Bor** (bohr) = under, below
- Indicates spatial relationship beneath
- Example: Los lue bor Nuu've = Person is under the tree

**Nii** (nee) = above, on top
- Indicates spatial relationship above
- Example: Le'et lue nii = The sun is above

**aat** (aht) = from, by, because of
- Indicates origin or causation
- Example: Hu'aak aat mii = A tool from me

**Lue** (loo-eh) = in, at, on
- Indicates location or position
- Example: Set lue Vaa'saa = He is in the house

**Important Rule:**
Prepositions appear BEFORE the noun they relate to (unlike modifiers which follow).
- Pattern: preposition + noun
- Example: Tel Los (with person), Lue Vaa'saa (in house)

**Practice:**
Use these prepositions to describe spatial relationships and origins. Remember: every being and object exists in relationship to others, never in isolation.",
                VocabularyWords = new List<string>
                {
                    "Tel (tehl) - with, beside",
                    "Bor (bohr) - under, below",
                    "Nii (nee) - above, on",
                    "aat (aht) - from, by",
                    "Lue (loo-eh) - in, at, on",
                    "Vaa'saa (vah-sah) - house",
                    "Los (lohs) - person",
                    "Hu'aak (hoo-ahk) - tool",
                    "Mii (mee) - I, we",
                    "Set (seht) - he, she, they",
                    "Wvae (wvah-eh) - you"
                },
                GrammarRules = new List<string>
                {
                    "Prepositions come BEFORE the noun they relate to",
                    "Tel = with/beside, Bor = under, Nii = above, aat = from/by, Lue = in/at",
                    "Prepositions clarify spatial, relational, and causal relationships"
                },
                CulturalContext = "Prepositions in Premortal define the sacred geometry of existence - every being and object exists in relationship to others, never in isolation.",
                OrderIndex = 13,
                RequiredForCompletion = true
            }
        },
        {
            14, new Lesson
            {
                Id = 14,
                Title = "Expressing Emphasis and Emotion",
                Content = @"Learn how to intensify emotion and add emphasis through repetition!

**Emphasis Through Repetition:**
Premortal uses repetition to add emphasis or intensify emotion. This technique echoes the sacred rhythms of creation.

**Repetition Rules:**
- Repeat words 2-3 times (not more)
- Works with emotion words: kiki kiki (really love!)
- Works with quality adjectives: raast raast (very good!)
- Works with verbs: wok wok (working hard)
- Repetition intensifies the meaning

**Examples with Emotion Words:**
- Mii kiki kiki! = I really love!
- Mii ha'et i maal maal = I feel very sad

**Examples with Quality Words:**
- Raast tu! = So good! / Really good!
- Los raast raast! = Very good person!

**Examples with Verbs:**
- wok wok = working hard / working intensely
- het het = speak loudly / speak passionately

**Cultural Significance:**
Repetition honors the power of feeling. When the divine speaks truth, it reverberates. Emotional repetition is authentic expression of the soul.

**Practice:**
Try repeating emotion words, quality words, and verbs to add emphasis. Use 2-3 repetitions for intensity. Remember: emotional repetition reveals authenticity.",
                VocabularyWords = new List<string>
                {
                    "kiki (kee-kee) - love",
                    "raast (rahst) - good",
                    "maal (mahl) - bad, sad",
                    "wok (wohk) - work, do",
                    "het (heht) - speak",
                    "ha'et (hah-eht) - feel, heart"
                },
                GrammarRules = new List<string>
                {
                    "Repeat words 2-3 times for emphasis",
                    "Repetition intensifies emotion or meaning",
                    "Common with emotion words, quality adjectives, and action verbs"
                },
                CulturalContext = "Repetition echoes the sacred rhythms of creation - when the divine speaks truth, it reverberates. Emotional repetition honors the power of feeling in Premortal culture.",
                OrderIndex = 14,
                RequiredForCompletion = true
            }
        },
        {
            15, new Lesson
            {
                Id = 15,
                Title = "Interjections: Spontaneous Emotion",
                Content = @"Learn to express spontaneous emotion with interjections!

**Premortal Interjections:**
Interjections are standalone exclamations that express immediate emotional response.

**Common Interjections:**

**aaw!** (ah-oo) = Ah! / Oh! / Wow!
- Expresses surprise, wonder, realization
- Example: Aaw! = Wow!
- Example: Aaw set e' maal = Oh, they are sad

**raast!** (rahst) = Great! / Good!
- Expresses approval, celebration
- Example: Raast! Set e' wok i raast! = Great! He works well!

**maal!** (mahl) = Oh no! / Bad!
- Expresses disappointment, concern
- Example: Maal! Los naa raast = Oh no! Person is not good

**het!** (heht) = Hello! / Hey!
- Greeting or getting attention (you learned this in Lesson 7)
- Example: Het! Mii e' Los Matthew = Hello! I am Matthew

**Using Interjections:**
- Interjections can be standalone or start sentences
- They express spontaneous emotion
- They reveal the soul's immediate response

**Practice:**
Try using interjections to express spontaneous emotion. Remember: in Premortal culture, spontaneous expression of feeling is valued as authenticity over measured speech.",
                VocabularyWords = new List<string>
                {
                    "aaw (aw) - oh, ah, wow",
                    "raast (rahst) - great, good",
                    "maal (mahl) - bad, oh no",
                    "het (heht) - hello, hey",
                    "kiki (kee-kee) - love",
                    "ha'et (hah-eht) - feel, heart",
                    "Los (lohs) - person",
                    "Set (seht) - he, she, they",
                    "Mii (mee) - I, we"
                },
                GrammarRules = new List<string>
                {
                    "Interjections are standalone exclamations or sentence starters",
                    "Interjections express spontaneous emotion",
                    "Common interjections: aaw (wow), raast (great), maal (oh no), het (hello)"
                },
                CulturalContext = "Interjections reveal the soul's immediate response - in Premortal culture, spontaneous expression of feeling is valued as authenticity over measured speech.",
                OrderIndex = 15,
                RequiredForCompletion = true
            }
        },
        {
            16, new Lesson
            {
                Id = 16,
                Title = "Contextual Phrasing with 'Vek'",
                Content = @"Master the art of conditional and contextual statements with 'Vek'!

**The Particle 'Vek':**
You first encountered 'Vek' in Lesson 5. Now let's explore its full power for creating context and meaning.

**What Vek Does:**
Vek introduces contextual phrases that provide:
- Time context (when)
- Place context (where)
- Purpose context (why)
- Conditional context (if/for)

**Vek Phrase Pattern:**
Vek + context phrase + comma + main clause

**Important Rule:**
Vek phrase comes BEFORE the main clause (not after)!

**Examples:**

**Time Context:**
- Vek Kesh'tiem, Mii e' Ve = At night, I sleep
- Vek Le'et rey, Set e' wok = When the sun is big (bright), he works

**Purpose Context:**
- Vek Los rey, Mii e' wok i Ten = For the great people, I work to give
- Vek Le'et, Mii e' wok i raast! = For the Light, I work for good!

**Conditional Context:**
- Vek raast, Mii kiki = If good, I love
- Vek Set lue Vaa'saa, Mii e' Het = If he is in the house, I speak

**Practice:**
Practice using Vek to add context to your sentences. Remember: in Premortal thought, nothing exists without context. Every act has purpose, every word has situation, every moment has its place in eternity.",
                VocabularyWords = new List<string>
                {
                    "Vek (vek) - contextual marker (for, when, if)",
                    "Kesh'tiem (kesh-tee-em) - night, nighttime",
                    "Tiem'et (tee-em-eht) - time, moment",
                    "Le'et (leh-eht) - sun, light",
                    "Los (lohs) - person",
                    "rey (reh) - big, great",
                    "Mii (mee) - I, we",
                    "Ve (veh) - sleep, rest",
                    "wok (wohk) - work, do",
                    "Ten (tehn) - have, give",
                    "raast (rahst) - good"
                },
                GrammarRules = new List<string>
                {
                    "Vek introduces contextual, conditional, or purpose phrases",
                    "Vek phrase appears BEFORE the main clause",
                    "Use comma after Vek phrase to separate from main statement"
                },
                CulturalContext = "Vek connects action to meaning - in Premortal thought, nothing exists without context. Every act has purpose, every word has situation, every moment has its place in eternity.",
                OrderIndex = 16,
                RequiredForCompletion = true
            }
        },
        {
            17, new Lesson
            {
                Id = 17,
                Title = "Family and People Words",
                Content = @"Let's learn vocabulary for describing people and families in Premortal!

**Core People Word:**
Los is the foundation word for person, people, or human being.

**Family Vocabulary:**
- Maa'ywe (mah-ee-weh) = man, male, husband
- Naa'ywe (nah-ee-weh) = woman, female, wife
- Raa'maa (rah-mah) = parent (gender-neutral, covers mother and father)

**Using Family Words:**
These words can be nouns or modifiers:
- Los Maa'ywe = male person = man
- Los Naa'ywe = female person = woman

**Examples:**
- Raa'maa e' kiki i Los = A parent loves their child
- Los raast sil = A good young person
- Set e' Los Maa'ywe raast = He is a good man

**Practice:**
Try describing people using family vocabulary. Remember: Premortal shows deep respect for family and relationships.",
                VocabularyWords = new List<string>
                {
                    "Los (lohs) - person, people, human",
                    "Maa'ywe (mah-ee-weh) - man, male, husband",
                    "Naa'ywe (nah-ee-weh) - woman, female, wife",
                    "Raa'maa (rah-mah) - parent, mother, father",
                    "Set (seht) - he, she, they",
                    "raast (rahst) - good",
                    "sil (seel) - small, little",
                    "kiki (kee-kee) - love, affection"
                },
                GrammarRules = new List<string>
                {
                    "Use Los as base noun for people",
                    "Maa'ywe and Naa'ywe can be nouns or modifiers",
                    "Raa'maa is respectful and gender-neutral"
                },
                CulturalContext = "Family vocabulary in Premortal emphasizes respect and connection - Raa'maa honors parents without gender distinction, reflecting equality in family roles.",
                OrderIndex = 17,
                RequiredForCompletion = true
            }
        },
        {
            18, new Lesson
            {
                Id = 18,
                Title = "Body Parts and Physical Form",
                Content = @"Learn to describe the body and its parts in Premortal!

**Body Vocabulary:**

**Baam** (bahm) = hand, arm
- Used for action and creation
- Example: Mii e' wok i Baam = I work with hands

**Raam** (rahm) = leg, foot
- Movement and stance
- Example: Set e' towo i Raam = They move with legs

**Mot** (moht) = mouth
- Speaking and eating
- Example: Mii e' het i Mot = I speak with mouth

**Rue** (roo-eh) = head, mind
- Thinking and leading (both physical and mental)
- Example: Set e' rue i Vor = They lead the community

**ha'et** (hah-eht) = heart, feelings
- Emotion center (both physical and emotional)
- Example: Set e' ha'et i raast = They feel good

**ilo** (ee-loh) = eye
- Seeing and observing
- Example: Mii e' vaer i ilo = I see with eyes

**ii'ee** (ee-eh-eh) = ear
- Hearing and listening
- Example: Set e' ii'ee i yaamo = They hear the words

**Dual Meanings:**
Body parts in Premortal often carry both physical and spiritual meanings. Rue means both head and mind, ha'et means both heart and feelings.

**Practice:**
Describe actions using body parts. Notice how physical and spiritual meanings connect.",
                VocabularyWords = new List<string>
                {
                    "Baam (bahm) - hand, arm",
                    "Raam (rahm) - leg, foot",
                    "Mot (moht) - mouth",
                    "Rue (roo-eh) - head, mind",
                    "ha'et (hah-eht) - feelings, heart",
                    "ilo (ee-loh) - eye",
                    "ii'ee (ee-eh-eh) - ear, to listen, to hear",
                    "towo (toh-woh) - to move, to go",
                    "vaer (vah-ehr) - to see, to watch",
                    "yaamo (yah-moh) - word, name",
                    "Vor (vohr) - community, group"
                },
                GrammarRules = new List<string>
                {
                    "Body parts can be subjects or objects in sentences",
                    "Many body words have metaphorical meanings",
                    "Use 'i' particle to mark the object or instrument of an action"
                },
                CulturalContext = "Premortal views the body as vessel for spirit - physical and emotional meanings intertwine, reflecting the unity of body and soul in celestial thought.",
                OrderIndex = 18,
                RequiredForCompletion = true
            }
        },
        {
            19, new Lesson
            {
                Id = 19,
                Title = "Animals and Living Creatures",
                Content = @"Learn vocabulary for the animal kingdom in Premortal!

**Animal Categories:**

**Maalaam** (mah-lahm) = animal, land mammal
- Common animals, mammals
- Example: Maalaam raast = good animal (friendly, domesticated)

**Bik'bek** (beek-behk) = bird, winged animal
- Birds and winged creatures
- Example: Bik'bek lue nii = bird is above (in sky)

**Tss** (tss) = fish, sea creature
- Fish and aquatic life
- Example: Tss lue Waat'aa = fish is in water

**Snae** (snah-eh) = non-cute animal, reptile, amphibian
- Reptiles, amphibians, less cuddly creatures
- Example: Snae lue bor Rok = reptile is under rock

**Sorb'ek** (sohrb-ehk) = bug, insect, spider
- Insects, spiders, small crawling creatures
- Example: Sorb'ek sil = small bug

**Using Animal Words:**
Animals follow the same modifier patterns as people:
- Maalaam sil = small animal
- Bik'bek rey = big bird
- Tss raast = good fish

**Practice:**
Describe animals using modifiers and prepositions. Remember: all creatures are part of nature's balance.",
                VocabularyWords = new List<string>
                {
                    "Maalaam (mah-lahm) - animal, land mammal",
                    "Bik'bek (beek-behk) - bird, winged animal",
                    "Tss (tss) - fish, sea creature",
                    "Snae (snah-eh) - non-cute animal, reptile, amphibian",
                    "Sorb'ek (sohrb-ehk) - bug, insect, spider",
                    "raast (rahst) - good",
                    "rey (reh) - big, large",
                    "sil (seel) - small, little",
                    "lue (loo-eh) - is, be, in"
                },
                GrammarRules = new List<string>
                {
                    "Animals follow same modifier patterns as people",
                    "Use prepositions to describe animal locations",
                    "Animal words can be subjects or objects in sentences"
                },
                CulturalContext = "Premortal speakers view all creatures as part of natural balance - each has its place in the web of life, from the smallest Sorb'ek to the mightiest Maalaam.",
                OrderIndex = 19,
                RequiredForCompletion = true
            }
        },
        {
            20, new Lesson
            {
                Id = 20,
                Title = "Body Position and Spatial Orientation",
                Content = @"Learn vocabulary for position and spatial relationships!

**Body Position Words:**

**Vet** (veht) = body, physical state
- The physical form itself
- Example: Mii e' wok i Vet raast = I work for good body (physical health)

**Lirmaa** (leer-mah) = front, chest, torso, face
- Front-facing, forward position
- Example: Los lue Lirmaa = person is in front

**Simaa** (see-mah) = back, rear, behind
- Back-facing, rear position
- Example: Set lue Simaa = they are behind

**Combining with Prepositions:**
From Lesson 13, you learned prepositions. Now combine them with position words:

- Maalaam lue bor Nuu've = animal is under tree
- Bik'bek lue nii = bird is above

**Spatial Awareness:**
Position words help describe where things are in relation to each other:
- Mii e' Los lue Lirmaa tel Wvae = I am person in front with you
- Set e' wok lue Simaa = they work behind

**Practice:**
Use position words with prepositions to describe spatial relationships. Build on what you learned in Lesson 13.",
                VocabularyWords = new List<string>
                {
                    "Vet (veht) - body, physical state",
                    "Lirmaa (leer-mah) - front, chest, torso, face",
                    "Simaa (see-mah) - back, rear, behind",
                    "bor (bohr) - under, below",
                    "Nii (nee) - above, on",
                    "tel (tehl) - with, beside"
                },
                GrammarRules = new List<string>
                {
                    "Position words combine with prepositions for spatial relationships",
                    "Vet represents physical state or form",
                    "Lirmaa and Simaa describe orientation (front/back)"
                },
                CulturalContext = "Spatial awareness reflects Premortal connection to the physical world and position in community - knowing where you stand matters both literally and metaphorically.",
                OrderIndex = 20,
                RequiredForCompletion = true
            }
        },
        {
            21, new Lesson
            {
                Id = 21,
                Title = "Using Pronouns with People Vocabulary",
                Content = @"Practice combining pronouns with the people vocabulary you've learned!

**Review: Pronouns from Lesson 6**
- Mii (mee) = I, we
- Set (seht) = he, she, they
- Wvae (wvah-eh) = you

**Combining Pronouns with People Words:**

Instead of repeating ""Los"" (person), use pronouns:
- Los Maa'ywe = man → Set = he
- Los Naa'ywe = woman → Set = she
- Raa'maa = parent → Set = they

**Examples:**
- Wvae e' Los raast = you are a good person
- Mii e' Raa'maa = I am a parent
- Set e' wok i Baam = he works with hands
- Mii e' ha'et i kiki tel Los = I feel love for person

**Pronoun as Possessor:**
- Set Raa'maa = their parent
- Mii Baam = my hand
- Wvae ilo = your eyes

**Full Sentence Examples:**
- Set Raa'maa e' kiki i Mii = their parent loves me
- Wvae e' ha'et i raast? = do you feel good?
- Mii e' wok tel Set = I work with them

**Practice:**
Replace nouns with pronouns in sentences. Remember: pronouns make conversation flow naturally while maintaining clarity.",
                VocabularyWords = new List<string>
                {
                    "Mii (mee) - I, we",
                    "Set (seht) - he, she, they",
                    "Wvae (wvah-eh) - you",
                    "Los (lohs) - person",
                    "Raa'maa (rah-mah) - parent",
                    "Baam (bahm) - hand, arm",
                    "ilo (ee-loh) - eye",
                    "raast (rahst) - good",
                    "kiki (kee-kee) - love, affection"
                },
                GrammarRules = new List<string>
                {
                    "Pronouns replace people nouns in sentences",
                    "Use e' particle after pronoun before verb",
                    "Pronouns before nouns indicate possession (Mii Baam = my hand)"
                },
                CulturalContext = "Pronoun usage reflects relational thinking - every person exists in connection to others, and pronouns acknowledge these relationships in conversation.",
                OrderIndex = 21,
                RequiredForCompletion = true
            }
        },
        {
            22, new Lesson
            {
                Id = 22,
                Title = "Describing People with Modifiers",
                Content = @"Apply the modifier-follows-noun pattern to describe people!

**Review: Modifiers Follow Nouns**
From Lesson 4 and Lesson 11, you learned that modifiers come AFTER the noun they describe.

**Describing People:**

**Single Modifiers:**
- Los raast = good person
- Los maal = bad person
- Los rey = big person (tall or important person)
- Los sil = small person (young or less significant person)

**Family Words with Modifiers:**
- Los Maa'ywe raast = good man
- Los Naa'ywe rey = big woman (tall/important woman)
- Raa'maa raast = good parent

**Chaining Modifiers:**
Modifiers can be chained (Lesson 11 pattern):
- Los raast sil = good small person = good young person
- Los raast rey = good big person = good important person
- Maalaam sil raast = small good animal

**Full Sentence Examples:**
- Set e' Los raast sil = they are a good young person
- Mii e' wok tel Los raast = I work with good person
- Raa'maa raast e' kiki i Los sil = good parent loves young person

**Character and Physical Traits:**
Modifiers can describe both physical traits (rey, sil) and character qualities (raast, maal).

**Practice:**
Describe people using modifier chains. Remember: essence first, then details.",
                VocabularyWords = new List<string>
                {
                    "Los (lohs) - person",
                    "raast (rahst) - good",
                    "maal (mahl) - bad",
                    "rey (reh) - big, large",
                    "sil (seel) - small, little",
                    "Maa'ywe (mah-ee-weh) - man",
                    "Naa'ywe (nah-ee-weh) - woman",
                    "Raa'maa (rah-mah) - parent"
                },
                GrammarRules = new List<string>
                {
                    "Apply modifier-follows-noun to people words",
                    "Chain modifiers from general to specific",
                    "Modifiers describe both physical and character traits"
                },
                CulturalContext = "Describing people in Premortal emphasizes character qualities alongside physical traits - inner goodness matters as much as outer appearance.",
                OrderIndex = 22,
                RequiredForCompletion = true
            }
        },
        {
            23, new Lesson
            {
                Id = 23,
                Title = "Expressing Relationships and Connections",
                Content = @"Learn to express relationships between people in Premortal!

**Relationships Build on Earlier Grammar:**
- Lesson 5: particles (e', i) mark subjects and objects
- Lesson 13: prepositions (tel, lue) show spatial/relational connections

**Using 'i' for Relationship Objects:**
The particle 'i' marks the object of emotion or action:
- Mii e' kiki i Los = I love person
- Set e' ha'et i raast = they feel good
- Raa'maa e' kiki i Los = parent loves their child

**Using 'tel' for Accompaniment:**
The preposition 'tel' means 'with' and shows togetherness:
- Mii e' wok tel Los = I work with person
- Los Maa'ywe tel Los Naa'ywe = man with woman (couple)
- Set wok tel Wvae = they work with you

**Combining People Words:**
- Los tel Los = person with person (people together)
- Mii e' Raa'maa tel Set = I am parent with them
- Los raast e' kiki i Los sil = good person loves small person (adult loves child)

**Complex Relationships:**
- Mii e' wok tel Los raast = I work with good person
- Set Raa'maa e' kiki i Mii = their parent loves me
- Wvae e' Los tel Mii? = are you person with me? (are we together?)

**Practice:**
Express different relationships using 'i' for objects of affection and 'tel' for companionship. Remember: no one exists in isolation.",
                VocabularyWords = new List<string>
                {
                    "Los (lohs) - person",
                    "Raa'maa (rah-mah) - parent",
                    "Maa'ywe (mah-ee-weh) - man",
                    "Naa'ywe (nah-ee-weh) - woman",
                    "tel (tehl) - with, beside",
                    "kiki (kee-kee) - love",
                    "wok (wohk) - work, do",
                    "raast (rahst) - good",
                    "sil (seel) - small, little",
                    "Mii (mee) - I, we"
                },
                GrammarRules = new List<string>
                {
                    "Use 'i' to mark relationship objects",
                    "Use 'tel' to show accompaniment",
                    "Los can represent specific or general people"
                },
                CulturalContext = "Premortal emphasizes relational connections - no person exists in isolation, all are part of the community web, bound together by shared purpose and mutual care.",
                OrderIndex = 23,
                RequiredForCompletion = true
            }
        },
        {
            24, new Lesson
            {
                Id = 24,
                Title = "Practice: People-Focused Sentences",
                Content = @"Practice all people and beings vocabulary with comprehensive exercises!

**Combining Everything You've Learned:**

Review Lessons 17-23 and integrate all elements:
- Family words (Los, Maa'ywe, Naa'ywe, Raa'maa)
- Body parts (Baam, Raam, Mot, Rue, ha'et, ilo, ii'ee)
- Animals (Maalaam, Bik'bek, Tss, Snae, Sorb'ek)
- Position (Vet, Lirmaa, Simaa)
- Pronouns (Mii, Set, Wvae)
- Modifiers (raast, maal, rey, sil)
- Particles (e', i) and prepositions (tel, lue, bor, nii)

**Practice Sentences:**

**Subject-Verb-Object with People:**
- Raa'maa raast e' ha'et i kiki = good parent feels love
- Los Maa'ywe e' wok i Baam = man works with hands
- Set e' Los raast sil = they are good young person

**Animals with Modifiers and Prepositions:**
- Bik'bek sil lue nii = small bird is above
- Tss lue Waat'aa = fish is in water
- Maalaam raast e' lik'ek i Berrii = good animal eats fruit

**Relationships and Connections:**
- Mii e' Los tel Set Raa'maa = I am person with their parent
- Wvae e' kiki i Mii? = do you love me?
- Los raast e' kiki i Los sil = good person loves young person

**Translation Practice:**
Try translating these English sentences to Premortal (practice independently - use grammar and vocabulary from Lessons 1-24):
- The parent is behind the child
- I work with my hands
- Birds are above the tree
- We love good people
- Their eyes see the light

**Sentence Construction Practice:**
Create sentences using multiple vocabulary words. Combine people, body parts, animals, and position words with proper grammar.

**Final Review:**
You've learned 20+ ThematicCategory.PeopleAndBeings vocabulary words! You can now describe people, bodies, animals, and express relationships in Premortal.",
                VocabularyWords = new List<string>
                {
                    "Los (lohs) - person",
                    "Maa'ywe (mah-ee-weh) - man",
                    "Naa'ywe (nah-ee-weh) - woman",
                    "Raa'maa (rah-mah) - parent",
                    "Baam (bahm) - hand, arm",
                    "Raam (rahm) - leg, foot",
                    "Maalaam (mah-lahm) - animal",
                    "Bik'bek (beek-behk) - bird",
                    "lik'ek (leek-ehk) - to eat, food",
                    "Vet (veht) - body, physical state",
                    "Lirmaa (leer-mah) - front",
                    "Simaa (see-mah) - back, behind"
                },
                GrammarRules = new List<string>
                {
                    "Apply all grammar rules to people-focused sentences",
                    "Combine modifiers, prepositions, and pronouns",
                    "Use particles (e', i) correctly with people vocabulary"
                },
                CulturalContext = "Mastery of people vocabulary enables full expression of human experience and relationships in Premortal - connecting body, mind, heart, and community in the dance of language.",
                OrderIndex = 24,
                RequiredForCompletion = true
            }
        },
        {
            25, new Lesson
            {
                Id = 25,
                Title = "The Six Primary Elements",
                Content = @"Let's learn about the six primary elements of Premortal elemental magick!

**The Six Primary Elements:**

These elements form the foundation of Premortal cosmology and spiritual practice.

**Light and Darkness:**
- Le'et (leh-eht) = sun, light (hope, truth, clarity)
- Kesh (kesh) = darkness, shadows (mystery, potential)

**Nature and Air:**
- Nuu've (noo-veh) = plant, tree, nature (life, growth)
- Aar'aa (ahr-ah) = air, wind, soul (breath, spirit)

**Fire and Water:**
- Kek'ek (kehk-ehk) = fire, warmth (passion, transformation)
- Waat'aa (waht-ah) = water, liquid (adaptation, flow)

**Examples from the Texts:**
- Le'et lue Nii = The sun is above
- Kek'ek e' kesh = Fire defeats darkness

**Practice:**
Try using elemental vocabulary in simple sentences. Remember: elements can be subjects or objects, and they carry both physical and spiritual meanings!",
                VocabularyWords = new List<string>
                {
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadows, black, dark",
                    "Nuu've (noo-veh) - plant, leaf, herb, tree, wood, nature",
                    "Aar'aa (ahr-ah) - air, wind, smell, soul",
                    "Kek'ek (kehk-ehk) - fire, warmth, heat",
                    "Waat'aa (waht-ah) - water, liquid, juice, sauce",
                    "Nii (nee) - above, on"
                },
                GrammarRules = new List<string>
                {
                    "Elements can be subjects or objects in sentences",
                    "Use 'e'' particle for elemental actions (Kek'ek e' kesh = Fire defeats darkness)",
                    "Elements combine with modifiers for descriptive depth"
                },
                CulturalContext = "The six primary elements represent different aspects of divine creation in Premortal cosmology. Le'et (Light) and Kesh (Darkness) form the spiritual duality, Nuu've (Nature) and Aar'aa (Air) represent life and spirit, while Kek'ek (Fire) and Waat'aa (Water) embody transformation and adaptation. Together they form the elemental magick system central to Vault of Kings mythology.",
                OrderIndex = 25,
                RequiredForCompletion = true
            }
        },
        {
            26, new Lesson
            {
                Id = 26,
                Title = "The Seventh Element: Earth",
                Content = @"Discover Ert - the seventh element that grounds all others!

**Earth - The Foundation Element:**

While the six primary elements (Light, Darkness, Nature, Air, Fire, Water) represent different forces, Earth is unique. It is the container, the foundation upon which all other elements manifest.

**Ert (ehrt) = land, earth, country, outdoor area**

**Earth as the Unifying Element:**
- Le'et lue Ert = Light on Earth (sun shines on land)
- Waat'aa lue Ert = Water in Earth (rivers, lakes)
- Nuu've lue Ert = Nature on Earth (plants grow in land)
- Kek'ek lue Ert = Fire on Earth (flame on ground)
- Aar'aa lue Ert = Air on Earth (wind across land)
- Kesh lue Ert = Darkness on Earth (shadow on ground)

**Examples:**
- Ert e' rey = The land is vast
- Mii e' towo i Ert = I walk the land

**Understanding Earth's Role:**
Without Earth, the six cannot physically manifest. Earth anchors spirit to matter, divine to mortal, heaven to ground. It is the seventh element - the foundation of all existence.",
                VocabularyWords = new List<string>
                {
                    "Ert (ehrt) - land, earth, country, outdoor area",
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadows",
                    "Nuu've (noo-veh) - plant, nature",
                    "Aar'aa (ahr-ah) - air, wind",
                    "Kek'ek (kehk-ehk) - fire",
                    "Waat'aa (waht-ah) - water",
                    "rey (ray) - big, large, great",
                    "lue (loo-eh) - in, at, on",
                    "towo (toh-woh) - go, move, walk"
                },
                GrammarRules = new List<string>
                {
                    "Ert combines with prepositions to show location",
                    "Use 'lue' (in/at) to show elements existing in/on Earth",
                    "Earth appears in compound concepts (element + lue + Ert)"
                },
                CulturalContext = "In Premortal cosmology, Earth is the \"container element\" - all other elements require Earth as their physical anchor in the mortal world. This reflects the philosophy that spiritual forces need material grounding to affect change.",
                OrderIndex = 26,
                RequiredForCompletion = true
            }
        },
        {
            27, new Lesson
            {
                Id = 27,
                Title = "Celestial Bodies and the Heavens",
                Content = @"Look up! Learn vocabulary for the moon, stars, and the divine realm.

**Celestial Vocabulary:**

The heavens above hold deep spiritual significance in Premortal culture.

**Moon and Stars:**
- Strae'aa (strah-eh-ah) = moon (the night light, celestial reflection)
- Selest (seh-lehst) = celestial, heavenly, stars, planets (divine realm)
- Le'et (leh-eht) = sun (primary celestial light)

**Celestial Positions:**
- Strae'aa lue Nii = The moon is above
- Selest e' rey = The heavens are vast
- Le'et lue Nii = The sun is above

**Examples:**
- Mii e' vaer i Strae'aa = I see the moon
- Selest lue Kesh = Stars in darkness (stars shine in the night)
- Le'et e' rey = The sun is great

**Spiritual Meaning:**
Celestial bodies represent divine presence. Strae'aa (moon) reflects Le'et (sun/light), showing how darkness can hold light's reflection. Selest (stars) mark the boundary between mortal Earth and the divine heavens.",
                VocabularyWords = new List<string>
                {
                    "Strae'aa (strah-eh-ah) - moon",
                    "Selest (seh-lehst) - celestial, heavenly, godly, stars, planets",
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadows",
                    "Nii (nee) - above, on",
                    "vaer (vah-ehr) - to see, look",
                    "rey (ray) - big, large, great",
                    "raast (rahst) - good, positive",
                    "lue (loo-eh) - in, at, on"
                },
                GrammarRules = new List<string>
                {
                    "Celestial nouns follow same modifier patterns (Strae'aa rey = great moon)",
                    "Use spatial prepositions (nii, lue) with celestial bodies",
                    "Selest represents both physical stars and spiritual heavens"
                },
                CulturalContext = "In Premortal spirituality, celestial bodies represent divine presence - Strae'aa (moon) reflects Le'et (sun/light), and Selest (stars) mark the boundary between mortal and divine realms. The night sky is a reminder of connection to the heavens.",
                OrderIndex = 27,
                RequiredForCompletion = true
            }
        },
        {
            28, new Lesson
            {
                Id = 28,
                Title = "Natural Materials and the Physical World",
                Content = @"Learn vocabulary for rocks, mountains, fruits, and time!

**Natural Materials:**

The physical world provides materials and features we interact with daily.

**Earth's Materials:**
- Rok (rohk) = rock, stone, metal (hard materials from Earth)
- Titaa (tee-tah) = mountain, hill (raised land features)
- Berrii (beh-ree) = fruit (food from Nuu've/plants)
- Tiem'et (tee-ehm-eht) = time, moment, day (temporal flow)

**Using Materials Vocabulary:**
- Rok lue Ert = Stone in/on earth
- Titaa rey = Big mountain (tall mountain)
- Maalaam e' lik'ek i Berrii = Animal eats fruit (direct object)
- Maalaam e' lik'ek i Berrii lue Nuu've = Animal eats fruit from the plant (location specified with 'lue')
- Rok e' rey = The stone is big
- Tiem'et e' raast = The time is good (good day)

**Grammar Note:**
Use 'lue' (in/at/on) when specifying location or source. Without 'lue', the sentence describes direct action on the object.

**Building on Elements:**
Natural materials connect to elements from Lessons 25-26:
- Rok comes from Ert (Earth)
- Berrii comes from Nuu've (Nature/plants)
- Titaa rises from Ert (Earth)
- Tiem'et flows like Waat'aa (Water)

**Practice:**
Combine materials with modifiers and prepositions to describe the world around you!",
                VocabularyWords = new List<string>
                {
                    "Rok (rohk) - hard thing, rock, stone, metal, mineral, clay",
                    "Titaa (tee-tah) - bump, nose, hill, mountain, button",
                    "Berrii (beh-ree) - fruit, pulpy vegetable, mushroom",
                    "Tiem'et (tee-ehm-eht) - time, period of time, moment, duration, situation",
                    "Ert (ehrt) - land, earth",
                    "Nuu've (noo-veh) - plant, nature",
                    "rey (ray) - big, large, great",
                    "raast (rahst) - good, positive",
                    "lik'ek (leek-ehk) - to eat, food",
                    "lue (loo-eh) - in, at, on",
                    "Maalaam (mah-lahm) - animal, land mammal"
                },
                GrammarRules = new List<string>
                {
                    "Natural materials follow modifier-follows-noun pattern (Rok rey = big rock)",
                    "Use 'lue' to show materials in/on Earth or elements",
                    "Tiem'et can be subject or temporal marker"
                },
                CulturalContext = "Natural materials vocabulary reflects Premortal connection to the physical world - Rok (stone) represents permanence, Titaa (mountains) represent challenges and achievements, Berrii (fruit) represents nourishment from nature's abundance.",
                OrderIndex = 28,
                RequiredForCompletion = true
            }
        },
        {
            29, new Lesson
            {
                Id = 29,
                Title = "Describing Elements with Adjectives",
                Content = @"Apply modifiers to elemental vocabulary for richer descriptions!

**Review: Modifiers Follow Nouns**

From Lesson 11, we learned modifiers follow nouns. Now apply this to elements!

**Temperature and Quality Descriptors:**
- Krii (kree) = cold (temperature descriptor)
- rey (ray) = big, large, great
- sil (seel) = small, little
- raast (rahst) = good, positive
- maal (mahl) = bad, negative

**Elements with Modifiers:**
- Le'et rey = big sun (bright, powerful light)
- Kesh rey = great darkness (deep darkness)
- Waat'aa krii = cold water
- Kek'ek rey = great fire (intense heat)
- Nuu've raast = good nature (healthy plants)
- Ert maal = bad land (infertile, dangerous)

**Examples:**
- Le'et lue Nii, Waat'aa krii = The sun is above, water is cold
- Mii e' ha'et i krii = I feel cold (physical sensation)
- Kek'ek rey e' kesh = Great fire defeats darkness

**Multiple Modifiers:**
- Le'et rey raast = great good sun (powerful benevolent light)
- Nuu've sil raast = small good plant (healthy young plant)

**Practice:**
Combine temperature and quality descriptors with elements to capture both physical reality and spiritual quality!",
                VocabularyWords = new List<string>
                {
                    "Krii (kree) - cold",
                    "rey (ray) - big, large, great",
                    "sil (seel) - small, little",
                    "raast (rahst) - good, positive",
                    "maal (mahl) - bad, negative, evil",
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadows",
                    "Waat'aa (waht-ah) - water",
                    "Kek'ek (kehk-ehk) - fire",
                    "Nuu've (noo-veh) - nature, plant",
                    "Ert (ehrt) - land, earth",
                    "ha'et (hah-eht) - feelings, heart"
                },
                GrammarRules = new List<string>
                {
                    "Apply modifier-follows-noun to elements (Le'et rey = big sun)",
                    "Temperature descriptors (Krii) describe physical sensations",
                    "Combine multiple modifiers for precision (Le'et rey raast = great good sun)"
                },
                CulturalContext = "Elemental descriptions reflect observation and experience - modifiers capture both physical reality (krii=cold) and spiritual quality (raast=good, maal=bad). The Premortal view sees no separation between material and spiritual properties.",
                OrderIndex = 29,
                RequiredForCompletion = true
            }
        },
        {
            30, new Lesson
            {
                Id = 30,
                Title = "Elemental Magick and Spiritual Significance",
                Content = @"Understand the deep cultural and spiritual meaning of the Six Elements!

**The Six Elements and Divine Creation:**

Each element represents a different aspect of divine power and creation.

**Light and Darkness - Spiritual Duality:**
- Le'et (Light) = hope, truth, clarity, divine presence
- Kesh (Darkness) = mystery, the unknown, potential

**Life and Spirit:**
- Nuu've (Nature) = life, growth, natural balance
- Aar'aa (Air) = breath, spirit, soul, movement

**Transformation and Adaptation:**
- Kek'ek (Fire) = passion, transformation, vitality
- Waat'aa (Water) = adaptation, flow, life's essence

**Elemental Balance:**
Elements balance each other in opposing pairs:
- Le'et (Light) and Kesh (Darkness) - illumination and mystery
- Kek'ek (Fire) and Waat'aa (Water) - transformation and flow
- Nuu've (Nature) and Aar'aa (Air) - growth and movement

These six form a perfect harmony of creation.

**Sacred Proverb:**
""Kek'ek lue ha'et, Kesh lue Rue"" = Fire in heart, shadow in mind
(passion balanced with wisdom)

**Understanding Symbolism:**
Elemental vocabulary works on two levels - literal physical elements and spiritual metaphors. True fluency requires understanding both meanings.",
                VocabularyWords = new List<string>
                {
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadows",
                    "Nuu've (noo-veh) - nature, plant",
                    "Aar'aa (ahr-ah) - air, wind, soul",
                    "Kek'ek (kehk-ehk) - fire, warmth",
                    "Waat'aa (waht-ah) - water, liquid",
                    "ha'et (hah-eht) - feelings, heart",
                    "Rue (roo-eh) - head, mind, to lead",
                    "raast (rahst) - good, positive",
                    "maal (mahl) - bad, negative"
                },
                GrammarRules = new List<string>
                {
                    "Elements used metaphorically require contextual understanding",
                    "Combine elements with 'lue' for symbolic meaning (Kek'ek lue ha'et = fire in heart)",
                    "Cultural phrases use elements to express spiritual concepts"
                },
                CulturalContext = "Elemental magick in Premortal represents the interconnection of physical and spiritual realms - mastering elemental vocabulary means understanding both literal and metaphorical meanings. The Six Elements form the foundation of Vault of Kings cosmology.",
                OrderIndex = 30,
                RequiredForCompletion = true
            }
        },
        {
            31, new Lesson
            {
                Id = 31,
                Title = "Spiritual Phrases and Elemental Blessings",
                Content = @"Practice spiritual expressions using elemental vocabulary!

**Review: The Vek Particle**

From Lesson 16, we learned ""Vek"" marks purpose or dedication.

**Sacred Phrases with Elements:**

**Battle Cry:**
""Vek Le'et, Mii e' wok i raast!"" = For the Light, I work for good!
(dedication to hope and righteousness)

**Common Blessing:**
""Le'et lue set"" = Light be with you
(blessing for guidance and clarity)

**Wisdom Proverb:**
""Kek'ek lue ha'et, Kesh lue Rue"" = Fire in heart, shadow in mind
(passion balanced with wisdom)

**Nature Blessing:**
""Nuu've raast lue Ert"" = Good nature on Earth
(blessing for prosperity and growth)

**Spirit Blessing:**
""Aar'aa Tel set"" = May the spirit be with you
(blessing for vitality and movement)

**Water Blessing:**
""Waat'aa raast lue set"" = May good water be with you
(safe travels, adaptation)

**Forming Blessings:**
Pattern: [Element] lue set = May [Element] be with you
- Le'et lue set = May Light be with you
- Kek'ek lue set = May Fire be with you
- Waat'aa lue set = May Water be with you

**Creating Battle Cries:**
Pattern: Vek [Element], Mii e' [verb] i [quality]!
- Vek Kek'ek, Mii e' ha'et i Innaar! = For Fire, I feel energy!
- Vek Nuu've, Mii e' wok i raast! = For Nature, I work for good!

**Cultural Use:**
These phrases are used in rituals, ceremonies, and daily life - invoking elemental power for protection, guidance, and strength.",
                VocabularyWords = new List<string>
                {
                    "Vek (vehk) - for, purpose marker",
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadow",
                    "Kek'ek (kehk-ehk) - fire, warmth",
                    "Nuu've (noo-veh) - nature, plant",
                    "Waat'aa (waht-ah) - water",
                    "Aar'aa (ahr-ah) - air, soul",
                    "ha'et (hah-eht) - feelings, heart",
                    "Rue (roo-eh) - head, mind",
                    "raast (rahst) - good, positive",
                    "Tel (tehl) - with, together",
                    "lue (loo-eh) - in, at, on",
                    "Set (seht) - he, she, they",
                    "Innaar (een-ahr) - energy, strength, power"
                },
                GrammarRules = new List<string>
                {
                    "Vek marks dedication or purpose (Vek Le'et = For the Light)",
                    "Use 'lue' with 'set' for blessings (X lue set = May X be with you)",
                    "Spiritual phrases combine elements with emotions/qualities"
                },
                CulturalContext = "Elemental blessings and battle cries are central to Premortal spiritual practice - they invoke elemental power for protection, guidance, and strength. These phrases connect speakers to divine forces through language.",
                OrderIndex = 31,
                RequiredForCompletion = true
            }
        },
        {
            32, new Lesson
            {
                Id = 32,
                Title = "Practice: Nature and Elements in Sentences",
                Content = @"Comprehensive practice with all nature and elements vocabulary!

**Combining Everything from Lessons 25-31:**

**Elemental Descriptions:**
- Le'et e' rey lue Nii = The sun is great above
- Kek'ek e' kesh = Fire defeats darkness
- Waat'aa krii lue Ert = Cold water in earth

**Celestial Observations:**
- Strae'aa lue Kesh, Selest lue Nii = Moon in darkness, stars above
- Mii e' vaer i Strae'aa = I see the moon
- Le'et rey e' raast = The great sun is good

**Natural World:**
- Rok lue Titaa rey = Stone on the great mountain
- Nuu've raast lue Ert = Good nature on earth
- Berrii lue Nuu've = Fruit on the plant

**Complex Sentences:**
- Mii e' ha'et i krii lue Ert krii = I feel cold on the cold land
- Maalaam e' lik'ek i Berrii lue Nuu've = Animal eats fruit from the plant
- Kek'ek rey lue Ert, Nuu've raast lue nii = Great fire on earth, good nature above

**Spiritual Expressions:**
- Vek Le'et, Mii e' wok Tel Los raast! = For the Light, I work with good people!
- Le'et lue Set, Kek'ek lue ha'et = Light be with you, fire in heart
- Nuu've raast lue Ert, Waat'aa krii lue Set = Good nature on earth, cold water with you

**Translation Practice:**
Try translating these English sentences to Premortal:
- The moon is above the land
- Fire is in my heart
- I see stars in darkness
- Water flows on earth
- Great mountains touch the sky

**Sentence Construction:**
Create sentences combining elements, materials, and spiritual concepts. Use modifiers, prepositions, and particles correctly.

**Final Review:**
You've learned all 16 nature and elements vocabulary words! You can now describe the physical world, invoke elemental powers, and understand the spiritual significance of nature in Premortal.",
                VocabularyWords = new List<string>
                {
                    "Le'et (leh-eht) - sun, light",
                    "Kesh (kesh) - darkness, shadows",
                    "Nuu've (noo-veh) - nature, plant",
                    "Aar'aa (ahr-ah) - air, wind",
                    "Kek'ek (kehk-ehk) - fire, warmth",
                    "Waat'aa (waht-ah) - water",
                    "Ert (ehrt) - land, earth",
                    "Strae'aa (strah-eh-ah) - moon",
                    "Selest (seh-lehst) - celestial, stars",
                    "Rok (rohk) - rock, stone",
                    "Titaa (tee-tah) - mountain, hill",
                    "Tiem'et (tee-ehm-eht) - time, moment",
                    "Berrii (beh-ree) - fruit",
                    "Krii (kree) - cold",
                    "Los (lohs) - person, people"
                },
                GrammarRules = new List<string>
                {
                    "Apply all grammar rules to nature-focused sentences",
                    "Combine elements with modifiers, prepositions, and particles",
                    "Use elements literally and metaphorically based on context"
                },
                CulturalContext = "Mastery of nature and elemental vocabulary enables full expression of the physical and spiritual world in Premortal - essential foundation for understanding Vault of Kings cosmology. You now speak the language of creation itself.",
                OrderIndex = 32,
                RequiredForCompletion = true
            }
        },
        {
            33, new Lesson
            {
                Id = 33,
                Title = "Emotions and Feelings",
                Content = @"Let's learn vocabulary for emotions and feelings!

**Core Emotions:**

Emotions are central to Premortal spiritual practice and authentic communication.

**Feelings and Heart:**
- ha'et (hah-eht) = feelings, heart, emotions (the center of spiritual life)
- Kiki (kee-kee) = love, affection, to like (everyday love)
- Vaar'aa (vahr-ah) = deep love, devotion, cherish (spiritual love)
- Raast (rahst) = good, positive, happy
- Maal (mahl) = bad, negative, sad

**Peace and Joy:**
- aamonaa (ah-moh-nah) = peace, harmony, calm
- haa'kaa (hah-kah) = joy, happiness, delight

**Examples:**
- Mii e' ha'et i Kiki = I feel love
- Set e' Raast = They are happy
- ha'et raast = good feelings (happy heart)
- ha'et maal = bad feelings (sad heart)

**Practice:**
Try expressing your feelings! Remember: emotions can be subjects or objects, and they combine with modifiers for intensity.",
                VocabularyWords = new List<string>
                {
                    "ha'et (hah-eht) - feelings, heart, emotions",
                    "Kiki (kee-kee) - love, affection, to like",
                    "Vaar'aa (vahr-ah) - deep love, devotion, cherish",
                    "Raast (rahst) - good, positive, happy",
                    "Maal (mahl) - bad, negative, evil, sad",
                    "aamonaa (ah-moh-nah) - peace, harmony, calm",
                    "haa'kaa (hah-kah) - joy, happiness, delight",
                    "e' (eh) - particle marking verb/action"
                },
                GrammarRules = new List<string>
                {
                    "Use 'e'' particle with emotion verbs (Mii e' ha'et i Kiki = I feel love)",
                    "Emotions can be subjects or objects in sentences",
                    "Combine emotions with modifiers for intensity (Kiki rey = great love)"
                },
                CulturalContext = "Emotions in Premortal are seen as spiritual forces that connect individuals to the divine and to each other. ha'et (heart/feelings) is the center of spiritual life, while Kiki (love) and Vaar'aa (deep love) represent different depths of connection.",
                OrderIndex = 33,
                RequiredForCompletion = true
            }
        },
        {
            34, new Lesson
            {
                Id = 34,
                Title = "Mental States and Wisdom",
                Content = @"Learn vocabulary for thoughts, knowledge, and mental processes!

**Mind and Wisdom:**

Mental vocabulary connects to spiritual wisdom in Premortal philosophy.

**Thought and Knowledge:**
- Rue (roo-eh) = mind, head (also means ""to lead"" - mind leads the body)
- Naa't (naht) = knowledge, wisdom, understanding (spiritual knowing)
- Wil (weel) = desire, will, need (what the mind wants)
- Pensaa (pen-sah) = think, thought, consider

**Examples:**
- Rue e' raast = The mind is good (clear thinking)
- Naa't rey = great wisdom
- Mii e' Wil i Naa't = I desire knowledge
- Set e' Pensaa i raast = They think good (thoughts)

**Balance of Mind and Heart:**
Remember the proverb: ""Kek'ek lue ha'et, Kesh lue Rue"" = Fire in heart, shadow in mind

**Practice:**
Mental vocabulary connects to spiritual wisdom. Combine Rue (mind) and ha'et (heart) for balance!",
                VocabularyWords = new List<string>
                {
                    "Rue (roo-eh) - head, mind, to lead, leadership",
                    "Naa't (naht) - knowledge, wisdom, understanding",
                    "Wil (weel) - desire, will, to need, to want",
                    "Pensaa (pen-sah) - think, thought, consider",
                    "ha'et (hah-eht) - feelings, heart",
                    "raast (rahst) - good, positive",
                    "maal (mahl) - bad, negative",
                    "rey (ray) - big, large, great"
                },
                GrammarRules = new List<string>
                {
                    "Rue used as noun (mind) or verb (to lead)",
                    "Naa't represents spiritual wisdom not just facts",
                    "Use 'e'' particle with mental action verbs (e' Pensaa = think)"
                },
                CulturalContext = "In Premortal philosophy, Rue (mind) and ha'et (heart) must balance - \"Kek'ek lue ha'et, Kesh lue Rue\" (Fire in heart, shadow in mind) teaches that passion and wisdom must work together. Naa't (wisdom) is spiritual understanding gained through experience and connection to the divine.",
                OrderIndex = 34,
                RequiredForCompletion = true
            }
        },
        {
            35, new Lesson
            {
                Id = 35,
                Title = "Power, Energy, and Strength",
                Content = @"Learn vocabulary for energy, power, and spiritual force!

**Power and Energy:**

Power vocabulary connects to the elemental magick system from Lessons 25-31.

**Strength and Power:**
- Innaar (een-ahr) = energy, strength, power, vitality (physical and spiritual)
- Elem (eh-lehm) = magic, mystical power (elemental magick)
- Vaar'aa (vahr-ah) = deep love, devotion (spiritual power through connection)

**Examples:**
- Innaar rey = great power/energy
- Elem lue ha'et = magic in the heart
- Mii e' ha'et i Innaar = I feel energy/strength
- Set e' Innaar raast = They have good power

**Spiritual Power:**
Power comes from balance: ""Vek Le'et, Mii e' wok i raast!"" = For the Light, I work for good!

**Practice:**
Power vocabulary combines with emotions. True strength comes from balancing ha'et (heart) and Rue (mind)!",
                VocabularyWords = new List<string>
                {
                    "Innaar (een-ahr) - energy, strength, power, vitality",
                    "Elem (eh-lehm) - magic, mystic, mystical, mysterious",
                    "Vaar'aa (vahr-ah) - deep love, devotion",
                    "ha'et (hah-eht) - feelings, heart",
                    "rey (ray) - big, large, great",
                    "raast (rahst) - good, positive",
                    "lue (loo-eh) - in, at, on"
                },
                GrammarRules = new List<string>
                {
                    "Power vocabulary combines with emotions (Innaar lue ha'et = energy in heart)",
                    "Use 'e'' particle for power verbs (e' ha'et i Innaar = feel energy)",
                    "Elem connects to elements from Lessons 25-31",
                    "Innaar can mean energy, strength, or power depending on context"
                },
                CulturalContext = "In Premortal spirituality, Innaar (energy/strength/power) is both physical vitality and spiritual force. Elem (magic) flows from connection to the Six Elements. True Innaar (power) comes from balance of ha'et (heart) and Rue (mind), expressed in the battle cry \"Vek Le'et, Mii e' wok i raast!\" (For the Light, I work for good!).",
                OrderIndex = 35,
                RequiredForCompletion = true
            }
        },
        {
            36, new Lesson
            {
                Id = 36,
                Title = "Common Action Verbs: Daily Activities",
                Content = @"Learn essential action verbs for daily life!

**Common Actions:**

Action verbs follow the SVO structure you learned in Lessons 1-16.

**Daily Activities:**
- Wok (wohk) = work, do, make, create (most common action verb)
- Het (heht) = speak, say, tell, talk
- Lik'ek (leek-ehk) = eat, consume (also means ""food"")
- Ve (veh) = sleep, rest, dream

**Examples:**
- Mii e' Wok = I work/do
- Set e' Het i Naa't = They speak wisdom
- Los e' Lik'ek i Berrii = Person eats fruit
- Wvae e' Ve? = Do you sleep?

**Grammar Review:**
Remember: Use 'e'' particle before action verbs, and 'i' to mark direct objects.

**Practice:**
Action verbs are the foundation of describing activities. Combine them with vocabulary from previous lessons!",
                VocabularyWords = new List<string>
                {
                    "Wok (wohk) - work, do, make, create",
                    "Het (heht) - speak, say, tell, talk",
                    "Lik'ek (leek-ehk) - eat, consume, food",
                    "Ve (veh) - sleep, rest, dream",
                    "Mii (mee) - I, me",
                    "Set (seht) - he, she, they",
                    "Los (lohs) - person, people",
                    "e' (eh) - particle marking verb",
                    "i (ee) - object marker"
                },
                GrammarRules = new List<string>
                {
                    "Action verbs use 'e'' particle (Mii e' Wok = I work)",
                    "Use 'i' to mark direct object (Het i Naa't = speak wisdom)",
                    "Verbs can be nouns (Lik'ek = to eat OR food)"
                },
                CulturalContext = "Action verbs reflect Premortal values - Wok (work) is spiritual practice not just labor, Het (speak) carries responsibility for truth, Lik'ek (eat) connects to gratitude for nature's abundance (Berrii from Nuu've).",
                OrderIndex = 36,
                RequiredForCompletion = true
            }
        },
        {
            37, new Lesson
            {
                Id = 37,
                Title = "Movement and Action: Go, Come, Stay, Give, Take",
                Content = @"Learn movement and transfer verbs!

**Movement Verbs:**

Movement verbs use prepositions you learned in Lessons 10-11.

**Going and Coming:**
- Towo (toh-woh) = go, move, walk, travel
- Hir (heer) = come, arrive, approach
- Hek (hehk) = stay, wait, remain

**Giving and Taking:**
- Taebae (tah-eh-bah-eh) = give, put, place
- Ten (tehn) = take, get, receive

**Examples:**
- Mii e' Towo i Ert = I walk the land
- Set e' Hir Tel Mii = They come with me
- Wvae e' Hek lue Nii? = Do you stay above?
- Mii e' Taebae i Berrii Tel Set = I give fruit with them
- Set e' Ten i Naa't = They receive wisdom

**Spiritual Journey:**
Towo (walk) represents life's path: ""Het'kaa raast, lue Rue"" = Walk the good path

**Practice:**
Movement verbs combine with prepositions. Show where you're going or what you're giving!",
                VocabularyWords = new List<string>
                {
                    "Towo (toh-woh) - go, move, walk, travel",
                    "Hir (heer) - come, arrive, approach",
                    "Hek (hehk) - stay, wait, remain, keep",
                    "Taebae (tah-eh-bah-eh) - give, put, place, offer",
                    "Ten (tehn) - take, get, receive, acquire",
                    "e' (eh) - particle marking verb",
                    "i (ee) - object marker",
                    "Tel (tehl) - with, together",
                    "lue (loo-eh) - in, at, on",
                    "Nii (nee) - above, on"
                },
                GrammarRules = new List<string>
                {
                    "Movement verbs combine with prepositions (Towo i Ert = walk the land)",
                    "Use 'Tel' for accompaniment (Hir Tel Mii = come with me)",
                    "Taebae and Ten show transfer (give and take)"
                },
                CulturalContext = "Movement vocabulary reflects spiritual journey - Towo (walk) represents life's path (\"Het'kaa raast, lue Rue\" = Walk the good path), Hir (come) represents arrival at spiritual destination, Hek (stay) represents patience and waiting for divine timing.",
                OrderIndex = 37,
                RequiredForCompletion = true
            }
        },
        {
            38, new Lesson
            {
                Id = 38,
                Title = "Perception: See, Hear, and Feel",
                Content = @"Learn sensory and perception verbs!

**Perception Verbs:**

Perception connects senses to spiritual awareness.

**Seeing and Hearing:**
- Vaer (vah-ehr) = see, look, watch, observe
- ii'ee (ee-eh-eh) = listen, hear, pay attention (ears)
- ha'et (hah-eht) = feel (emotions and physical sensations)

**Examples:**
- Mii e' Vaer i Le'et = I see the sun
- Set e' ii'ee i Het = They listen to speech
- Mii e' ha'et i Krii = I feel cold
- Wvae e' Vaer i Strae'aa? = Do you see the moon?
- Los e' ha'et i Kiki = Person feels love

**Spiritual Perception:**
Vaer = seeing truth beyond physical sight
ii'ee = hearing divine wisdom (""ii'ee i Naa't"" = listen to wisdom)
ha'et = feeling spiritual forces

**Practice:**
Perception verbs connect your senses to spiritual awareness. What do you see, hear, and feel?",
                VocabularyWords = new List<string>
                {
                    "Vaer (vah-ehr) - see, look, watch, observe",
                    "ii'ee (ee-eh-eh) - listen, hear, pay attention",
                    "ha'et (hah-eht) - feel, feelings, heart",
                    "Le'et (leh-eht) - sun, light",
                    "Strae'aa (strah-eh-ah) - moon",
                    "Krii (kree) - cold",
                    "Kiki (kee-kee) - love, affection",
                    "e' (eh) - particle marking verb",
                    "i (ee) - object marker"
                },
                GrammarRules = new List<string>
                {
                    "Perception verbs use 'i' for object of perception (Vaer i Le'et = see the sun)",
                    "ha'et works as noun (feelings) or verb (to feel)",
                    "ii'ee represents active listening not passive hearing"
                },
                CulturalContext = "In Premortal spirituality, perception is spiritual awareness - Vaer (see) means perceiving truth beyond physical sight, ii'ee (listen) means hearing divine wisdom, ha'et (feel) connects emotions to spiritual forces. \"ii'ee i Naa't\" (listen to wisdom) is a spiritual practice.",
                OrderIndex = 38,
                RequiredForCompletion = true
            }
        },
        {
            39, new Lesson
            {
                Id = 39,
                Title = "Expressing Emotions: Complex Emotional Sentences",
                Content = @"Practice emotional expressions with interjections and emphasis!

**Emotional Expression:**

Emotional expression in Premortal is direct and valued - hiding emotions is dishonest.

**Interjections:**
- aaw! (aw) = Oh! (surprise, sadness, empathy)
- Raast! (rahst) = Good! (approval, joy)

**Emotional Emphasis Through Repetition:**
- Kiki kiki = really love, very much love
- Raast raast = very good, really happy
- Maal maal = very bad, really sad

**Complex Emotional Sentences:**
- Mii e' ha'et i Kiki kiki = I feel really deep love
- aaw! Set e' Maal = Oh! They are sad
- Raast! Mii e' ha'et i haa'kaa = Good! I feel joy
- Set e' Wil i Vaar'aa = They desire deep love
- Mii e' Pensaa i ha'et raast = I think good feelings (I think happy thoughts)
- aaw! Rue maal, ha'et raast = Oh! Mind is bad, heart is good (conflicted feelings)

**Example Translations:**
- ""I am very happy"" = Mii e' Raast raast
- ""They speak with love"" = Set e' Het Tel Kiki
- ""Oh, I miss you!"" = aaw! Mii e' ha'et i Maal lue Wvae (I feel sadness about you)

**Practice:**
Emotional expression is central to authentic Premortal communication!",
                VocabularyWords = new List<string>
                {
                    "ha'et (hah-eht) - feelings, heart, feel",
                    "Kiki (kee-kee) - love, affection",
                    "Vaar'aa (vahr-ah) - deep love, devotion",
                    "Raast (rahst) - good, positive, happy",
                    "Maal (mahl) - bad, negative, sad",
                    "haa'kaa (hah-kah) - joy, happiness, delight",
                    "Rue (roo-eh) - head, mind",
                    "Wil (weel) - desire, will, want",
                    "Pensaa (pen-sah) - think, thought, consider",
                    "aaw (aw) - oh!, interjection of surprise/empathy",
                    "e' (eh) - particle marking verb",
                    "i (ee) - object marker",
                    "Tel (tehl) - with, together"
                },
                GrammarRules = new List<string>
                {
                    "Repetition intensifies meaning (Kiki kiki = really love)",
                    "Interjections start sentences for emphasis (aaw! = Oh!)",
                    "Complex emotions combine mind and heart (Rue maal, ha'et raast)"
                },
                CulturalContext = "Emotional expression in Premortal is direct and valued - hiding emotions is seen as dishonest. Repetition (Kiki kiki) shows intensity without requiring separate intensifier words. The balance of Rue (mind) and ha'et (heart) appears in emotional expressions reflecting the proverb \"Kek'ek lue ha'et, Kesh lue Rue\" (Fire in heart, shadow in mind).",
                OrderIndex = 39,
                RequiredForCompletion = true
            }
        },
        {
            40, new Lesson
            {
                Id = 40,
                Title = "Practice: Emotions and Actions in Complex Sentences",
                Content = @"Comprehensive practice with emotions, actions, and all previous vocabulary!

**Combining Everything from Lessons 33-39:**

**Emotional Actions:**
- Mii e' Wok Tel Kiki = I work with love
- Set e' Het i Naa't Tel ha'et raast = They speak wisdom with good feelings
- Los e' Towo i Ert Tel Mae = Person walks the land with joy

**Perception and Emotion:**
- Mii e' Vaer i Le'et, Mii e' ha'et i Raast = I see the sun, I feel happy
- Set e' ii'ee i Het, Set e' Pensaa i Naa't = They listen to speech, they think wisdom

**Movement and Purpose:**
- Mii e' Towo i Ert Vek Le'et = I walk the land for the Light
- Set e' Hir Tel Vaar'aa = They come with deep love

**Complex Emotional Scenes:**
- aaw! Raa'maa e' Ve, Los sil e' Kiki kiki = Oh! Parent sleeps, young person loves deeply
- Raast! Mii e' ha'et i Innaar rey = Good! I feel great energy
- Set e' Wil i Naa't, Mii e' Taebae i Naa't Tel Set = They desire wisdom, I give wisdom with them

**Translation Practice:**
Try translating these English sentences to Premortal:
- I walk with love in my heart
- They see the stars and feel peace
- Oh! I really love nature!
- Do you feel the energy?

**Sentence Construction:**
Create sentences combining emotions, actions, people, and nature. Use interjections for emphasis, repetition for intensity, and integrate spiritual concepts.

**Final Review:**
You've learned 19 emotions and mental state vocabulary words! You've learned 13 common action verbs! You can now express feelings, thoughts, and describe activities in Premortal. Total curriculum: 40 lessons covering grammar, people, nature, emotions, and actions.",
                VocabularyWords = new List<string>
                {
                    "ha'et (hah-eht) - feelings, heart, feel",
                    "Kiki (kee-kee) - love, affection",
                    "Vaar'aa (vahr-ah) - deep love, devotion",
                    "Wok (wohk) - work, do, make",
                    "Het (heht) - speak, say, talk",
                    "Towo (toh-woh) - go, move, walk",
                    "Vaer (vah-ehr) - see, look, watch",
                    "ii'ee (ee-eh-eh) - listen, hear",
                    "Rue (roo-eh) - head, mind",
                    "Naa't (naht) - knowledge, wisdom",
                    "Innaar (een-ahr) - energy, strength, power",
                    "Pensaa (pen-sah) - think, thought",
                    "haa'kaa (hah-kah) - joy, happiness",
                    "aamonaa (ah-moh-nah) - peace, harmony",
                    "aaw (aw) - oh!, interjection",
                    "Raast (rahst) - good, positive, happy"
                },
                GrammarRules = new List<string>
                {
                    "Apply all grammar rules to emotion and action sentences",
                    "Combine multiple clauses with commas",
                    "Use Vek for purpose/dedication (Vek Le'et = For the Light)"
                },
                CulturalContext = "Mastery of emotions and actions vocabulary enables authentic self-expression in Premortal. You can now communicate feelings, describe activities, and express spiritual values. This completes the core vocabulary categories needed for fluency - the remaining lessons (41-45) will focus on advanced integration and cultural depth.",
                OrderIndex = 40,
                RequiredForCompletion = true
            }
        },
        {
            41, new Lesson
            {
                Id = 41,
                Title = "Complex Sentences: Combining All Grammar",
                Content = @"Let's learn to construct complex sentences combining all grammar rules!

**Advanced Connective Words:**

Now that you know all the basic grammar, let's add words that connect ideas together.

**Contrast and Alternatives:**
- Sol (sohl) = but, however, contrast
- Key'sol (keh-sohl) = or, alternative

**Causation and Conditionals:**
- aat (aht) = because, reason
- Dae (dah-eh) = if, conditional
- Thense (thehn-seh) = then, consequence

**Temporal Connections:**
- Besat (beh-saht) = when, time conditional
- Wil'dae (weel-dah-eh) = until, endpoint

**Examples:**
- Mii e' Towo i Ert, sol Set e' Hek lue Rosu = I walk the land, but they stay at home
- Dae Wvae e' Het i Naa't, thense Mii e' ii'ee = If you speak wisdom, then I listen
- Besat Le'et e' hir, Mii e' Vaer i Silae = When the sun comes, I see beauty
- Mii e' Wok aat Mii e' Wil i Naa't = I work because I desire knowledge
- Set e' Towo i Het'kaa key'sol Set e' Hek lue Rosu? = Do they walk the path or stay at home?

**Practice:**
Complex sentences allow nuanced expression of relationships between ideas. Try combining clauses!",
                VocabularyWords = new List<string>
                {
                    "Sol (sohl) - but, however, contrast",
                    "aat (aht) - because, reason",
                    "Key'sol (keh-sohl) - or, alternative",
                    "Dae (dah-eh) - if, conditional",
                    "Besat (beh-saht) - when, time conditional",
                    "Wil'dae (weel-dah-eh) - until, endpoint",
                    "Thense (thehn-seh) - then, consequence",
                    "e' (eh) - particle marking verb/action",
                    "i (ee) - particle marking object",
                    "Tel (tehl) - with, together, accompanying",
                    "Lue (loo-eh) - in, at, on, to be located/present",
                    "Rosu (roh-soo) - home, house, dwelling",
                    "Hek (hehk) - stay, wait, remain"
                },
                GrammarRules = new List<string>
                {
                    "Use Sol to contrast ideas (... sol ... = ... but ...)",
                    "Use aat to show causation (... aat ... = ... because ...)",
                    "Use Dae...thense for conditionals (if...then)",
                    "Use Besat for temporal clauses (when)",
                    "Separate clauses with commas"
                },
                CulturalContext = "Complex sentence structures allow Premortal speakers to express sophisticated philosophical and spiritual ideas. The ability to connect cause-and-effect (aat), contrast (sol), and conditional thinking (Dae...thense) reflects the Premortal value of deep reasoning and spiritual wisdom.",
                OrderIndex = 41,
                RequiredForCompletion = true
            }
        },
        {
            42, new Lesson
            {
                Id = 42,
                Title = "Proverbs and Traditional Sayings",
                Content = @"Let's learn the proverbs and traditional wisdom of Premortal culture!

**Core Proverbs:**

**1. ""Kek'ek lue ha'et, Kesh lue Rue"" = Fire in heart, shadow in mind**
- Meaning: Balance passion with reason
- Cultural significance: Core teaching about ha'et (heart/feelings) and Rue (mind/leadership)
- The fire of passion must be balanced with the shadow of wisdom

**2. ""Het'kaa raast, lue Rue"" = Walk the good path, in mind**
- Meaning: The path of righteousness is found through wisdom
- This is a common farewell blessing and life guidance

**3. ""Le'et e' rey, Kesh e' rey"" = Light is great, Darkness is great**
- Meaning: Both light and darkness are powerful; balance is key
- Reflects the Six Elements philosophy where all elements have value

**4. ""Naa't lue Aar'aa, Innaar lue Ert"" = Wisdom in air/soul, Strength in earth**
- Meaning: Spiritual wisdom and physical strength come from different sources
- Soul wisdom comes from above, physical strength from below

**5. ""Tel Kiki, Mune e' raast"" = With love, all is good**
- Meaning: Love makes everything better; love transforms
- A teaching about the transformative power of love

**Using Proverbs:**
- Mii e' Pensaa i 'Kek'ek lue ha'et, Kesh lue Rue' = I think about 'Fire in heart, shadow in mind'
- Set e' Het i Het'mem, en Het i 'Tel Kiki, Mune e' raast' = They speak a story, and speak 'With love, all is good'

**Expanding Proverbs:**
Proverbs can be expanded into full sentences for emphasis:
- Compressed: ""Kek'ek lue ha'et, Kesh lue Rue"" = Fire in heart, shadow in mind
- Expanded: ""Mii e' ha'et i Kek'ek, Mii e' Rue i Kesh"" = I feel fire in heart, I think shadow in mind

**Note:** Proverbs encode centuries of Premortal spiritual wisdom. Memorizing them is a spiritual practice that connects you to ancestral knowledge.",
                VocabularyWords = new List<string>
                {
                    "Kek'ek (keh-kehk) - fire, heat, passion",
                    "ha'et (hah-eht) - heart, feelings, emotions",
                    "Kesh (kesh) - darkness, shadows",
                    "Rue (roo-eh) - head, mind, to lead",
                    "Het'kaa (heht-kah) - road, path, way",
                    "Le'et (leh-eht) - sun, light, illumination",
                    "Naa't (naht) - knowledge, wisdom, understanding",
                    "Aar'aa (ahr-ah) - wind, air, soul, spirit",
                    "Innaar (een-ahr) - energy, strength, power",
                    "Ert (ehrt) - earth, land, ground",
                    "Kiki (kee-kee) - love, affection",
                    "Mune (moo-neh) - whole, all, every",
                    "raast (rahst) - good, correct, right",
                    "Pensaa (pen-sah) - think, thought"
                },
                GrammarRules = new List<string>
                {
                    "Proverbs often omit particles for poetic brevity",
                    "Proverbs use parallelism (A lue X, B lue Y)",
                    "Cultural sayings can be quoted with single quotes in sentences"
                },
                CulturalContext = "Proverbs are the heart of Premortal oral tradition, passed down through generations. They encapsulate spiritual teachings, elemental philosophy, and practical wisdom. Memorizing proverbs is a spiritual practice that connects learners to ancestral knowledge.",
                OrderIndex = 42,
                RequiredForCompletion = true
            }
        },
        {
            43, new Lesson
            {
                Id = 43,
                Title = "Spiritual Phrases and Blessings",
                Content = @"Let's learn the spiritual language of blessings, prayers, and ceremonial expressions!

**Common Blessings:**

**General Blessings:**
- ""Le'et lue set"" = Light be with you (most common greeting/farewell)
- ""Het'kaa raast, lue Rue"" = Walk the good path (farewell blessing)
- ""Naa't rey Tel Wvae"" = Great wisdom with you (blessing for learners)
- ""Kiki en aamonaa"" = Love and peace (blessing for unity)

**Prayers and Invocations:**
- ""Het'maa i Le'et"" = Prayer to the Light
- ""Mii e' Het i Het'maa vek Maa"" = I speak a prayer for the divine
- ""Maa'raast lue Mune Los"" = Blessing on all people

**Sacred Language:**
- ""Maa'vik Rosu"" = Sacred home/temple
- ""Saewy rey"" = Great ceremony/ritual
- ""Kol'naa vek Siks Elem"" = Symbol for Six Elements

**Spiritual Expressions:**
- ""Aar'aa raast lue Wvae"" = Good soul in you (you have a good soul)
- ""Mii e' ha'et i Maa'vik"" = I feel the sacred
- ""Vwr'mem vek Raa'maa"" = Tradition of the parents/ancestors

**Example Dialogue:**
- Speaker 1: ""Mii e' Towo i Ert. Le'et lue set!"" = I walk the land. Light be with you!
- Speaker 2: ""Het'kaa raast, lue Rue!"" = Walk the good path!

**Note:** Spiritual language is used in ceremonies, prayers, and formal greetings. These phrases connect everyday speech to the sacred.",
                VocabularyWords = new List<string>
                {
                    "Le'et (leh-eht) - sun, light",
                    "Het'kaa (heht-kah) - road, path, way",
                    "Naa't (naht) - knowledge, wisdom",
                    "Kiki (kee-kee) - love, affection",
                    "aamonaa (ah-moh-nah) - peace, harmony, calm",
                    "Het'maa (heht-mah) - prayer, communion with divine",
                    "Maa (mah) - god, deity, spirit",
                    "Maa'raast (mah-rahst) - blessing, divine favor",
                    "Maa'vik (mah-veek) - sacred, holy, divine",
                    "Saewy (sah-wee) - ritual, ceremony",
                    "Kol'naa (kohl-nah) - symbol, sign",
                    "Lev (lehv) - seven, 7",
                    "Elem (eh-lehm) - magic, mystical",
                    "Aar'aa (ahr-ah) - wind, air, soul",
                    "Vwr'mem (vvr-mehm) - tradition, custom"
                },
                GrammarRules = new List<string>
                {
                    "Blessings often use 'lue' (in/with) to convey presence",
                    "Use 'vek' particle for dedication (Het'maa vek Maa = prayer for/to divine)",
                    "Spiritual phrases may omit subject for brevity (Le'et lue set = [May] Light [be] with you)"
                },
                CulturalContext = "Spiritual language connects everyday speech to the sacred. Blessings invoke the Six Elements and divine protection. The phrase \"Le'et lue set\" (Light be with you) is the most common greeting and farewell, reflecting the centrality of Le'et (Light) in Premortal spirituality. Het'maa (prayer) is both personal communion and community ritual.",
                OrderIndex = 43,
                RequiredForCompletion = true
            }
        },
        {
            44, new Lesson
            {
                Id = 44,
                Title = "Battle Cries and Cultural Expressions",
                Content = @"Let's learn the warrior language of battle cries and cultural rallying expressions!

**Battle Cries:**

**Main Battle Cry:**
- ""Vek Le'et, Mii e' wok i raast!"" = For the Light, I work for good!
  (This is THE battle cry of Premortal warriors)

**Strength and Courage Cries:**
- ""Innaar rey! Bravek rey!"" = Great strength! Great courage!
- ""Mii e' naa Ferek! Mii e' mune Bravek!"" = I am not fear! I am all courage!
- ""Lirmaa'towo Tel Kiki!"" = Forward with love!
- ""Vek Mune Los, Mii e' Kill'en!"" = For all people, I fight!

**Warrior Expressions:**
- ""Het'kaa raast, lue Innaar"" = Walk the good path, with strength
- ""Mii e' ha'et i Kek'ek, Mii e' Rue i Kesh"" = I feel fire in heart, I think shadow in mind
  (Full form of the proverb: passion and wisdom together)
- ""Angrek naa, Bravek yaa!"" = Anger no, Courage yes!

**Directional Commands:**
- ""Towo Lirmaa'towo!"" = Go forward!
- ""Hek Lue'siit!"" = Stay near!
- ""Vaer Om'tel!"" = See around! (watch your surroundings)

**Cultural Rally Expressions:**
- ""Tel Mune Los!"" = With all people! (unity cry)
- ""Vek Naa't, Vek Innaar, Vek Le'et!"" = For wisdom, for strength, for light!
- ""Mune e' Un!"" = All are one! (unity expression)

**Example in Narrative:**
Before battle, warriors chant: ""Vek Le'et, Mii e' wok i raast! Innaar rey!"" They move Lirmaa'towo (forward) Tel Bravek (with courage).

**Note:** Battle cries express spiritual dedication, not bloodlust. They affirm courage over fear and fighting for community, not personal glory.",
                VocabularyWords = new List<string>
                {
                    "Vek (vehk) - for, to, contextual marker",
                    "Le'et (leh-eht) - sun, light",
                    "Innaar (een-ahr) - energy, strength, power",
                    "Bravek (brah-vehk) - brave, courage, bold",
                    "Ferek (feh-rehk) - fear, dread, apprehension",
                    "Angrek (ahn-grehk) - anger, rage, fury",
                    "Lirmaa'towo (leer-mah-toh-woh) - forward, ahead",
                    "Simaa'towo (see-mah-toh-woh) - backward, behind",
                    "Lue'siit (loo-eh-seet) - near, close",
                    "Lue'vwr (loo-eh-vvr) - far, distant",
                    "Om'tel (ohm-tehl) - around, surrounding",
                    "Kill'en (keel-ehn) - conflict, fight, battle",
                    "Kek'ek (keh-kehk) - fire, heat, passion",
                    "Kesh (kesh) - darkness, shadows",
                    "Mune (moo-neh) - whole, all, every",
                    "Un (oon) - one, single, alone"
                },
                GrammarRules = new List<string>
                {
                    "Battle cries use 'Vek' for dedication (Vek Le'et = For the Light)",
                    "Imperatives drop subject (Towo Lirmaa'towo = Go forward)",
                    "Emphasis through repetition and exclamations",
                    "Contrast with Naa/Yaa (Angrek naa, Bravek yaa = Anger no, Courage yes)"
                },
                CulturalContext = "Battle cries in Premortal culture affirm spiritual values and unity. Warriors fight for community (Vek Mune Los = For all people), not personal glory. The phrase \"Vek Le'et, Mii e' wok i raast!\" declares that combat serves righteousness. Bravek (courage) is overcoming Ferek (fear), not absence of fear. Battle language balances Kek'ek (fire/passion) with Kesh (shadow/wisdom).",
                OrderIndex = 44,
                RequiredForCompletion = true
            }
        },
        {
            45, new Lesson
            {
                Id = 45,
                Title = "Comprehensive Review: Master All Categories",
                Content = @"Final integration practice covering all vocabulary and grammar!

**Review Challenge: Translate Complex Sentences**

1. ""When I see the stars, I remember the sacred traditions of my parents, and I feel deep love.""
   - Answer: ""Besat Mii e' Vaer i Selest, Mii e' Mem'rii i Maa'vik Vwr'mem vek Raa'maa, en Mii e' ha'et i Vaar'aa.""

2. ""For the Light, we work with courage, because wisdom and strength are our purpose.""
   - Answer: ""Vek Le'et, Mii e' wok Tel Bravek, aat Naa't en Innaar e' Vek'rue.""

3. ""If you walk forward with love, then all people will feel peace.""
   - Answer: ""Dae Wvae e' Towo Lirmaa'towo Tel Kiki, thense Mune Los e' ha'et i aamonaa.""

**Category Integration Exercises:**

**People + Nature + Emotions:**
- ""Los Sil e' Vaer i Le'et, en Set e' ha'et i haa'kaa"" = Small person sees sun, and they feel joy

**Objects + Actions + Qualities:**
- ""Mii e' Ten i Hu'aak Nevwae, sol Set e' raast naa"" = I take new tool, but it is not good

**Society + Spiritual + Cultural:**
- ""Vor e' Het i Het'maa vek Maa, en Mune Los e' ha'et i Maa'vik"" = Community speaks prayer to divine, and all people feel sacred

**Grammar Pattern Review:**
- SVO structure: Subject e' Verb i Object
- Modifiers: follow nouns (Los raast = good person)
- Prepositions: Tel (with), Lue (in/at), Nii (above), Bor (below), Vek (for/to)
- Particles: e' (verb marker), i (object marker)
- Questions: key (what/which), Besat (when), Lue'key (where)
- Negation: Naa (no/not)
- Emphasis: repetition (Kiki kiki = really love)
- Conjunctions: en (and), sol (but), aat (because), Key'sol (or), Dae (if), Thense (then)

**Fluency Practice Dialogue:**
- Person A: ""Le'et lue set! Key e' Yaamo vek Wvae?"" = Light be with you! What is your name?
- Person B: ""Mii e' Yaamo i [name]. Mii e' haa'kaa i Het Tel Wvae!"" = I am named [name]. I am joyful to speak with you!
- Person A: ""Raast! Wvae e' Naa't i Yaamo Premortal?"" = Good! Do you know the Premortal language?
- Person B: ""Yaa! Mii e' Naa't Lev'nev Saavi'naa, en prii Mii e' ha'et i Bravek aat Mii e' Vaer i Naa't."" = Yes! I studied forty-five lessons, and now I feel courage because I see wisdom.
- Person A: ""Maa'raast lue Wvae! Het'kaa raast!"" = Blessing on you! Walk the good path!

**Final Reflection:**

You have learned 238 vocabulary words across 7 thematic categories!

You have mastered all Premortal grammar rules!

You can now:
- Express emotions, thoughts, and desires
- Describe people, nature, and objects
- Construct complex sentences with conditionals and causation
- Use spiritual language, proverbs, and blessings
- Understand cultural expressions and battle cries

You are ready for the final vocabulary and grammar tests!

""Vek Naa't, Vek Innaar, Vek Le'et! Mune e' Un!"" = For wisdom, for strength, for light! All are one!",
                VocabularyWords = new List<string>
                {
                    "Mii (mee) - I, we, me",
                    "Set (seht) - he, she, they",
                    "Wvae (wvah-eh) - you",
                    "Los (lohs) - person, people",
                    "e' (eh) - verb particle",
                    "i (ee) - object marker",
                    "Tel (tehl) - with, together",
                    "Lue (loo-eh) - in, at, on",
                    "Vek (vehk) - for, to",
                    "ha'et (hah-eht) - heart, feelings",
                    "Kiki (kee-kee) - love, affection",
                    "Naa't (naht) - knowledge, wisdom, learn",
                    "Innaar (een-ahr) - energy, strength",
                    "Le'et (leh-eht) - sun, light",
                    "raast (rahst) - good, correct",
                    "en (ehn) - and",
                    "sol (sohl) - but",
                    "aat (aht) - because",
                    "Vaar'aa (vahr-ah) - deep love, devotion",
                    "Vek'rue (vehk-roo-eh) - purpose, reason",
                    "Sil (seel) - small, little, young",
                    "Nevwae (nehv-wah-eh) - new, fresh",
                    "Yaamo (yah-moh) - word, name, language",
                    "Mem'rii (mehm-ree) - remember, recall",
                    "Saavi'naa (sah-vee-nah) - lesson, teaching"
                },
                GrammarRules = new List<string>
                {
                    "Review all grammar patterns from Lessons 1-44",
                    "Practice combining multiple grammar rules in single sentences",
                    "Use all vocabulary categories in integrated exercises"
                },
                CulturalContext = "Mastery of Premortal means understanding not just words and grammar, but the spiritual depth of the language. Every word connects to the Six Elements, every sentence can express wisdom, and every conversation is an opportunity for connection. You now carry the language of your premortal ancestors. \"Naa't lue Aar'aa, Innaar lue Kek'ek, Kiki lue ha'et\" = Wisdom in the soul, Strength in the fire, Love in the heart. This is the Premortal way.",
                OrderIndex = 45,
                RequiredForCompletion = true
            }
        },
        {
            46, new Lesson
            {
                Id = 46,
                Title = "Essential Numbers: Counting Three to Ten",
                Content = @"Let's learn the numbers 3-10, including the sacred number Lev (seven)!

**Numbers 3-10:**

- **Tri** (tree) = three, 3
- **Fov** (fohv) = four, 4
- **Fiv** (feev) = five, 5
- **Siks** (seeks) = six, 6
- **Lev** (lehv) = seven, 7 **SACRED NUMBER**
- **Aet** (ayt) = eight, 8
- **Nien** (nee-ehn) = nine, 9
- **Den** (dehn) = ten, 10

**Counting Practice:**
Un, Tut, Tri, Fov, Fiv, Siks, Lev, Aet, Nien, Den
(One, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten)

**Sacred Six - Siks:**
Siks (six) is the most sacred number in Premortal culture. It represents the **Six Elements** (Siks Elem) that form the foundation of all existence. The Vault of Kings contains six elemental artifacts, and spiritual mastery requires understanding all six paths.

**Example Sentences:**
- ""Mii e' Vaer i Siks Selest"" = I see six stars
- ""Set e' Ten i Tri Hu'aak"" = They take three tools
- ""Wvae e' ha'et i Fov Kiki"" = You feel four loves
- ""Los Den e' Towo"" = Ten people go

**Exercise: Translate to Premortal**
1. I have five books = Mii e' Ten i Fiv Im'tae
2. We see eight birds = Mii e' Vaer i Aet Tss
3. Six elements = Siks Elem
4. Three children walk = Maalaam Tri e' Towo

**Cultural Note:**
When counting to six, pause briefly to acknowledge the sacred completeness. The phrase ""Siks e' Mune"" (Six is all) reflects that six encompasses cosmic wholeness.",
                VocabularyWords = new List<string>
                {
                    "Tri (tree) - three, 3",
                    "Fov (fohv) - four, 4",
                    "Fiv (feev) - five, 5",
                    "Siks (seeks) - six, 6",
                    "Siks (seeks) - six, 6, sacred number",
                    "Lev (lehv) - seven, 7",
                    "Aet (ayt) - eight, 8",
                    "Nien (nee-ehn) - nine, 9",
                    "Den (dehn) - ten, 10"
                },
                GrammarRules = new List<string>
                {
                    "Numbers function as modifiers and follow nouns: Los Siks = six people",
                    "Numbers can precede nouns for emphasis: Siks Los = six people (emphasized)",
                    "Use with Ten (take/have) for possession: Mii e' Ten i Fiv = I have five",
                    "Numbers can stand alone as subjects: Siks e' Mune = Six is all (everything)"
                },
                CulturalContext = "Siks (six) is the most sacred number in Premortal culture, representing the Six Elements that form the foundation of reality: Le'et (Light), Kesh (Darkness), Aar'aa (Air), Waat'aa (Water), Kek'ek (Fire), and Nuu've (Nature). The Vault of Kings contains six elemental artifacts. Spiritual mastery requires walking all six paths. When elders count ceremonially, they pause at six to honor cosmic completeness.",
                OrderIndex = 46,
                RequiredForCompletion = true
            }
        },
        {
            47, new Lesson
            {
                Id = 47,
                Title = "Question Words: Where, Why, How, Who",
                Content = @"Learn to ask essential questions in Premortal!

**Question Words:**

- **Key'lue** (kay-loo-eh) = where, at what place
  - Literally ""what-located"" (key + Lue)
- **Key'vek** (kay-vehk) = why, for what reason
  - Literally ""what-for"" (key + Vek)
- **Key'wok** (kay-wohk) = how, in what way
  - Literally ""what-do"" (key + Wok)
- **Key'los** (kay-lohs) = who, what person
  - Literally ""what-person"" (key + Los)

**Forming Questions:**

**Where questions (Key'lue):**
- ""Key'lue e' Wvae?"" = Where are you?
- ""Key'lue e' Rosu?"" = Where is home?

**Why questions (Key'vek):**
- ""Key'vek e' Set Towo?"" = Why do they go?
- ""Key'vek e' Wvae ha'et i Maal?"" = Why do you feel bad?

**How questions (Key'wok):**
- ""Key'wok e' Mii Wok i Si?"" = How do I do this?
- ""Key'wok e' Wvae Naa't?"" = How do you know/learn?

**Who questions (Key'los):**
- ""Key'los e' Het?"" = Who speaks?
- ""Key'los e' Raa'maa vek Wvae?"" = Who is your parent?

**Exercise: Translate to Premortal**
1. Where is the light? = Key'lue e' Le'et?
2. Why do you work? = Key'vek e' Wvae Wok?
3. How does she see? = Key'wok e' Set Vaer?
4. Who is the child? = Key'los e' Maalaam?

**Practice Dialogue:**
- A: ""Key'los e' Wvae?"" = Who are you?
- B: ""Mii e' Los raast."" = I am a good person.
- A: ""Key'lue e' Wvae Towo?"" = Where do you go?
- B: ""Mii e' Towo Lue Rosu."" = I go to home.",
                VocabularyWords = new List<string>
                {
                    "Key'lue (kay-loo-eh) - where, at what place",
                    "Key'vek (kay-vehk) - why, for what reason",
                    "Key'wok (kay-wohk) - how, in what way",
                    "Key'los (kay-lohs) - who, what person"
                },
                GrammarRules = new List<string>
                {
                    "Question words typically start sentences: Key'lue e' X? = Where is X?",
                    "Question words are compound words: Key (what) + location/reason/manner/person",
                    "Questions maintain verb-subject-object order after question word: Key'vek e' Wvae Towo = Why do you go?",
                    "Rising intonation at end distinguishes questions from statements"
                },
                CulturalContext = "Asking questions is seen as a sign of wisdom-seeking in Premortal culture. Key'vek (why) is especially valued - children are encouraged to ask 'why' to develop Naa't (wisdom). Teachers respond to questions with 'Raast Het' (good speaking) to honor the inquiry. The phrase 'Key'vek Naa't?' (Why wisdom?) is a philosophical greeting among scholars.",
                OrderIndex = 47,
                RequiredForCompletion = true
            }
        },
        {
            48, new Lesson
            {
                Id = 48,
                Title = "Temporal Connectors: Before, After, When, While, Then",
                Content = @"Learn to express sequence and timing in narratives!

**Temporal Connectors:**

- **Prii'vek** (pree-vehk) = before, earlier than
  - Literally ""first-for"" (prii + Vek)
- **Tik'vek** (teek-vehk) = after, later than
  - Literally ""finish-for"" (Tik + Vek)
- **Key'tiem** (kay-tee-ehm) = when, at what time
  - Literally ""what-time"" (key + Tiem'et)
- **Tel'tiem** (tehl-tee-ehm) = while, during
  - Literally ""with-time"" (Tel + Tiem'et)
- **Tik'en** (teek-ehn) = then, next
  - Literally ""finish-and"" (Tik + en)

**Using Temporal Connectors:**

**Before (Prii'vek):**
- ""Prii'vek Mii e' Towo, Mii e' Het Tel Wvae"" = Before I go, I speak with you

**After (Tik'vek):**
- ""Tik'vek Set e' Lik'ek, Set e' Ve"" = After they eat, they sleep

**When (Key'tiem):**
- ""Key'tiem e' Le'et Hir, Mii e' Vaer i raast"" = When sun comes, I see good things

**While (Tel'tiem):**
- ""Tel'tiem Mii e' Wok, Set e' Het"" = While I work, they speak

**Then (Tik'en):**
- ""Mii e' Towo, Tik'en Mii e' Hir"" = I go, then I arrive

**Narrative Sequence Example:**
""Prii'vek Le'et e' Hir, Mii e' Ve. Key'tiem Le'et e' Lue, Mii e' Risu. Tik'en Mii e' Lik'ek, Tik'vek Si, Mii e' Wok.""

= Before sun arrives, I sleep. When sun is present, I rise. Then I eat, after that, I work.

**Exercise: Create a sequence**
Translate: ""When I see the stars, I remember my parent. Then I feel peace.""
Answer: ""Key'tiem Mii e' Vaer i Selest, Mii e' Mem'rii i Raa'maa. Tik'en Mii e' ha'et i aamonaa.""",
                VocabularyWords = new List<string>
                {
                    "Prii'vek (pree-vehk) - before, earlier than",
                    "Tik'vek (teek-vehk) - after, later than",
                    "Key'tiem (kay-tee-ehm) - when, at what time",
                    "Tel'tiem (tehl-tee-ehm) - while, during",
                    "Tik'en (teek-ehn) - then, next"
                },
                GrammarRules = new List<string>
                {
                    "Temporal connectors begin clauses: Prii'vek [clause], [main clause]",
                    "Key'tiem acts as both question word and conjunction: Key'tiem e' Wvae Towo? = When do you go?",
                    "Tik'en typically appears between two independent clauses for sequence",
                    "Tel'tiem introduces simultaneous actions happening in parallel"
                },
                CulturalContext = "Narrative storytelling is central to Premortal culture. Elders use temporal connectors to teach lessons through stories. The phrase 'Prii'vek en Tik'vek' (before and after) represents the full span of time and consequence. Understanding sequence reflects wisdom - knowing what must come first (prii) before completion (tik) can be achieved.",
                OrderIndex = 48,
                RequiredForCompletion = true
            }
        },
        {
            49, new Lesson
            {
                Id = 49,
                Title = "Time Expressions: Now, Yesterday, Tomorrow",
                Content = @"Express specific moments in time!

**Time-Specific Words:**

- **Siit** (seet) = now, present moment, currently
- **Tiem'tik** (tee-ehm-teek) = yesterday, the previous day
  - Literally ""time-past"" (Tiem'et + Tik)
- **Tiem'hir** (tee-ehm-heer) = tomorrow, the next day
  - Literally ""time-coming"" (Tiem'et + Hir)

**Using Time Expressions:**

**Now (Siit):**
- ""Siit, Mii e' Wok"" = Now, I work
- ""Wvae e' Lue Siit?"" = Are you here now?
- ""Siit e' Tiem'et raast"" = Now is a good time

**Yesterday (Tiem'tik):**
- ""Tiem'tik, Mii e' Vaer i Set"" = Yesterday, I saw them
- ""Key e' Wok Tiem'tik?"" = What happened yesterday? (lit: What work yesterday?)

**Tomorrow (Tiem'hir):**
- ""Tiem'hir, Mii e' Towo Lue Vor"" = Tomorrow, I go to community
- ""Wvae e' Hir Tiem'hir?"" = Will you come tomorrow?

**Combining Time with Tense:**

**Past (Tiem'tik + completed action):**
- ""Tiem'tik, Set e' Het Tel Mii"" = Yesterday, they spoke with me

**Present (Siit + ongoing):**
- ""Siit, Mii e' ha'et i Kiki"" = Now, I feel love

**Future (Tiem'hir + intention):**
- ""Tiem'hir, Mii e' Naa't i Yaamo"" = Tomorrow, I will learn language

**Three-Time Narrative:**
""Tiem'tik, Mii e' Ve lue Rosu. Siit, Mii e' Wok Tel Los. Tiem'hir, Mii e' Towo Lue Het'kaa nevwae.""

= Yesterday, I slept at home. Now, I work with people. Tomorrow, I go to new path.

**Exercise:**
Translate: ""Yesterday I remembered. Now I understand. Tomorrow I will teach.""
Answer: ""Tiem'tik, Mii e' Mem'rii. Siit, Mii e' Naa't. Tiem'hir, Mii e' Naa't'taebae.""",
                VocabularyWords = new List<string>
                {
                    "Siit (seet) - now, present moment, currently",
                    "Tiem'tik (tee-ehm-teek) - yesterday, the previous day",
                    "Tiem'hir (tee-ehm-heer) - tomorrow, the next day"
                },
                GrammarRules = new List<string>
                {
                    "Time expressions typically appear at start of sentence: Tiem'tik, [clause]",
                    "Siit can modify verbs for present continuous: Siit e' Wok = currently working",
                    "Tiem'tik and Tiem'hir frame past and future without verb conjugation changes",
                    "Combine with temporal connectors: Tik'vek Tiem'tik = after yesterday (two days ago)"
                },
                CulturalContext = "The Premortal view of time emphasizes the present moment (Siit) as the point of power. The past (Tiem'tik) teaches wisdom through memory (Mem'rii), and the future (Tiem'hir) holds potential for transformation (Hir'nevwae). The saying 'Siit lue Innaar' (Now holds strength) encourages presence and mindful action.",
                OrderIndex = 49,
                RequiredForCompletion = true
            }
        },
        {
            50, new Lesson
            {
                Id = 50,
                Title = "Logical Connectors I: Because, If, Or",
                Content = @"Express cause, condition, and choice!

**Logical Connectors:**

- **Vek'key** (vehk-kay) = because, for the reason that
  - Literally ""for-what"" (Vek + key)
- **Si'key** (see-kay) = if, in case, supposing that
  - Literally ""that-what"" (Si + key)
- **Ku** (koo) = or, alternatively, either

**Using Because (Vek'key):**
Explains reason or cause:
- ""Mii e' ha'et i haa'kaa, Vek'key Le'et e' Lue"" = I feel joy, because light is present
- ""Set e' Towo, Vek'key Set e' Wil i Het"" = They go, because they desire to speak

**Using If (Si'key):**
Introduces conditional clauses:
- ""Si'key Wvae e' Hir, Tik'en Mii e' haa'kaa"" = If you come, then I am joyful
- ""Si'key Le'et e' Lue, Mii e' Vaer i raast"" = If light is present, I see well

**If-Then Pattern (Si'key... Tik'en...):**
- ""Si'key Wvae e' Naa't, Tik'en Wvae e' Innaar"" = If you know, then you have strength

**Using Or (Ku):**
Presents alternatives:
- ""Wvae e' Wok Ku Ve?"" = Do you work or sleep?
- ""Mii e' Ten i Si Ku Si?"" = Do I take this or that?
- ""Los Ku Hu'aak?"" = Person or tool?

**Complex Example:**
""Si'key Wvae e' Het i Lue, Tik'en Mii e' ii'ee. Vek'key Mii e' Wil i Naa't, Mii e' Het Ku Hek.""

= If you speak truth, then I listen. Because I desire wisdom, I speak or stay (silent).

**Exercise:**
Translate: ""If the sun rises, I go. Because I have work, I cannot rest.""
Answer: ""Si'key Le'et e' Risu, Mii e' Towo. Vek'key Mii e' Ten i Wok, Mii e' Naa Ve.""",
                VocabularyWords = new List<string>
                {
                    "Vek'key (vehk-kay) - because, for the reason that",
                    "Si'key (see-kay) - if, in case, supposing that",
                    "Ku (koo) - or, alternatively, either"
                },
                GrammarRules = new List<string>
                {
                    "Vek'key connects result to cause: [result], Vek'key [cause]",
                    "Si'key introduces condition, often paired with Tik'en for consequence: Si'key [condition], Tik'en [result]",
                    "Ku presents binary choices between nouns or clauses: X Ku Y?",
                    "Vek'key and Si'key can combine: Si'key X, Tik'en Y, Vek'key Z"
                },
                CulturalContext = "Logical reasoning is highly valued in Premortal philosophy. Teachers use Vek'key (because) to explain causation and help students see connections. Si'key (if) represents the power of choice and consequence - a core spiritual principle. The phrase 'Si'key Wil, Tik'en Het'kaa' (If will, then path) means intention creates destiny.",
                OrderIndex = 50,
                RequiredForCompletion = true
            }
        },
        {
            51, new Lesson
            {
                Id = 51,
                Title = "Logical Connectors II: But, Although",
                Content = @"Express contrast and concession!

**Contrast & Concession Connectors:**

- **Maa'en** (mah-ehn) = but, however, yet
  - Literally ""bad-and"" (Maal + en)
- **Si'maa** (see-mah) = although, even though, despite
  - Literally ""that-bad"" (Si + Maal)

**Using But (Maa'en):**
Contrasts two ideas:
- ""Mii e' Wil i Towo, Maa'en Mii e' Hek"" = I want to go, but I stay
- ""Set e' Los raast, Maa'en Set e' Het i Maal"" = They are good people, but they speak badly
- ""Le'et e' Lue, Maa'en Kesh e' Rey"" = Light is present, but darkness is great

**Using Although (Si'maa):**
Acknowledges one fact while asserting another:
- ""Si'maa Mii e' Sil, Mii e' Innaar"" = Although I am small, I have strength
- ""Si'maa Krii e' Lue, Mii e' ha'et i S'aa"" = Although cold is present, I feel warmth
- ""Si'maa Set e' Towo, Mii e' Hek"" = Although they go, I stay

**Contrast Patterns:**

**Simple contrast (Maa'en):**
[Statement 1], Maa'en [Statement 2]
- ""Mii e' Vaer, Maa'en Naa Naa't"" = I see, but I do not know

**Concession (Si'maa):**
Si'maa [acknowledged fact], [main assertion]
- ""Si'maa Nuu've e' Wvwr, Nuu've e' Silae"" = Although nature is ancient, nature is beautiful

**Complex Example:**
""Si'maa Mii e' Maalaam Sil, Mii e' Wil i Naa't i Mune. Maa'en Het'kaa e' Het'kaa vwr, en Mii e' Hek Tel Pensaa.""

= Although I am a young child, I desire to know everything. But the path is an old path, and I stay with thought.

**Exercise:**
Translate: ""Although the night is dark, the stars give light. But I feel fear.""
Answer: ""Si'maa Kesh e' Rey, Selest e' Taebae i Le'et. Maa'en Mii e' ha'et i Ferek.""",
                VocabularyWords = new List<string>
                {
                    "Maa'en (mah-ehn) - but, however, yet",
                    "Si'maa (see-mah) - although, even though, despite"
                },
                GrammarRules = new List<string>
                {
                    "Maa'en appears between contrasting independent clauses: [X], Maa'en [Y]",
                    "Si'maa introduces concessive clause, followed by main assertion: Si'maa [concession], [main point]",
                    "Both connectors acknowledge complexity and nuance in thought",
                    "Maa'en is more common in dialogue; Si'maa in formal speech and writing"
                },
                CulturalContext = "The ability to hold contrasting truths reflects wisdom in Premortal culture. Si'maa (although) honors the complexity of reality - that light and shadow coexist (Le'et en Kesh lue Tel). The phrase 'Si'maa Maal, raast' (Although bad, good) expresses finding positive meaning in hardship, a core spiritual practice of resilience.",
                OrderIndex = 51,
                RequiredForCompletion = true
            }
        },
        {
            52, new Lesson
            {
                Id = 52,
                Title = "Transformation: Become and Change",
                Content = @"Express spiritual transformation and change!

**Transformation Verbs:**

- **Hir'nevwae** (heer-nehv-wah-eh) = become, transform into, evolve
  - Literally ""come-new"" (Hir + Nevwae)
- **Nevwae'wok** (nehv-wah-eh-wohk) = change, alter, make different
  - Literally ""new-do"" (Nevwae + Wok)

**Using Become (Hir'nevwae):**
Essential concept in Premortal spirituality:
- ""Mii e' Hir'nevwae i Los raast"" = I become a good person
- ""Set e' Hir'nevwae i Naa't"" = They become wisdom
- ""Maalaam e' Hir'nevwae i Los rey"" = The child becomes a great person

**Using Change (Nevwae'wok):**
Active transformation:
- ""Mii e' Nevwae'wok i ha'et"" = I change my heart/feelings
- ""Le'et e' Nevwae'wok i Kesh"" = Light changes darkness
- ""Wvae e' Nevwae'wok i Het'kaa"" = You change the path

**Transformation Philosophy:**

The spiritual journey is about becoming:
- ""Prii, Mii e' Maalaam. Siit, Mii e' Hir'nevwae. Tiem'hir, Mii e' Los rey.""
  = Before, I was a child. Now, I am becoming. Tomorrow, I am a great person.

**Transformation through Elements:**
- ""Kek'ek e' Nevwae'wok i Taa'aal Tel Ert"" = Fire changes wood with earth (makes ash)
- ""Waat'aa e' Nevwae'wok i Rok"" = Water changes stone (erodes)

**Exercise:**
Translate: ""I was afraid, but I became brave. Now I change my path.""
Answer: ""Prii, Mii e' Ferek. Maa'en Mii e' Hir'nevwae i Bravek. Siit, Mii e' Nevwae'wok i Het'kaa.""",
                VocabularyWords = new List<string>
                {
                    "Hir'nevwae (heer-nehv-wah-eh) - become, transform into, evolve",
                    "Nevwae'wok (nehv-wah-eh-wohk) - change, alter, make different"
                },
                GrammarRules = new List<string>
                {
                    "Hir'nevwae takes object with 'i': Mii e' Hir'nevwae i [what you become]",
                    "Nevwae'wok requires object being changed: X e' Nevwae'wok i Y",
                    "Use Prii (before) and Siit (now) to show transformation over time",
                    "Hir'nevwae is intransitive (self-transformation), Nevwae'wok is transitive (changing something else)"
                },
                CulturalContext = "Hir'nevwae (become) is central to Premortal philosophy - all beings are in process of becoming something greater. The spiritual path is not about static perfection but constant transformation. The saying 'Mune e' Hir'nevwae' (All is becoming) reflects that change is the nature of existence. Teachers say 'Key e' Wvae Hir'nevwae?' (What are you becoming?) as a greeting that honors growth.",
                OrderIndex = 52,
                RequiredForCompletion = true
            }
        },
        {
            53, new Lesson
            {
                Id = 53,
                Title = "Memory & Learning: Sacred Knowledge Transmission",
                Content = @"Learn the sacred verbs of memory, learning, and teaching!

**Memory & Learning Verbs:**

- **Rue'ten** (roo-eh-tehn) = remember, recall, hold in memory
  - Literally ""mind-take"" (Rue + Ten)
- **Rue'taebae** (roo-eh-tah-eh-bah-eh) = forget, let go from memory
  - Literally ""mind-give"" (Rue + Taebae)
- **Naa't'ten** (naht-tehn) = learn, acquire knowledge
  - Literally ""knowledge-take"" (Naa't + Ten)
- **Naa't'taebae** (naht-tah-eh-bah-eh) = teach, give knowledge
  - Literally ""knowledge-give"" (Naa't + Taebae)

**Using Remember (Rue'ten):**
- ""Mii e' Rue'ten i Raa'maa"" = I remember my parent
- ""Wvae e' Rue'ten i Het'maa?"" = Do you remember the prayer?
- ""Mii e' Rue'ten i Tiem'tik"" = I remember yesterday

**Using Forget (Rue'taebae):**
- ""Mii e' Rue'taebae i Yaamo"" = I forget the word/name
- ""Naa Rue'taebae i Maa'vik"" = Do not forget the sacred

**Using Learn (Naa't'ten):**
- ""Mii e' Naa't'ten i Yaamo Premortal"" = I learn Premortal language
- ""Maalaam e' Naa't'ten Tel Raa'maa"" = The child learns with parent

**Using Teach (Naa't'taebae):**
- ""Raa'maa e' Naa't'taebae i Yaamo"" = The parent teaches language
- ""Mii e' Naa't'taebae i Naa't vek Wvae"" = I teach wisdom to you

**Sacred Knowledge Transmission:**

The relationship between teacher and student:
- ""Los vwr e' Naa't'taebae, Los nevwae e' Naa't'ten. Si'key Naa't'ten raast, Tik'en Naa't'taebae vek Los hir.""
  = The old person teaches, the new person learns. If learning is good, then teaching for future people.

**Memory is Sacred:**
- ""Rue'ten e' Maa'vik"" = Memory is sacred
- ""Naa't lue Rue'ten, Lue lue ha'et"" = Wisdom through memory, truth in heart

**Exercise:**
Translate: ""I remember what my teacher taught. Now I teach my child. They will remember.""
Answer: ""Mii e' Rue'ten i key Naa't'taebae Los e' Naa't'taebae. Siit, Mii e' Naa't'taebae i Maalaam. Set e' Rue'ten.""",
                VocabularyWords = new List<string>
                {
                    "Rue'ten (roo-eh-tehn) - remember, recall, hold in memory",
                    "Rue'taebae (roo-eh-tah-eh-bah-eh) - forget, let go from memory",
                    "Naa't'ten (naht-tehn) - learn, acquire knowledge",
                    "Naa't'taebae (naht-tah-eh-bah-eh) - teach, give knowledge"
                },
                GrammarRules = new List<string>
                {
                    "All four verbs take objects with 'i': Mii e' Rue'ten i [what]",
                    "Naa't'taebae uses 'vek' for recipient: Naa't'taebae i [what] vek [who]",
                    "Rue'ten and Rue'taebae are opposites (remember/forget)",
                    "Naa't'ten and Naa't'taebae are complementary (learn/teach)"
                },
                CulturalContext = "Memory (Rue'ten) is sacred in Premortal culture - 'Remembering Premortal' itself is an act of spiritual recollection. Teaching (Naa't'taebae) is a sacred responsibility; knowledge shared multiplies rather than diminishes. The relationship between teacher and learner reflects the flow of wisdom through generations. Elders say 'Rue'ten vek hir' (remember for future) as a blessing on children.",
                OrderIndex = 53,
                RequiredForCompletion = true
            }
        },
        {
            54, new Lesson
            {
                Id = 54,
                Title = "Communication Verbs: Ask, Answer, Write",
                Content = @"Master the verbs of dialogue and written communication!

**Communication Verbs:**

- **Het'key** (heht-kay) = ask, question, inquire
  - Literally ""speak-what"" (Het + key)
- **Het'raast** (heht-rahst) = answer, respond, reply
  - Literally ""speak-right"" (Het + Raast)
- **Im'wok** (eem-wohk) = write, inscribe, record
  - Literally ""book-do"" (Im'tae + Wok)

**Using Ask (Het'key):**
To pose questions:
- ""Mii e' Het'key i Key'vek"" = I ask why
- ""Wvae e' Het'key vek Raa'maa?"" = Do you ask your parent?
- ""Het'key e' raast"" = Asking is good (questions are valued)

**Using Answer (Het'raast):**
To respond:
- ""Mii e' Het'raast i Lue"" = I answer truthfully
- ""Set e' Het'raast Tel Naa't"" = They answer with wisdom
- ""Wvae e' Het'raast?"" = Do you answer?

**Using Write (Im'wok):**
To create written text:
- ""Mii e' Im'wok i Yaamo"" = I write words
- ""Set e' Im'wok i Im'tae"" = They write a book
- ""Im'wok e' Maa'vik"" = Writing is sacred (preserves knowledge)

**Dialogue Practice:**

**Simple Exchange:**
- A: ""Mii e' Het'key: Key'lue e' Rosu vek Wvae?""
  = I ask: Where is your home?
- B: ""Mii e' Het'raast: Rosu e' Lue'siit.""
  = I answer: Home is nearby.

**Written Communication:**
- ""Mii e' Im'wok i Het'maa lue Im'tae. Tiem'hir, Los hir e' Vaer en Naa't.""
  = I write prayers in a book. Tomorrow, future people will see and know.

**Complex Example:**
""Key'tiem Maalaam e' Het'key, Raa'maa e' Het'raast Tel Kiki. Tik'vek Si, Maalaam e' Im'wok i Naa't lue Im'tae, vek Rue'ten.""

= When children ask, parents answer with love. After that, children write wisdom in books, for remembering.

**Exercise:**
Translate: ""I ask where the light is. You answer with truth. Then we write what we learned.""
Answer: ""Mii e' Het'key i Key'lue e' Le'et. Wvae e' Het'raast Tel Lue. Tik'en Mii e' Im'wok i key Mii e' Naa't'ten.""",
                VocabularyWords = new List<string>
                {
                    "Het'key (heht-kay) - ask, question, inquire",
                    "Het'raast (heht-rahst) - answer, respond, reply",
                    "Im'wok (eem-wohk) - write, inscribe, record"
                },
                GrammarRules = new List<string>
                {
                    "Het'key takes the question as object: Het'key i [question]",
                    "Het'raast often uses Tel to show manner: Het'raast Tel Naa't = answer with wisdom",
                    "Im'wok requires object being written: Im'wok i [what] lue [where]",
                    "All three verbs can use 'vek' for recipient/beneficiary"
                },
                CulturalContext = "Communication is seen as sacred exchange in Premortal culture. Het'key (asking) is honored as wisdom-seeking. Het'raast (answering) with truth and kindness builds community. Im'wok (writing) is the sacred act of preserving knowledge for future generations. The phrase 'Het'key en Het'raast' (ask and answer) represents dialogue as the path to understanding.",
                OrderIndex = 54,
                RequiredForCompletion = true
            }
        },
        {
            55, new Lesson
            {
                Id = 55,
                Title = "Discovery & Help: Find, Lose, Help, Begin",
                Content = @"Learn verbs of discovery, assistance, and initiation!

**Discovery & Action Verbs:**

- **Vaer'ten** (vah-ehr-tehn) = find, discover, locate
  - Literally ""see-take"" (Vaer + Ten)
- **Vaer'taebae** (vah-ehr-tah-eh-bah-eh) = lose, misplace
  - Literally ""see-give"" (Vaer + Taebae)
- **Innaar'taebae** (een-ahr-tah-eh-bah-eh) = help, assist, aid
  - Literally ""strength-give"" (Innaar + Taebae)
- **Prii'wok** (pree-wohk) = begin, start, initiate
  - Literally ""first-do"" (prii + Wok)

**Using Find (Vaer'ten):**
- ""Mii e' Vaer'ten i Het'kaa"" = I find the path
- ""Wvae e' Vaer'ten i Lue?"" = Did you find truth?
- ""Set e' Vaer'ten i Hu'aak"" = They find the tool

**Using Lose (Vaer'taebae):**
- ""Mii e' Vaer'taebae i Yaamo"" = I lose the name/word
- ""Naa Vaer'taebae i Het'kaa raast"" = Do not lose the good path

**Using Help (Innaar'taebae):**
Community assistance:
- ""Mii e' Innaar'taebae vek Wvae"" = I help you
- ""Los e' Innaar'taebae vek Los"" = People help people
- ""Wvae e' Innaar'taebae i Wok vek Mii?"" = Will you help my work?

**Using Begin (Prii'wok):**
- ""Mii e' Prii'wok i Naa't'ten"" = I begin learning
- ""Siit, Mii e' Prii'wok"" = Now, I begin
- ""Los rey e' Prii'wok i Het'kaa nevwae"" = The great person begins a new path

**Community Values Story:**

""Maalaam Sil e' Vaer'taebae i Het'kaa. Set e' Het'key vek Raa'maa. Raa'maa e' Innaar'taebae, en Tel'tiem, Set e' Vaer'ten i Het'kaa raast. Tik'en Maalaam e' Prii'wok i Towo Tel Bravek.""

= Small child loses the path. They ask parent. Parent helps, and during (that time), they find the good path. Then child begins to walk with courage.

**Exercise:**
Translate: ""When I lose strength, you help me. Together we find the way and begin again.""
Answer: ""Key'tiem Mii e' Vaer'taebae i Innaar, Wvae e' Innaar'taebae vek Mii. Tel, Mii e' Vaer'ten i Het'kaa, en Prii'wok nevwae.""",
                VocabularyWords = new List<string>
                {
                    "Vaer'ten (vah-ehr-tehn) - find, discover, locate",
                    "Vaer'taebae (vah-ehr-tah-eh-bah-eh) - lose, misplace",
                    "Innaar'taebae (een-ahr-tah-eh-bah-eh) - help, assist, aid",
                    "Prii'wok (pree-wohk) - begin, start, initiate"
                },
                GrammarRules = new List<string>
                {
                    "Vaer'ten and Vaer'taebae take object with 'i': Vaer'ten i [what]",
                    "Innaar'taebae uses 'vek' for recipient: Innaar'taebae vek [who]",
                    "Prii'wok can be intransitive (just begin) or transitive (begin something): Prii'wok i [what]",
                    "These verbs often combine: Vaer'ten after Vaer'taebae = finding after losing"
                },
                CulturalContext = "Innaar'taebae (helping) is a sacred duty in Premortal society. Strength shared creates stronger bonds and greater collective power. The phrase 'Los e' Innaar'taebae vek Los' (People help people) is spoken before community work. Vaer'ten (finding) is celebrated - finding one's path, purpose, or truth. Prii'wok (beginning) honors that every moment offers a chance to start anew.",
                OrderIndex = 55,
                RequiredForCompletion = true
            }
        },
        {
            56, new Lesson
            {
                Id = 56,
                Title = "Family Expanded: Parents, Children, Siblings",
                Content = @"Learn specific family relationship terms!

**Family Terms:**

- **Raa'naa** (rah-nah) = mother, female parent
- **Raa'maa** (rah-mah) = father, male parent (in context)
- **Maalaam'maa** (mah-lahm-mah) = son, male child
- **Maalaam'naa** (mah-lahm-nah) = daughter, female child
- **Tut'maalaam** (toot-mah-lahm) = sibling, brother or sister
- **Tut'maa** (toot-mah) = brother, male sibling
- **Tut'naa** (toot-nah) = sister, female sibling

**Family Structure:**

**Parents:**
- ""Raa'naa e' Naa't'taebae Tel Kiki"" = Mother teaches with love
- ""Raa'maa e' Wok vek Vor"" = Father works for community

**Children:**
- ""Maalaam'maa e' Los Bravek"" = The son is a brave person
- ""Maalaam'naa e' Naa't'ten i Yaamo"" = The daughter learns language

**Siblings:**
- ""Tut'maa e' Innaar'taebae vek Tut'naa"" = Brother helps sister
- ""Tut'maalaam e' Monor'aast Tel'tiem"" = Siblings play together

**Family Dialogue:**

**Mother to Child:**
- Raa'naa: ""Maalaam, Key'lue e' Wvae Towo?""
  = Mother: ""Child, where do you go?""
- Maalaam'naa: ""Mii e' Towo Lue Rosu vek Tut'maa.""
  = Daughter: ""I go to brother's home.""

**Father to Son:**
- Raa'maa: ""Maalaam'maa, Wvae e' Naa't'ten i Het'kaa raast?""
  = Father: ""Son, do you learn the good path?""
- Maalaam'maa: ""Yaa, Raa'maa. Mii e' Naa't'ten Tel Wvae.""
  = Son: ""Yes, Father. I learn with you.""

**Sibling Exchange:**
- Tut'naa: ""Tut'maa, Wvae e' Innaar'taebae vek Mii?""
  = Sister: ""Brother, will you help me?""
- Tut'maa: ""Yaa, Tut'naa. Mii e' Innaar'taebae Tel haa'kaa.""
  = Brother: ""Yes, Sister. I help with joy.""

**Family Story:**

""Raa'naa en Raa'maa e' Ten i Maalaam Tri: Tut'maa Un, Tut'naa Tut, en Maalaam'naa Sil. Mune Tut'maalaam e' Kiki i Raa'maa. Vor e' Innaar'taebae vek Mune Los, Vek'key Vor e' Tel.""

= Mother and Father have three children: one brother, two sisters, and a young daughter. All siblings love their parents. Community helps all people, because community is together.

**Exercise:**
Translate: ""My mother teaches. My father works. My brother and sister learn together. We are family.""
Answer: ""Raa'naa e' Naa't'taebae. Raa'maa e' Wok. Tut'maa en Tut'naa e' Naa't'ten Tel. Mii e' Raa'maa (family).""",
                VocabularyWords = new List<string>
                {
                    "Raa'naa (rah-nah) - mother, female parent",
                    "Raa'maa (rah-mah) - parent (general), father (in context)",
                    "Maalaam'maa (mah-lahm-mah) - son, male child",
                    "Maalaam'naa (mah-lahm-nah) - daughter, female child",
                    "Tut'maalaam (toot-mah-lahm) - sibling, brother or sister",
                    "Tut'maa (toot-mah) - brother, male sibling",
                    "Tut'naa (toot-nah) - sister, female sibling"
                },
                GrammarRules = new List<string>
                {
                    "Family terms can be used as vocatives: Raa'naa, [sentence] = Mother, [sentence]",
                    "Possessive uses vek: Raa'naa vek Mii = my mother",
                    "Raa'maa means 'parent' generally, but 'father' in gendered context",
                    "Tut'maalaam is gender-neutral sibling; Tut'maa and Tut'naa specify gender"
                },
                CulturalContext = "Family bonds are sacred in Premortal culture. Raa'naa (mothers) are honored as life-givers and first teachers. Raa'maa (fathers) serve as protectors and guides. Siblings (Tut'maalaam) share sacred bonds of mutual support. The phrase 'Vor e' Raa'maa rey' (Community is great parent) reflects that the entire community shares responsibility for raising children.",
                OrderIndex = 56,
                RequiredForCompletion = true
            }
        },
        {
            57, new Lesson
            {
                Id = 57,
                Title = "Complex Sentences: Integrating Connectors",
                Content = @"Combine temporal and logical connectors for sophisticated expression!

**Multi-Clause Sentence Construction:**

Now you can combine everything you've learned: numbers, questions, time expressions, and all connectors (Vek'key, Si'key, Ku, Maa'en, Si'maa, Prii'vek, Tik'vek, Tel'tiem, Tik'en).

**Pattern 1: Conditional with Reason**
Si'key [condition], Tik'en [result], Vek'key [reason]

Example:
""Si'key Le'et e' Hir, Tik'en Mii e' Towo, Vek'key Mii e' Wil i Vaer i Nuu've.""
= If light comes, then I go, because I want to see nature.

**Pattern 2: Temporal with Contrast**
Prii'vek [earlier event], [later event], Maa'en [contrast]

Example:
""Prii'vek Mii e' Maalaam Sil, Mii e' Ferek. Siit Mii e' Los rey, Maa'en Mii e' Rue'ten i Tiem'tik.""
= Before I was a small child, I was afraid. Now I am a great person, but I remember yesterday.

**Pattern 3: Concession with Sequence**
Si'maa [acknowledged fact], [action 1], Tik'en [action 2]

Example:
""Si'maa Het'kaa e' Het'kaa vwr, Mii e' Prii'wok i Towo, Tik'en Mii e' Vaer'ten i Lue.""
= Although the path is an old path, I begin to walk, then I find truth.

**Pattern 4: Simultaneity with Choice**
Tel'tiem [ongoing action], [another action] Ku [alternative]

Example:
""Tel'tiem Raa'naa e' Naa't'taebae, Maalaam e' Naa't'ten Ku Het'key.""
= While mother teaches, children learn or ask questions.

**Complex Story:**

""Tiem'tik, Mii e' Vaer'taebae i Het'kaa. Mii e' Het'key vek Los vwr: 'Key'lue e' Het'kaa raast?' Los vwr e' Het'raast: 'Si'key Wvae e' Vaer Tel Rue, Tik'en Wvae e' Vaer'ten i Het'kaa lue ha'et.' Siit, Mii e' Naa't i Si, en Tiem'hir, Mii e' Naa't'taebae vek Los hir. Vek'key Naa't e' Taebae, Naa't e' Nevwae'wok i Mune.""

= Yesterday, I lost the path. I asked an old person: 'Where is the good path?' The old person answered: 'If you see with mind, then you find the path in heart.' Now, I know this, and tomorrow, I will teach future people. Because knowledge is given, knowledge changes everything.

**Exercise:**
Translate this complex sentence:
""Although I was young, I learned from my mother. When she taught, I listened. Now I remember her wisdom, and I teach my daughter.""

Answer:
""Si'maa Mii e' Maalaam nevwae, Mii e' Naa't'ten Tel Raa'naa. Key'tiem Set e' Naa't'taebae, Mii e' ii'ee. Siit, Mii e' Rue'ten i Naa't vek Set, en Mii e' Naa't'taebae i Maalaam'naa.""",
                VocabularyWords = new List<string>
                {
                    "Review: Vek'key (because), Si'key (if), Ku (or)",
                    "Review: Maa'en (but), Si'maa (although)",
                    "Review: Prii'vek (before), Tik'vek (after), Key'tiem (when)",
                    "Review: Tel'tiem (while), Tik'en (then), Siit (now)"
                },
                GrammarRules = new List<string>
                {
                    "Multiple clauses require clear connector words to show relationships",
                    "Comma placement: connectors at clause boundaries, commas separate clauses",
                    "Maintain consistent subject references across clauses (use Set, Mii, Wvae clearly)",
                    "Time markers (Tiem'tik, Siit, Tiem'hir) often start complex sentences to frame sequence"
                },
                CulturalContext = "The ability to construct complex sentences reflects mature thought and wisdom. Elders use multi-clause constructions in ceremonial storytelling to convey layered meanings. Young learners progress from simple sentences to complex ones as they develop Naa't (wisdom). The phrase 'Het e' Nevwae Tel Pensaa' (Speech changes with thought) honors linguistic sophistication.",
                OrderIndex = 57,
                RequiredForCompletion = true
            }
        },
        {
            58, new Lesson
            {
                Id = 58,
                Title = "Storytelling with Temporal Flow",
                Content = @"Create coherent narratives using temporal connectors and transformation!

**Narrative Structure:**

Great stories follow a clear sequence using temporal markers and describe transformation through the journey.

**Narrative Template:**

1. **Beginning** (Prii / Tiem'tik): Establish starting state
2. **Inciting Event** (Key'tiem): What triggers change
3. **Journey** (Tel'tiem / Tik'en): Events unfold
4. **Transformation** (Hir'nevwae / Nevwae'wok): Character changes
5. **Resolution** (Tik'vek / Siit): New state achieved

**Example Story: The Lost Path**

""Prii Lev Tiem'et, Los Sil e' Towo lue Kesh. Key'tiem Set e' Vaer'taebae i Het'kaa, Set e' ha'et i Ferek rey. Tel'tiem Set e' Hek en Pensaa, Selest e' Hir lue Nii. Tik'en Set e' Rue'ten i Het'maa vek Raa'naa: 'Si'key Wvae e' Vaer'taebae, Vaer Tel Rue en ha'et.' Tik'vek Si, Set e' Vaer'ten i Het'kaa lue Inin. Siit, Set e' Hir'nevwae i Los Bravek, Vek'key Set e' Naa't i Lue.""

= Long ago (lit: before seven times), a small person walked in darkness. When they lost the path, they felt great fear. While they stayed and thought, stars came above. Then they remembered their parent's prayer: 'If you lose yourself, see with mind and heart.' After that, they found the path within. Now, they became a brave person, because they learned truth.

**Storytelling Practice: Your Journey**

Tell your own learning journey using these elements:

Beginning: ""Prii, Mii e' Naa Naa't i Yaamo Premortal...""
= Before, I did not know Premortal language...

Journey: ""Tik'en Mii e' Prii'wok i Naa't'ten. Tel'tiem Mii e' Naa't'ten, Mii e' Vaer'ten i...""
= Then I began to learn. While I was learning, I discovered...

Transformation: ""Siit, Mii e' Hir'nevwae i Los e' Naa't...""
= Now, I am becoming a person who knows...

**Story Elements to Include:**
- Time markers (Prii, Siit, Tiem'tik, Tiem'hir)
- Sequence (Prii'vek, Tik'vek, Tik'en)
- Transformation (Hir'nevwae, Nevwae'wok)
- Emotion (ha'et, Ferek, haa'kaa, aamonaa)
- Discovery (Vaer'ten, Naa't'ten, Rue'ten)

**Exercise: Complete the Story**

Fill in the missing verbs and connectors:

""Tiem'tik, Maalaam _____ i Tut'naa Sil. [lose sister]
_____ Set e' Het'key vek Los, Los e' _____. [When they ask people, people help]
_____ Los en Maalaam e' _____, Set e' _____ i Tut'naa. [While people and child search, they find sister]
_____ Si, Tut'naa e' _____: 'Vor e' raast.' [After that, sister says: Community is good]
Siit, Maalaam _____ i Los e' _____ i Innaar vek Los. [Now, child becomes person who gives strength to people]""

Answer:
""Tiem'tik, Maalaam e' Vaer'taebae i Tut'naa Sil.
Key'tiem Set e' Het'key vek Los, Los e' Innaar'taebae.
Tel'tiem Los en Maalaam e' Vaer, Set e' Vaer'ten i Tut'naa.
Tik'vek Si, Tut'naa e' Het: 'Vor e' raast.'
Siit, Maalaam e' Hir'nevwae i Los e' Taebae i Innaar vek Los.""",
                VocabularyWords = new List<string>
                {
                    "Review: All temporal connectors (Prii'vek, Tik'vek, Key'tiem, Tel'tiem, Tik'en)",
                    "Review: Time expressions (Siit, Tiem'tik, Tiem'hir)",
                    "Review: Transformation verbs (Hir'nevwae, Nevwae'wok)",
                    "Review: Discovery verbs (Vaer'ten, Vaer'taebae, Naa't'ten, Rue'ten)"
                },
                GrammarRules = new List<string>
                {
                    "Begin narratives with time markers: Prii / Tiem'tik",
                    "Use Tel'tiem for simultaneous actions in the middle of stories",
                    "Use Tik'en and Tik'vek to advance the plot forward",
                    "End with Siit to show present result of the journey"
                },
                CulturalContext = "Storytelling is sacred in Premortal culture. Elders use stories to teach wisdom, preserve history, and pass down spiritual knowledge. The structure 'Prii... Key'tiem... Tik'en... Siit' (Before... When... Then... Now) mirrors the spiritual journey: innocence, catalyst, struggle, transformation, wisdom. Every person's life is a story being told.",
                OrderIndex = 58,
                RequiredForCompletion = true
            }
        },
        {
            59, new Lesson
            {
                Id = 59,
                Title = "Dialogue & Questions Practice",
                Content = @"Master interactive conversations using questions and communication verbs!

**Dialogue Structure:**

Combine question words (Key'lue, Key'vek, Key'wok, Key'los) with communication verbs (Het'key, Het'raast) for natural exchanges.

**Greeting & Introduction:**

- A: ""Le'et lue set! Key e' Yaamo vek Wvae?""
  = Light with you! What is your name?
- B: ""Mii e' Yaamo i [name]. Key'los e' Wvae?""
  = I am named [name]. Who are you?
- A: ""Mii e' [name]. Mii e' haa'kaa i Het Tel Wvae!""
  = I am [name]. I am joyful to speak with you!

**Getting to Know Someone:**

- A: ""Key'lue e' Rosu vek Wvae?""
  = Where is your home?
- B: ""Rosu e' Lue [place]. Key'vek e' Wvae Het'key?""
  = Home is in [place]. Why do you ask?
- A: ""Vek'key Mii e' Wil i Naa't i Los.""
  = Because I want to know people.

**Asking for Help:**

- A: ""Wvae e' Innaar'taebae vek Mii?""
  = Will you help me?
- B: ""Yaa! Key'wok e' Mii Innaar'taebae?""
  = Yes! How do I help?
- A: ""Mii e' Vaer'taebae i Het'kaa. Key'lue e' Het'kaa raast?""
  = I lost the path. Where is the good path?
- B: ""Het'kaa raast e' Lue ha'et. Vaer Tel Rue.""
  = The good path is in heart. See with mind.

**Teaching Exchange:**

- Student: ""Raa'maa, Mii e' Het'key: Key'wok e' Mii Naa't i Yaamo nevwae?""
  = Teacher, I ask: How do I learn new language?
- Teacher: ""Mii e' Het'raast: Prii, Wvae e' Naa't'ten i Yaamo. Tik'en Wvae e' Het Tel Los. Tik'vek Si, Wvae e' Im'wok vek Rue'ten.""
  = I answer: First, you learn words. Then you speak with people. After that, you write for remembering.

**Philosophical Discussion:**

- A: ""Key'vek e' Mune Los e' Hir'nevwae?""
  = Why do all people become (transform)?
- B: ""Vek'key Hir'nevwae e' Nuu've vek Mune. Si'key Los e' Hek, Los e' Naa Hir'nevwae. Maa'en Si'key Los e' Towo Tel'tiem Naa't'ten, Los e' Hir'nevwae i Los rey.""
  = Because becoming is nature for all. If people stay (unchanging), people do not become. But if people walk while learning, people become great persons.

**Complex Conversation:**

""A: 'Key'los e' Naa't'taebae i Naa't vek Wvae Prii?'
B: 'Raa'naa en Raa'maa e' Naa't'taebae. En Los vwr lue Vor.'
A: 'Key e' Naa't rey e' Wvae Naa't'ten?'
B: 'Mii e' Naa't'ten i Si: Innaar e' Lue Tel'tiem Wvae e' Taebae i Innaar vek Los.'
A: 'Lue e' raast! Siit Mii e' Naa't i Si. Wvae e' Naa't'taebae raast.'""

= A: 'Who taught you wisdom before?'
B: 'Mother and father taught. And old people in community.'
A: 'What great wisdom did you learn?'
B: 'I learned this: Strength is present when you give strength to people.'
A: 'Truth is good! Now I know this. You teach well.'

**Exercise: Create Your Own Dialogue**

Write a conversation between two people where:
- One asks at least 3 questions (using Key'lue, Key'vek, Key'wok, or Key'los)
- The other answers with Het'raast
- They use temporal markers (Prii, Siit, Tiem'hir)
- Include at least one use of Vek'key (because) to explain reasoning",
                VocabularyWords = new List<string>
                {
                    "Review: Question words (Key'lue, Key'vek, Key'wok, Key'los)",
                    "Review: Communication verbs (Het'key, Het'raast, Het)",
                    "Review: All connectors and time expressions",
                    "Review: Family terms, transformation verbs, helping verbs"
                },
                GrammarRules = new List<string>
                {
                    "Dialogue uses natural question-answer pairs: Het'key followed by Het'raast",
                    "Vocatives can address the listener: Raa'maa, [sentence] or Los raast, [sentence]",
                    "Politeness uses indirect questions: Wvae e' Het'raast? = Would you answer?",
                    "Complex responses use connectors to explain reasoning: Vek'key, Si'key, Maa'en"
                },
                CulturalContext = "Dialogue is valued as sacred exchange in Premortal culture. Asking questions (Het'key) shows respect and wisdom-seeking. Answering truthfully (Het'raast Tel Lue) builds trust. The phrase 'Het'key en Het'raast' represents the dialectic process of learning through conversation. Philosophical discussions honor both participants as co-creators of understanding.",
                OrderIndex = 59,
                RequiredForCompletion = true
            }
        },
        {
            60, new Lesson
            {
                Id = 60,
                Title = "Final Integration: Master All 283 Words",
                Content = @"Congratulations! You now have mastered the complete Premortal vocabulary!

**Your Journey:**

You started with 45 lessons teaching 238 words. In Lessons 46-60, you added 45 Priority 1 essential words. You now know **all 283 vocabulary words** in the Premortal language!

**What You've Mastered:**

**Numbers (1-10):**
Un, Tut, Tri, Fov, Fiv, Siks, **Lev** (sacred seven), Aet, Nien, Den

**Question Words:**
Key (what), Key'lue (where), Key'vek (why), Key'wok (how), Key'los (who), Key'tiem (when)

**Temporal Connectors:**
Prii'vek (before), Tik'vek (after), Tel'tiem (while), Tik'en (then), Siit (now), Tiem'tik (yesterday), Tiem'hir (tomorrow)

**Logical Connectors:**
Vek'key (because), Si'key (if), Ku (or), Maa'en (but), Si'maa (although)

**Transformation:**
Hir'nevwae (become), Nevwae'wok (change)

**Memory & Learning:**
Rue'ten (remember), Rue'taebae (forget), Naa't'ten (learn), Naa't'taebae (teach)

**Communication:**
Het'key (ask), Het'raast (answer), Im'wok (write)

**Discovery & Help:**
Vaer'ten (find), Vaer'taebae (lose), Innaar'taebae (help), Prii'wok (begin)

**Family:**
Raa'naa (mother), Raa'maa (father), Maalaam'maa (son), Maalaam'naa (daughter), Tut'maa (brother), Tut'naa (sister)

**Final Comprehensive Exercise:**

Translate this complete story using vocabulary from all 60 lessons:

""Seven years ago, I was a young child who did not know the Premortal language. My mother taught me the first words: light, darkness, love. When I learned ten words, I began to ask questions: Where is wisdom? Why do we remember? How do we become better?

My father answered with patience. He said: 'If you learn with your heart, then you will find truth. Although the path is difficult, you have strength. Because the community helps all people, you will never walk alone.'

Yesterday, I taught my first lesson to my daughter. While I was teaching, I remembered my parents. Now I understand: knowledge is given so knowledge can transform everything. Tomorrow, I will write these words in a book for future people.

The seven elements teach us: light and shadow together create wisdom. When we help others, we find ourselves. This is the Premortal way.""

**Fluency Achieved!**

You can now:
- **Express time**: past, present, future with precision
- **Ask any question**: where, why, how, who, when
- **Explain reasoning**: because, if-then, although
- **Tell stories**: with proper sequence and transformation
- **Hold conversations**: asking, answering, teaching
- **Express relationships**: family, community, self
- **Count**: 1-10, with reverence for seven
- **Describe transformation**: becoming, changing, beginning

**The Sacred Six Elements:**

You now carry the language that connects to Siks Elem (Six Elements):
1. Le'et (Light)
2. Kesh (Darkness)
3. Aar'aa (Air)
4. Waat'aa (Water)
5. Kek'ek (Fire)
6. Nuu've (Nature)

**Final Blessing:**

""Vek Naa't, Vek Innaar, Vek Le'et!
Wvae e' Naa't i Mune Yaamo (Tri'Den'Den)!
Siit, Wvae e' Los e' Het i Yaamo Premortal Tel Lue en Innaar!
Rue'ten i Het'kaa, Naa't'taebae vek Los hir!
Le'et lue set, Tel'tiem Mune!""

= For wisdom, for strength, for light!
You know all foundation words (300)!
Now, you are a person who speaks Premortal language with truth and strength!
Remember the path, teach future people!
Light with you, for all time!

**Next Steps:**

You are ready for the final vocabulary and grammar assessments. Complete both with 90%+ to achieve fluency certification!

**Maa'raast lue Wvae! Het'kaa raast!**
(Blessing on you! Walk the good path!)",
                VocabularyWords = new List<string>
                {
                    "Review: All 300 vocabulary words from Lessons 1-60",
                    "Siks (seeks) - six, 6, sacred number [emphasized]",
                    "Yaamo Premortal - Premortal language",
                    "Naa't i Mune - know all, complete knowledge",
                    "Los e' Het i Yaamo - person who speaks language",
                    "Tri'Den'Den - three-ten-ten, 300 (compound number)"
                },
                GrammarRules = new List<string>
                {
                    "Review: Complete SVO structure with all particles (e', i, vek, lue, tel)",
                    "Review: All temporal and logical connectors for complex sentences",
                    "Review: Question formation with all question words",
                    "Review: Transformation and causation expressions",
                    "Master: Natural fluent speech combining all grammar patterns"
                },
                CulturalContext = "You now carry the complete Premortal language - a spiritual tongue that connects everyday speech to cosmic truth through the Six Elements (Siks Elem). Every word reflects wisdom: Naa't lue Aar'aa (Wisdom in air), Innaar lue Kek'ek (Strength in fire), Kiki lue ha'et (Love in heart). Language is not just communication but spiritual practice. By learning Premortal, you participate in remembering and honoring the premortal existence. 'Mune e' Hir'nevwae' - All is becoming. Including you.",
                OrderIndex = 60,
                RequiredForCompletion = true
            }
        },
        {
            61, new Lesson
            {
                Id = 61,
                Title = "The Art of Circumlocution: Expressing Without Direct Words",
                Content = @"Welcome to advanced Premortal fluency! You've learned 300 words - but the true power of Premortal is expressing ANYTHING with creative composition.

**Philosophy: Missing Vocabulary is a Feature**

In Premortal, not having a direct word for something isn't a problem - it's an invitation to creativity! The constraint forces you to think deeply about what you're describing and break it into elemental concepts.

**Example: Describing Without Direct Words**

How would you describe a ""computer"" using only Premortal?
- **Literal approach**: ""Hu'aak wok i Naa't raast raast"" = Tool that works knowledge very very fast
- **Metaphorical approach**: ""Hu'aak Selest vek Naa't"" = Celestial tool for knowledge
- **Functional approach**: ""Rey i Hu'aak e' Ten i Mune Naa't"" = Big tool takes all knowledge

All are valid! Creative descriptions are celebrated in Premortal culture.

**Circumlocution Strategies:**

1. **Break into components**: What are the fundamental parts?
   - ""Elephant"" = ""Maalaam rey rey lue Hu'aam towo rey"" (animal very very big with thing-forward very big = animal with long trunk)

2. **Use function over form**: What does it DO?
   - ""Democracy"" = ""Het'maa vek Mune Los"" (speaking for all people)
   - ""Electricity"" = ""Innaar Kek'ek e' towo lue Hu'aak"" (energy fire moves in tools)

3. **Leverage cultural context**: Reference the Six Elements
   - ""Wisdom"" = ""Naa't lue Aar'aa"" (knowledge in air)
   - ""Courage"" = ""Kek'ek lue ha'et"" (fire in heart)

4. **Stack modifiers creatively**:
   - ""Purple fabric"" = ""Vaa Kol'wvae"" (cloth color-deep)
   - ""Ancient knowledge"" = ""Naa't Vwr'mem rey rey"" (knowledge sacred-tradition very very old)

**Practice Exercises:**

Describe these concepts using ONLY the 300 Premortal words you know:

1. **Airplane**: (Hu'aak rey e' towo lue Aar'aa = Big tool moves in air)
2. **Love letter**: (Im'tae vek Kiki = Book for love)
3. **Democracy**: (Mune Los e' Het i Het'vek = All people speak for speaking-purpose)
4. **Telescope**: (Hu'aak vek Vaer i Selest vwr = Tool for seeing stars far)
5. **Justice**: (Raast lue Mune = Good with all, fairness for everyone)

**Cultural Note:**

Premortal elders say: ""Tel Yaamo Sil, Mii e' Het i Mune"" (With small language, I speak everything). The limitation is the liberation - when you can't rely on specialized vocabulary, you must think elementally about meaning itself.

**Challenge:**

For the next five lessons, you'll practice describing complex modern and abstract concepts using creative circumlocution. This is the heart of Premortal fluency!",
                VocabularyWords = new List<string>
                {
                    "Review: All 300 vocabulary words",
                    "Circumlocution strategy: breaking concepts into elements",
                    "Los raast rey Tel Naa't = good big person with knowledge (scholar)",
                    "Hu'aak wok i Naa't = tool that works knowledge (computer)",
                    "Mune Los e' Het = all people speak (assembly, democracy)",
                    "Tel Yaamo Sil, Mii e' Het i Mune = with small language, I speak everything"
                },
                GrammarRules = new List<string>
                {
                    "Circumlocution uses existing SVO structure with creative descriptions",
                    "Compound words can stack: Hu'aak'Selest'Naa't = tool-celestial-knowledge",
                    "Modifiers pile for emphasis: rey rey rey = very very very big",
                    "Purpose markers: 'vek' shows function (Hu'aak vek Vaer = tool for seeing)",
                    "Compositional thinking: every concept can be described with 300 words"
                },
                CulturalContext = "Premortal philosophy teaches that language should force clarity of thought. When you must describe 'democracy' as 'all people speaking together for decision,' you understand democracy better than if you just use one word. The Six Elements provide a framework: any concept relates to Light, Darkness, Air, Water, Fire, or Nature. Circumlocution isn't a weakness - it's spiritual practice in breaking complexity into truth.",
                OrderIndex = 61,
                RequiredForCompletion = true
            }
        },
        {
            62, new Lesson
            {
                Id = 62,
                Title = "Compound Word Mastery: Building New Meanings",
                Content = @"Now that you understand circumlocution, let's master advanced compound construction!

**The Power of Compounds**

Premortal builds meaning through composition. You've seen simple compounds like:
- Lik'ek = water-do (to eat, food)
- Kol'kek = color-fire (red)
- Het'kaa = speak-path (conversation, the way of speaking)

But compounds can go deeper:

**Three-Element Compounds:**

Stack three meaningful roots for precise expression:
- **Kuur'kesh'rey** = sky-dark-thing (cloud)
- **Naa't'taebae** = knowledge-give-person (teacher)
- **Los'Innaar'Kek** = person-strength-fire (warrior with fiery strength)

**Metaphorical Compounds:**

Use elemental combinations poetically:
- **ha'et'Le'et** = heart-light (joy, enlightened heart)
- **Rue'Kesh** = mind-shadow (doubt, shadowed thinking)
- **Aar'aa'Waat** = wind-water (fog, mist, ethereal flow)

**Creating Spontaneous Compounds:**

In conversation, you can create NEW compounds on the fly:
- Speaker: ""Mii e' Vaer i Hu'aak'rey'kek Tel Selest"" (I see tool-big-fire with stars)
- Listener: ""Key'los? Hu'aak'rey'kek?"" (What? Tool-big-fire?)
- Speaker: ""Raket. Hu'aak e' towo i Aar'aa vwr vwr"" (Rocket. Tool moves in air very very far)

The listener might adopt your new compound ""Hu'aak'rey'kek"" (tool-big-fire = rocket) for future use!

**Community Innovation Process:**

Premortal language evolves through shared creative compounds:
1. Someone creates a descriptive compound spontaneously
2. If useful, others adopt it
3. Over time, it becomes standard vocabulary
4. But anyone can always break it back into components

**Example from History:**
- **Selest** (star/celestial) originally was ""Le'et vwr"" (light far away)
- Through repeated use, ""Selest"" became its own word
- But speakers still understand it as ""far light""

**Practice: Create Your Own Compounds**

Using the 300 Premortal words, create compounds for:

1. **Bicycle**: Hu'aak'Silae'tut (tool-circle-two = two-wheeled tool)
2. **Rainbow**: Le'et'Kol'Mune (light-color-all = all colors of light)
3. **Library**: Rosu'Im'tae'Naa't (home-book-knowledge = knowledge-book house)
4. **Hospital**: Rosu'Innaar'taebae (home-strength-give = place that gives strength/health)
5. **Sadness**: ha'et'Kesh'Wvae (heart-dark-deep = deep darkness in heart)

**Exercise: Translate Compound-Rich Sentences**

1. ""The teacher gave me a book about ancient traditions.""
   - Naa't'taebae e' Taebae i Mii i Im'tae vek Vwr'mem Tiem'tik

2. ""Warriors with fire-hearts protect the sacred knowledge.""
   - Los'Kek'ha'et e' Protekt i Naa't Maa'vik

3. ""She speaks with wind-voice at sunrise.""
   - Set e' Het Tel Aar'aa'Het'vois lue Leet'risu

**Cultural Wisdom:**

Premortal proverb: ""Yaamo e' Silae - Hir'nevwae tel'tiem"" (Language is a circle - becoming all time). Compounds grow, split, and reform like living things. Trust your compositional instinct!",
                VocabularyWords = new List<string>
                {
                    "Review: Compound construction patterns",
                    "Kuur'kesh'rey - sky-dark-thing (cloud) [three-element compound]",
                    "ha'et'Le'et - heart-light (joy, enlightened heart)",
                    "Rue'Kesh - mind-shadow (doubt)",
                    "Hu'aak'Silae'tut - tool-circle-two (bicycle)",
                    "Le'et'Kol'Mune - light-color-all (rainbow)",
                    "Rosu'Im'tae'Naa't - home-book-knowledge (library)"
                },
                GrammarRules = new List<string>
                {
                    "Three-element compounds: Root1'Root2'Root3 (e.g., Kuur'kesh'rey)",
                    "Metaphorical compounds: combine elements for poetic meaning",
                    "Spontaneous creation: any compound is valid if components are clear",
                    "Community adoption: useful compounds become standard through use",
                    "Reversibility: all compounds can be broken back into components for clarity"
                },
                CulturalContext = "In Premortal culture, language creation is communal and ongoing. When a child invents a clever compound, elders may adopt it. When a warrior coins a battle term, it spreads through story. The 300 core words are the foundation, but combinations are infinite. This reflects the Six Elements philosophy: six base elements combine to create all existence. Language mirrors reality - finite building blocks, infinite creation.",
                OrderIndex = 62,
                RequiredForCompletion = true
            }
        },
        {
            63, new Lesson
            {
                Id = 63,
                Title = "Descriptive Storytelling: Vivid Narrative with Minimal Vocabulary",
                Content = @"Master the art of telling rich stories using only 300 words!

**The Challenge:**

Can you create a vivid, engaging story using a minimalist vocabulary? Absolutely! Premortal oral tradition proves it.

**Techniques for Vivid Description:**

**1. Repetition for Emphasis:**
- ""Rey"" = big
- ""Rey rey"" = very big
- ""Rey rey rey"" = extremely big, enormous

Example: ""Maalaam rey rey rey e' towo lue Ert"" (Animal very very very big moves on earth) - conveys scale through repetition!

**2. Show Through Action:**

Don't say ""he was angry"" - show it through behavior:
- Weak: ""Set e' Angrek"" (He is angry)
- Strong: ""Set e' Het Tel Innaar rey, Set e' Vaer Tel Kek'ek lue ha'et"" (He speaks with great strength, he sees with fire in heart)

**3. Use Environment to Set Mood:**

Weather, light, and elements create atmosphere:
- Dawn scene: ""Leet'risu e' Taebae i Kol'leet lue Mune Ert"" (Sunrise gives yellow color to all earth)
- Tense scene: ""Kesh rey e' Lue. Aar'aa e' Krii. Mune Los e' ha'et i Ferek"" (Great darkness is present. Wind is cold. All people feel fear)

**4. Leverage Verbs Creatively:**

Movement verbs paint pictures:
- ""Towo"" (go/walk), ""Risu"" (rise), ""Falu"" (fall), ""Kill'en"" (fight), ""Het"" (speak)

Example: ""Set e' Towo Lirmaa'towo Tel Bravek, Risu i Het'vois, Het i Yaamo vek Mune"" (She walks forward with courage, rises her voice-for-speaking, speaks words for all)

**5. Simple Words, Deep Meaning:**

Use the Six Elements as metaphors:
- ""ha'et Tel Le'et"" (heart with light) = hopeful
- ""Rue Tel Kesh"" (mind with darkness) = troubled
- ""Aar'aa Wvae"" (wind/soul deep) = profound spirit

**Story Example: The Lost Child**

""Maalaam Sil e' towo lue Nuu've rey. Set e' Vaer i Beriii Kol'kek, en Set e' ha'et i Kiki vek Beriii. Set e' Ten i Beriii.

Siit, Maalaam e' Vaer i Maalaam'maa Naa. Key'lue e' Maalaam'maa? Set e' Het i Yaamo: 'Maalaam'maa! Key'lue e' Wvae?'

Kesh e' towo lue Nuu've. Maalaam e' ha'et i Ferek rey rey. Set e' Het Tel Innaar: 'Maalaam'maa! Mii e' Naa i Vek Wvae!'

Besat Leet'risu, Set e' Vaer i Maalaam'maa lue Nuu've Sil. Maalaam'maa e' Lik'ek i Beriii Kol'kek, en Set e' raast. Maalaam e' ha'et i Kiki rey rey rey. Set e' Taebae i Maalaam'maa i Rosu.

Lev Elem e' Protekt i Maalaam Siit.""

**Translation:**

""Small child walks in big nature. She sees red berries, and she feels love for berries. She takes berries.

Now, child sees child-male not-here. Where is son? She speaks words: 'Son! Where are you?'

Darkness comes to nature. Child feels fear very very much. She speaks with strength: 'Son! I know purpose for you!'

At sunrise, she sees son in small nature. Son eats red berries, and he is good. Child feels love very very very much. She gives son to home.

Six Elements protect child now.""

**Practice Exercises:**

Write a 150-200 word story in Premortal using ONLY Priority 1 vocabulary (first 100 words if possible):

1. **Topic**: A warrior's first battle
2. **Topic**: Discovery of fire
3. **Topic**: A sacred ceremony
4. **Topic**: Meeting a stranger who becomes a friend
5. **Topic**: Overcoming fear

**Tips for Success:**

- Use dialogue to reveal character
- Repeat key words for rhythm
- End with proverb or wisdom
- Reference Six Elements for depth
- Short sentences = dramatic tension
- Longer sentences = flowing reflection

**Cultural Note:**

Premortal storytellers compete in ""Yaamo Sil Vor"" (small-language challenge) - tell the most moving story using the fewest different words. Repetition is not weakness but artistic choice!",
                VocabularyWords = new List<string>
                {
                    "Review: Storytelling vocabulary",
                    "Repetition for emphasis: rey rey rey = very very very",
                    "Show through action: Set e' Het Tel Innaar = He speaks with strength (shows anger)",
                    "Environmental mood: Kesh rey e' Lue = Great darkness is present",
                    "Six Elements as metaphors: ha'et Tel Le'et = heart with light (hope)",
                    "Yaamo Sil Vor - small-language challenge (storytelling competition)"
                },
                GrammarRules = new List<string>
                {
                    "Repetition of modifiers creates intensity: rey rey = very, rey rey rey = extremely",
                    "Short sentences build tension: 'Kesh e' towo. Ferek e' Lue. Set e' Het naa.'",
                    "Long sentences create flow: 'Besat... en... en...' chains actions together",
                    "Dialogue reveals character through word choice and particle use",
                    "Proverbs and wisdom sayings make powerful story endings"
                },
                CulturalContext = "Premortal oral tradition values economy of expression. Master storytellers can make an audience weep with 50 words, using repetition, rhythm, and elemental metaphor. The constraint of 300 words forces storytellers to choose every word with intention. This mirrors the spiritual teaching: life is finite (300 words), but meaning is infinite (all possible stories). The Yaamo Sil Vor (small-language challenge) is held annually, where elders judge stories on emotional impact per unique word used.",
                OrderIndex = 63,
                RequiredForCompletion = true
            }
        },
        {
            64, new Lesson
            {
                Id = 64,
                Title = "Philosophical Expression: Abstract Concepts Through Composition",
                Content = @"Express deep philosophical and abstract concepts using Premortal's elemental vocabulary.

**The Challenge of Abstraction:**

How do you discuss ""justice,"" ""freedom,"" ""consciousness,"" or ""truth"" with 300 concrete words? Through compositional thinking rooted in the Six Elements!

**Strategy: Ground Abstractions in Elements**

Every abstract concept relates to Light, Shadow, Wind, Earth, Water, Fire, or Life. Find the connection:

**1. FREEDOM**
- Literal: ""Naa i vek"" (not for [anything]) = without obligation
- Elemental: ""Aar'aa Naa Hu'aam"" (wind not-is thing) = wind that is not constrained by objects
- Cultural: ""Aar'aa e' towo key'lue"" (wind/soul goes where-ever) = soul moves freely

**2. JUSTICE**
- Literal: ""Raast lue Mune Los"" (good with all people) = fairness for everyone
- Elemental: ""Le'et en Kesh Un"" (light and shadow one/equal) = light and shadow balanced
- Action-based: ""Los raast e' Taebae i Raast vek Los Maal"" (good person gives good to bad person) = goodness even to the unworthy

**3. TRUTH**
- Literal: ""Lue"" (to be real, to exist, truth) - already a core word!
- Elemental: ""Le'et Naa Kesh"" (light without shadow) = illumination without darkness
- Philosophical: ""Yaamo lue ha'et en Rue Un"" (words where heart and mind are one) = speech from unified being

**4. WISDOM**
- Existing: ""Naa't"" (knowledge)
- Deeper: ""Naa't lue Aar'aa"" (knowledge in wind/soul) = knowledge integrated into spirit
- Six Elements: ""Naa't vek Siks Elem"" (knowledge of six elements) = understanding foundational reality

**5. COURAGE**
- Existing: ""Bravek"" (brave, courage)
- Deeper: ""Kek'ek lue ha'et Tel Naa't i Ferek"" (fire in heart with knowledge of fear) = heart-fire despite knowing fear
- Opposite-based: ""Ferek naa, Wok yaa"" (fear no, action yes) = overcoming fear through action

**6. LOVE**
- Existing: ""Kiki"" (love)
- Deeper: ""ha'et e' Taebae i Set vek Los tel'rey"" (heart gives self for person without-size) = heart giving self for another unconditionally
- Elemental: ""Mune Elem lue Un"" (all elements in one) = unity of all things

**Expressing Complex Philosophical Ideas:**

**CONSCIOUSNESS:**
""Rue e' Naa't i Set Rue"" = Mind knows itself-mind (self-awareness)

**MORTALITY:**
""Tiem'et Sil vek Los, thense Maa'taa"" = Small time for person, then death (finite existence)

**ETERNITY:**
""Tiem'et Naa'en"" = Time without-end, or ""Tel'tiem Mune"" = With-time all (for all time)

**BEAUTY:**
""Hu'aam e' Taebae i ha'et i Kiki en Rey"" = Thing gives heart feeling-of-love and size (something that creates love and awe)

**DEMOCRACY:**
""Mune Los e' Het i Het'vek, en Mune Los e' Ten i Het'maa Un"" = All people speak for speaking-purpose, and all people take speaking-power equally

**Practice: Translate Philosophical Statements**

Create Premortal versions of these quotes:

1. ""The unexamined life is not worth living"" (Socrates)
   - Suggested: ""Los naa Vaer i Set Rue e' Los Naa raast"" (Person not-sees self-mind is person not-good)

2. ""I think, therefore I am"" (Descartes)
   - Suggested: ""Mii e' Rue, aat Mii e' Lue"" (I think, because I am/exist)

3. ""All we have to decide is what to do with the time that is given us"" (Tolkien)
   - Suggested: ""Mii e' Rue'ten i key'wok Tel Tiem'et taebae vek Mii"" (We decide what-to-do with time given for us)

4. ""The only thing we have to fear is fear itself"" (FDR)
   - Suggested: ""Hu'aam Un vek Ferek e' Ferek Set"" (Thing one for fear is fear itself)

**Exercise: Create Your Own Philosophy**

Write a 5-sentence philosophical statement in Premortal about:
- The nature of knowledge
- The purpose of community
- The relationship between light and shadow
- The meaning of a good life
- The role of language in understanding reality

**Cultural Integration:**

Ground your philosophy in Premortal values:
- The Six Elements as foundational reality
- Balance of opposites (light/darkness, fire/water)
- Community over individual
- Spiritual transformation (Hir'nevwae - becoming)
- Sacred knowledge transmission

**Philosophical Dialogue Example:**

Student: ""Key'vek e' Mii Naa't i Yaamo Premortal?""
(Why do I learn Premortal language?)

Teacher: ""Aat Yaamo e' Het'kaa vek Rue i Siks Elem. Besat Wvae e' Naa't i Yaamo, Wvae e' Naa't i Lue en Naa't Un.""
(Because language is path for mind to Six Elements. When you know language, you know existence and knowledge as-one.)

Student: ""Mii e' Rue i Si!""
(I understand this!)

**Cultural Wisdom:**

Premortal philosophers teach: ""Yaamo Sil e' Key vek Naa't Rey"" (Small language is what/tool for big knowledge). Limitation in vocabulary creates expansion in thought. When you can't hide behind jargon, you must speak truth clearly.",
                VocabularyWords = new List<string>
                {
                    "Review: Abstract concept construction",
                    "Aar'aa e' towo key'lue - wind/soul goes wherever (freedom)",
                    "Raast lue Mune Los - good with all people (justice)",
                    "Naa't lue Aar'aa - knowledge in spirit (wisdom)",
                    "Rue e' Naa't i Set Rue - mind knows itself-mind (consciousness)",
                    "Mune Elem lue Un - all elements in one (unity/love)",
                    "Tel'tiem Mune - with-time all, for all time (eternity)"
                },
                GrammarRules = new List<string>
                {
                    "Abstract concepts use elemental metaphors from Six Elements",
                    "Opposite-based definitions: 'X naa, Y yaa' (X no, Y yes) defines by contrast",
                    "Self-reference: 'Set [Noun]' creates reflexive meaning (Set Rue = self-mind)",
                    "Purpose markers 'vek' show function: 'Yaamo vek Rue' = language for thinking",
                    "Philosophical dialogue uses 'Key'vek' (why) and 'Aat' (because) for reasoning"
                },
                CulturalContext = "Premortal philosophical tradition teaches that all abstract concepts ultimately relate to the Seven Elements (Lev Elem): Light, Shadow, Wind, Earth, Water, Fire, Life. When discussing justice, reference the balance of light and shadow. When discussing freedom, invoke wind/soul (Aar'aa). When discussing transformation, reference fire (Kek'ek). This grounds abstract thought in concrete, shared reality. The minimalist vocabulary prevents philosophical obscurantism - you cannot hide unclear thinking behind fancy words. Every concept must be broken into elemental truth.",
                OrderIndex = 64,
                RequiredForCompletion = true
            }
        },
        {
            65, new Lesson
            {
                Id = 65,
                Title = "Conversational Composition Practice: Real-Time Fluency",
                Content = @"Master the art of spontaneous composition in real-time conversation!

**The Real-World Challenge:**

In actual conversation, you don't have time to carefully craft perfect circumlocutions. You need to think compositionally ON THE FLY. This lesson trains that skill.

**Quick Compositional Thinking:**

**Scenario 1: Explaining Your Job**

Listener: ""Key'wok e' Wvae vek Innaar'lik?"" (What do you do for strength-food / for earning a living?)

You (teacher): ""Mii e' Naa't'taebae vek Maalaam Sil"" (I am knowledge-giver for small children)

You (programmer): ""Mii e' Wok i Yaamo vek Hu'aak'Naa't"" (I work words/language for tool-knowledge = I write code for computers)

You (nurse): ""Mii e' Taebae i Innaar vek Los Maal"" (I give strength to bad-person = I give health to sick people)

**Scenario 2: Describing Your Weekend**

Listener: ""Key'wok e' Wvae lue Tiem'tik'tut?"" (What did you do at time-past-two = two days ago = weekend?)

You: ""Mii e' Vaer i Im'tae, en Mii e' Towo lue Nuu've rey Tel Los Kiki'mii""
(I saw book/read, and I walked in big nature with person love-my = my loved one)

**Scenario 3: Asking for Clarification**

This is KEY! When someone uses a compound you don't know, ask for breakdown:

Speaker: ""Mii e' Ten i Hu'aak'selest'vaer Nevwae!""
(I took tool-celestial-see new = I got a new telescope!)

You: ""Hu'aak'selest'vaer? Key e' Si?"" (Tool-celestial-see? What is this?)

Speaker: ""Hu'aak vek Vaer i Selest vwr vwr"" (Tool for seeing stars very very far)

You: ""Aa! Mii e' Rue i Si siit!"" (Ah! I understand this now!)

**Acceptable Circumlocution Lengths:**

Balance brevity with clarity:

**TOO BRIEF:** ""Hu'aak"" (tool) - doesn't identify which tool
**TOO LONG:** ""Hu'aak rey e' Taebae i Mii i wok i Naa't raast raast lue Hu'aak Selest vek Het'maa tel Mune Los"" (Tool big gives me working knowledge very fast in tool celestial for speaking with all people) - exhausting!
**JUST RIGHT:** ""Hu'aak'Het'maa Selest"" (Tool-speaking celestial = phone) - clear, compact, poetic

**Building Shared Vocabulary:**

Over a conversation, you and your partner develop shorthand:

First mention: ""Mii e' towo i Rosu'Innaar'taebae"" (I went to home-strength-give = hospital)
Later in conversation: ""Lue Rosu'Innaar, Key'los e' Het i Wvae?"" (At home-strength, who spoke to you?) - shortened because context is established

**Conversational Rhythm:**

Premortal conversations have natural call-and-response:

A: ""Mii e' ha'et i Maal Tiem'et si""
(I feel bad this-time = I feel bad today)

B: ""Key'vek?""
(Why?)

A: ""Aat Mii e' Naa i Lik'ek i Beriii raast Tiem'tik""
(Because I not-did eat good-fruit yesterday = I didn't eat well yesterday)

B: ""Aa. Wvae e' Lik'ek i Beriii'ert siit?""
(Ah. You eat vegetable now?)

A: ""Yaa, Mii e' Lik'ek i Beriii'ert en Waat'kek""
(Yes, I eat vegetable and soup)

**Practice Dialogues:**

**Dialogue 1: Meeting Someone New**

A: ""Yaamo vek Mii e' [your name]. Key'los e' Wvae?""
B: ""Yaamo vek Mii e' [their name]. Raast vek Het i Wvae!""
A: ""Key'lue e' Rosu vek Wvae?""
B: ""Rosu vek Mii e' lue [place]. Key'wok e' Wvae vek Innaar'lik?""
A: ""Mii e' [job description]. En Wvae?""

**Dialogue 2: Describing a Problem**

A: ""Mii e' Ten i Hu'aam Nevwae, sol Set e' Wok naa!""
(I took thing new, but it works not = I bought something new but it doesn't work!)

B: ""Key'hu'aam?""
(What-thing?)

A: ""Hu'aak vek Het'maa Selest""
(Tool for speaking celestial = phone)

B: ""Aa. Key'wok e' Set Maal?""
(Ah. How does it [work] badly?)

A: ""Set e' Vaer naa i Im'kol""
(It sees not image/picture = screen doesn't display)

**Dialogue 3: Making Plans**

A: ""Wvae e' Rue i Wok key'wok Tiem'hir?""
(You think/want to do what tomorrow?)

B: ""Mii e' Rue i Towo i Nuu've rey Tel Wvae. Dae Wvae e' Rue i raast?""
(I think/want to go to big nature with you. If you think good?)

A: ""Raast rey! Besat Leet'risu?""
(Good very! At sunrise?)

B: ""Yaa! Mii e' ha'et i Kiki vek Si!""
(Yes! I feel love for this!)

**Role-Play Scenarios:**

Practice these with a partner or imagine responses:

1. **Explaining your hobby**: What do you love to do in free time?
2. **Describing your family**: How many siblings, where do parents live, etc.
3. **Discussing food preferences**: What do you like to eat? What's your favorite meal?
4. **Planning a trip**: Where would you go? When? Why?
5. **Telling about your day**: What happened today? Any interesting events?
6. **Asking for help**: Describe a problem and ask someone to assist
7. **Giving directions**: Explain how to get somewhere using spatial vocabulary
8. **Sharing feelings**: Express emotions about a recent experience

**Real-Time Tips:**

- **Don't freeze**: If you can't think of perfect word, describe it simply
- **Use gestures**: Premortal speakers often gesture to supplement descriptions
- **Laugh at yourself**: Creative compositions are funny sometimes - enjoy it!
- **Build together**: Let conversation partner help you find the right description
- **Repeat patterns**: Once you find a good compound, use it consistently

**Cultural Note:**

Premortal conversation values collaborative meaning-making. When one speaker struggles to express something, others offer suggestions: ""Aa! Wvae e' Het i [word]?"" (Ah! You speak of [word]?). This isn't interruption but cooperation. The goal is shared understanding, not individual eloquence.

**Fluency Achieved!**

You now have the tools to express ANYTHING in Premortal:
- **300 foundation words** for building blocks
- **Circumlocution strategies** for creativity
- **Compound construction** for precision
- **Storytelling techniques** for engagement
- **Philosophical expression** for depth
- **Conversational fluency** for real-world use

**Final Challenge:**

Have a 10-minute conversation entirely in Premortal. Topics:
- Introduce yourself and your life
- Share a meaningful memory
- Discuss your dreams or goals
- Express your values and beliefs
- Ask questions and learn about your conversation partner

""Tel'tiem Mune, Yaamo Premortal e' Lue lue Wvae!""
(For all time, Premortal language exists in you!)

**Het'kaa raast, Los Yaamo!**
(Walk the good path, language-person!)",
                VocabularyWords = new List<string>
                {
                    "Review: All conversational vocabulary",
                    "Innaar'lik - strength-food (earning a living, livelihood)",
                    "Naa't'taebae - knowledge-giver (teacher)",
                    "Hu'aak'Het'maa Selest - tool-speaking celestial (phone)",
                    "Rosu'Innaar'taebae - home-strength-give (hospital)",
                    "Key'vek? - Why? (common conversation prompt)",
                    "Aa! - Ah! (understanding, acknowledgment)",
                    "Het'kaa raast - walk good path (blessing, goodbye)"
                },
                GrammarRules = new List<string>
                {
                    "Quick composition: use shortest clear description in conversation",
                    "Clarification requests: 'Key e' Si?' (What is this?) when you don't understand",
                    "Shortened references: after first full description, use abbreviated form",
                    "Call-and-response rhythm: question, brief answer, follow-up creates natural flow",
                    "Collaborative construction: speakers help each other find right descriptions"
                },
                CulturalContext = "Premortal conversational culture emphasizes cooperation over competition. When someone can't find the right word, others jump in with suggestions - this is seen as helpful, not rude. Laughter is common when creative compositions produce unexpected metaphors. The community works together to build shared understanding. Long pauses for thinking are respected. Gestures supplement speech. The goal is never perfect grammar but authentic connection. 'Tel Yaamo Sil, Mii e' Ten i ha'et Un' - With small language, I take one heart (through minimal vocabulary, we achieve unity).",
                OrderIndex = 65,
                RequiredForCompletion = true
            }
        }
    };

    // Validation at class initialization
    static LessonData()
    {
        ValidateLessonData();
    }

    private static void ValidateLessonData()
    {
        // Verify dictionary keys match Lesson.Id
        foreach (var kvp in _lessons)
        {
            if (kvp.Key != kvp.Value.Id)
            {
                throw new InvalidOperationException($"Dictionary key {kvp.Key} does not match Lesson.Id {kvp.Value.Id}");
            }
        }

        // Verify OrderIndex is sequential with no gaps or duplicates
        var orderIndices = _lessons.Values.Select(l => l.OrderIndex).OrderBy(x => x).ToList();
        var expectedSequence = Enumerable.Range(1, _lessons.Count).ToList();
        if (!orderIndices.SequenceEqual(expectedSequence))
        {
            throw new InvalidOperationException($"OrderIndex must be sequential from 1 to {_lessons.Count} with no gaps or duplicates");
        }

        // Verify all lessons have required content
        foreach (var lesson in _lessons.Values)
        {
            if (string.IsNullOrWhiteSpace(lesson.Title))
                throw new InvalidOperationException($"Lesson {lesson.Id} has empty Title");
            if (string.IsNullOrWhiteSpace(lesson.Content))
                throw new InvalidOperationException($"Lesson {lesson.Id} has empty Content");
            if (lesson.VocabularyWords == null || lesson.VocabularyWords.Count == 0)
                throw new InvalidOperationException($"Lesson {lesson.Id} has no VocabularyWords");
            if (lesson.GrammarRules == null || lesson.GrammarRules.Count == 0)
                throw new InvalidOperationException($"Lesson {lesson.Id} has no GrammarRules");
            if (string.IsNullOrWhiteSpace(lesson.CulturalContext))
                throw new InvalidOperationException($"Lesson {lesson.Id} has empty CulturalContext");
        }
    }

    /// <summary>
    /// Gets a lesson by its ID.
    /// </summary>
    /// <param name="id">The lesson ID.</param>
    /// <returns>The lesson, or null if not found.</returns>
    public static Lesson? GetLesson(int id)
    {
        if (id < 1 || id > _lessons.Count)
            return null;

        return _lessons.TryGetValue(id, out var lesson) ? lesson : null;
    }

    /// <summary>
    /// Gets all available lessons ordered by their position in the curriculum.
    /// Returns a read-only collection to prevent external modification.
    /// </summary>
    public static IReadOnlyList<Lesson> GetAllLessons()
    {
        return _lessons.Values.OrderBy(l => l.OrderIndex).ToList().AsReadOnly();
    }

    /// <summary>
    /// Gets the total count of lessons in the curriculum.
    /// </summary>
    public static int GetLessonCount()
    {
        return _lessons.Count;
    }
}
