---
title: 'Add Lessons 46-60: Vocabulary Expansion Teaching New Priority 1 Words'
type: 'feature'
created: '2026-04-09'
status: 'done'
baseline_commit: 'NO_VCS'
context: []
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Problem:** The curriculum currently has 45 lessons teaching 238 vocabulary words, but we just added 45 Priority 1 essential words (IDs 239-283) including numbers 3-10, temporal/logical connectors, question words, core verbs, and family terms. Without lessons to teach these words properly, learners cannot access this critical vocabulary.

**Approach:** Add 15 new lessons (IDs 46-60, OrderIndex 46-60) to LessonData.cs that systematically teach the new vocabulary with proper pedagogical structure, example sentences, grammar integration, and cultural context.

## Boundaries & Constraints

**Always:**
- Each lesson must have unique Id (46-60) and sequential OrderIndex (46-60)
- All vocabulary word IDs referenced must exist in VocabularyData.cs (IDs 239-283)
- Every lesson requires: Title, Content (with examples and exercises), VocabularyWords list (with pronunciations), GrammarRules list, CulturalContext, RequiredForCompletion=true
- Content must use verbatim strings (@"...") to handle apostrophes in Premortal words
- Lesson 46 must emphasize Lev (seven) as the sacred number of the Seven Elements
- Lessons must build progressively, with later lessons assuming vocabulary from earlier ones

**Ask First:**
- Changing the number of lessons or reordering the lesson sequence
- Modifying existing Lessons 1-45 or their OrderIndex values
- Adding vocabulary words not in the approved IDs 239-283 range

**Never:**
- Skip required fields (Title, Content, VocabularyWords, GrammarRules, CulturalContext)
- Use placeholder or "TODO" content
- Create quiz data or modify quiz logic (out of scope)
- Modify VocabularyData.cs (already completed)
- Break the sequential OrderIndex validation (must be 1-60 with no gaps)

## I/O & Edge-Case Matrix

| Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----------|--------------|---------------------------|----------------|
| Load curriculum | GetAllLessons() called | Returns 60 lessons ordered by OrderIndex 1-60 | N/A |
| Access new lesson | GetLesson(46-60) called | Returns specific lesson with all required fields populated | Returns null if ID out of range |
| Lesson validation | Static constructor runs | All lessons validated: sequential OrderIndex, no missing fields | Throws InvalidOperationException with specific error if validation fails |
| Vocabulary reference | Lesson lists vocab ID 239-283 | All referenced words exist in VocabularyData.cs | Runtime error if vocabulary ID doesn't exist (caught in testing) |

</frozen-after-approval>

## Code Map

- `SilverTongue/Data/LessonData.cs` -- Contains the _lessons dictionary; add new entries 46-60 after Lesson 45
- `SilverTongue/Data/VocabularyData.cs` -- Reference only; contains the new vocabulary IDs 239-283 that lessons will teach
- `SilverTongue/Models/Lesson.cs` -- Reference only; defines the Lesson model structure

## Tasks & Acceptance

**Execution:**
- [x] `SilverTongue/Data/LessonData.cs` -- Add 15 new lesson dictionary entries (IDs 46-60) after Lesson 45 entry, before the closing brace of _lessons dictionary -- Each lesson teaches specific vocabulary from IDs 239-283 with proper educational content structure

**Lesson Content Requirements:**

**Lesson 46: Essential Numbers (3-10)** - Teach Tri(239), Fov(240), Fiv(241), Siks(242), Lev(243) [sacred seven], Aet(244), Nien(245), Den(246). Include counting exercises 1-10, cultural emphasis on Lev and Seven Elements.

**Lesson 47: Question Words** - Teach Key'lue(260-where), Key'vek(261-why), Key'wok(262-how), Key'los(263-who). Practice forming questions with existing vocabulary.

**Lesson 48: Temporal Connectors** - Teach Prii'vek(247-before), Tik'vek(248-after), Key'tiem(249-when), Tel'tiem(250-while), Tik'en(251-then). Narrative sequencing exercises.

**Lesson 49: Time Expressions** - Teach Siit(252-now), Tiem'tik(253-yesterday), Tiem'hir(254-tomorrow). Practice expressing past, present, future with time-specific words.

**Lesson 50: Logical Connectors I** - Teach Vek'key(255-because), Si'key(256-if), Ku(257-or). Cause-effect and conditional sentence construction.

**Lesson 51: Logical Connectors II** - Teach Maa'en(258-but), Si'maa(259-although). Contrast and concession sentence patterns.

**Lesson 52: Transformation Verbs** - Teach Hir'nevwae(264-become), Nevwae'wok(267-change). Spiritual transformation concepts central to Premortal philosophy.

**Lesson 53: Memory & Learning** - Teach Rue'ten(265-remember), Rue'taebae(266-forget), Naa't'ten(269-learn), Naa't'taebae(268-teach). Sacred knowledge transmission themes.

**Lesson 54: Communication Verbs** - Teach Het'key(274-ask), Het'raast(275-answer), Im'wok(276-write). Dialogue and written communication practice.

**Lesson 55: Discovery & Help** - Teach Vaer'ten(272-find), Vaer'taebae(273-lose), Innaar'taebae(270-help), Prii'wok(271-begin). Community assistance values.

**Lesson 56: Family Expanded** - Teach Raa'naa(277-mother), Raa'maa(278-father in context), Maalaam'maa(279-son), Maalaam'naa(280-daughter), Tut'maalaam(281-sibling), Tut'maa(282-brother), Tut'naa(283-sister). Family relationship dialogues.

**Lesson 57: Complex Sentences** - Integrate temporal and logical connectors (Lessons 48-51) with existing vocabulary. Multi-clause sentence construction practice.

**Lesson 58: Storytelling with Temporal Flow** - Combine temporal connectors (48-49) + transformation verbs (52) + core vocabulary. Create coherent narratives with proper sequencing.

**Lesson 59: Dialogue & Questions Practice** - Combine question words (47) + communication verbs (54) + all vocabulary. Interactive conversation exercises.

**Lesson 60: Final Integration & Review** - Comprehensive review of all 283 vocabulary words. Complex dialogues using complete vocabulary set including new Priority 1 words.

**Acceptance Criteria:**
- Given LessonData.GetAllLessons() is called, when the app loads, then 60 lessons are returned in sequential order (OrderIndex 1-60)
- Given a learner completes Lesson 45, when they access the curriculum, then Lesson 46 is unlocked and available
- Given Lesson 46 is displayed, when content is rendered, then it explains counting 3-10 with emphasis on Lev (seven) as sacred number
- Given all new lessons reference vocabulary IDs 239-283, when lessons are loaded, then no runtime errors occur from missing vocabulary entries
- Given the LessonData static constructor runs, when validation executes, then no InvalidOperationException is thrown
- Given Lesson 60 content, when a learner reads it, then they see integration exercises using all 283 vocabulary words
- Given the build completes, when `dotnet build` runs, then 0 errors and 0 warnings are reported

## Spec Change Log

## Design Notes

**Lesson Content Structure Pattern:**
Each lesson follows this pedagogical pattern:
1. Introduction: Explain the new vocabulary category and why it's important
2. Vocabulary List: Present new words with pronunciation and meanings
3. Grammar Integration: Show how new words work with existing grammar rules
4. Examples: 3-5 example sentences demonstrating usage
5. Exercises: Translation or construction exercises with answers provided
6. Cultural Context: Connect vocabulary to Premortal spirituality and the Seven Elements where relevant

**Example Lesson Structure (Lesson 46 - Numbers):**
```csharp
{
    46, new Lesson
    {
        Id = 46,
        Title = "Essential Numbers: Counting Three to Ten",
        Content = @"Let's learn the numbers 3-10, including the sacred number Lev (seven)!

**Numbers 3-10:**

- Tri (tree) = three, 3
- Fov (fohv) = four, 4
- Fiv (feev) = five, 5
- Siks (seeks) = six, 6
- **Lev (lehv) = seven, 7** ⭐ SACRED NUMBER
- Aet (ayt) = eight, 8
- Nien (nee-ehn) = nine, 9
- Den (dehn) = ten, 10

**Counting Practice:**
Un, Tut, Tri, Fov, Fiv, Siks, Lev, Aet, Nien, Den
(One, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten)

**Sacred Seven - Lev:**
Lev (seven) is the most sacred number in Premortal culture. It represents the Seven Elements (Lev Elem) that form the foundation of existence...

**Example Sentences:**
- ""Mii e' Vaer i Lev Selest"" = I see seven stars
- ""Set e' Ten i Tri Hu'aak"" = They take three tools

**Exercise:** Translate to Premortal:
1. I have five books = Mii e' Ten i Fiv Im'tae
2. We see ten people = Mii e' Vaer i Den Los",
        VocabularyWords = new List<string>
        {
            "Tri (tree) - three, 3",
            "Fov (fohv) - four, 4",
            "Fiv (feev) - five, 5",
            "Siks (seeks) - six, 6",
            "Lev (lehv) - seven, 7, sacred number",
            "Aet (ayt) - eight, 8",
            "Nien (nee-ehn) - nine, 9",
            "Den (dehn) - ten, 10"
        },
        GrammarRules = new List<string>
        {
            "Numbers function as modifiers and follow nouns: Los Lev = seven people",
            "Use with Ten (take/have) for possession: Mii e' Ten i Fiv = I have five",
            "Numbers can stand alone as subjects: Lev e' Mune = Seven is all (everything)"
        },
        CulturalContext = "Lev (seven) is sacred in Premortal culture, representing the Seven Elements that form reality. The Vault of Kings contains seven elemental artifacts, and spiritual mastery requires understanding all seven paths. Counting to seven acknowledges cosmic completeness.",
        OrderIndex = 46,
        RequiredForCompletion = true
    }
}
```

**Progressive Complexity:**
- Lessons 46-49: Individual vocabulary categories (numbers, questions, time)
- Lessons 50-51: Sentence connectors enabling complex thought
- Lessons 52-56: Thematic verbs and nouns with cultural depth
- Lessons 57-60: Integration exercises combining all new vocabulary

## Verification

**Commands:**
- `dotnet build --no-restore` -- expected: "Build succeeded. 0 Warning(s) 0 Error(s)"
- `dotnet test` -- expected: All tests pass (if test project exists)

**Manual checks:**
- Verify LessonData._lessons dictionary contains entries for IDs 46-60
- Verify OrderIndex is sequential 1-60 with no gaps or duplicates
- Verify all vocabulary IDs referenced (239-283) exist in VocabularyData.cs
- Verify Lesson 46 content includes emphasis on Lev (seven) as sacred number
- Verify Lesson 60 content mentions "283 vocabulary words" in final review
- Verify no verbatim strings are missing @ prefix (would cause compile errors with apostrophes)

## Suggested Review Order

**Numbers & Sacred Seven (Lesson 46)**

- Introduces numbers 3-10 with cultural emphasis on Lev (seven) as sacred number
  [`LessonData.cs:2686`](../../SilverTongue/Data/LessonData.cs#L2686)

**Question Formation (Lesson 47)**

- Teaches question words: where, why, how, who with compound word structure
  [`LessonData.cs:2748`](../../SilverTongue/Data/LessonData.cs#L2748)

**Temporal Sequencing (Lessons 48-49)**

- Temporal connectors for narrative flow: before, after, when, while, then
  [`LessonData.cs:2814`](../../SilverTongue/Data/LessonData.cs#L2814)

- Time expressions: now, yesterday, tomorrow with tense integration
  [`LessonData.cs:2879`](../../SilverTongue/Data/LessonData.cs#L2879)

**Logical Reasoning (Lessons 50-51)**

- Causation and conditionals: because, if, or with if-then patterns
  [`LessonData.cs:2946`](../../SilverTongue/Data/LessonData.cs#L2946)

- Contrast and concession: but, although for nuanced expression
  [`LessonData.cs:3006`](../../SilverTongue/Data/LessonData.cs#L3006)

**Spiritual Transformation (Lesson 52)**

- Core verbs: become, change reflecting Premortal philosophy of constant growth
  [`LessonData.cs:3067`](../../SilverTongue/Data/LessonData.cs#L3067)

**Knowledge Transmission (Lesson 53)**

- Sacred verbs: remember, forget, learn, teach with cultural depth
  [`LessonData.cs:3123`](../../SilverTongue/Data/LessonData.cs#L3123)

**Communication & Discovery (Lessons 54-55)**

- Dialogue verbs: ask, answer, write for interactive exchange
  [`LessonData.cs:3190`](../../SilverTongue/Data/LessonData.cs#L3190)

- Action verbs: find, lose, help, begin emphasizing community values
  [`LessonData.cs:3262`](../../SilverTongue/Data/LessonData.cs#L3262)

**Family Relationships (Lesson 56)**

- Specific family terms: mother, father, siblings with cultural context
  [`LessonData.cs:3328`](../../SilverTongue/Data/LessonData.cs#L3328)

**Integration & Mastery (Lessons 57-60)**

- Complex sentence construction combining all connectors with multi-clause patterns
  [`LessonData.cs:3410`](../../SilverTongue/Data/LessonData.cs#L3410)

- Narrative storytelling with temporal flow and transformation arcs
  [`LessonData.cs:3480`](../../SilverTongue/Data/LessonData.cs#L3480)

- Interactive dialogue practice combining questions and communication verbs
  [`LessonData.cs:3560`](../../SilverTongue/Data/LessonData.cs#L3560)

- Final integration reviewing all 283 words with fluency achievement celebration
  [`LessonData.cs:3654`](../../SilverTongue/Data/LessonData.cs#L3654)
