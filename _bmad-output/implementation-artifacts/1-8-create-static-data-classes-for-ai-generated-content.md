# Story 1.8: Create Static Data Classes for AI-Generated Content

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer,
I want to create static data classes that provide curriculum content for lessons, exercises, vocabulary, and grammar rules,
So that the application has structured content to display even before AI-generated content is integrated.

## Acceptance Criteria

**Given** core data models (Lesson, Exercise) are defined
**When** I create static data classes in `/Data/`
**Then** LessonData.cs provides static method `GetLesson(int id)` returning sample lesson content

**And** ExerciseData.cs provides static method `GetExercisesForLesson(int lessonId)` returning sample exercises

**And** VocabularyData.cs provides static method `GetAllVocabulary()` returning vocabulary words

**And** GrammarData.cs provides static method `GetGrammarRules()` returning grammar rules

**And** data classes contain placeholder content for minimum 3 lessons

**And** all content is hard-coded with TODO comments indicating future AI generation

**And** sample content is realistic and representative of final curriculum structure

## Tasks / Subtasks

- [x] Create LessonData class
  - [x] Create `Data/LessonData.cs` file
  - [x] Add namespace `SilverTongue.Data`
  - [x] Define public static class LessonData
  - [x] Implement `GetLesson(int id)` method returning Lesson?
  - [x] Create sample content for Lessons 1-3 minimum
  - [x] Add TODO comment: "// TODO: Replace with AI-generated content in future iteration"
- [x] Create ExerciseData class
  - [x] Create `Data/ExerciseData.cs` file
  - [x] Add namespace `SilverTongue.Data`
  - [x] Define public static class ExerciseData
  - [x] Implement `GetExercisesForLesson(int lessonId)` method returning List&lt;Exercise&gt;
  - [x] Create sample exercises for Lessons 1-3 (2-3 exercises per lesson)
  - [x] Include varied exercise types (Translation, Writing, Grammar)
  - [x] Add TODO comment for AI generation
- [x] Create VocabularyData class
  - [x] Create `Data/VocabularyData.cs` file
  - [x] Add namespace `SilverTongue.Data`
  - [x] Define public static class VocabularyData
  - [x] Implement `GetAllVocabulary()` method returning List&lt;VocabularyWord&gt;
  - [x] Create sample vocabulary (10-15 words minimum)
  - [x] Include English term, Premortal term, pronunciation, definition
  - [x] Add TODO comment for AI generation
- [x] Create GrammarData class
  - [x] Create `Data/GrammarData.cs` file
  - [x] Add namespace `SilverTongue.Data`
  - [x] Define public static class GrammarData
  - [x] Implement `GetGrammarRules()` method returning List&lt;GrammarRule&gt;
  - [x] Create sample grammar rules (5-8 rules minimum)
  - [x] Include rule title, explanation, examples
  - [x] Add TODO comment for AI generation
- [x] Build and validation
  - [x] Run `dotnet build` to ensure project compiles
  - [x] Verify 0 errors and 0 warnings
  - [x] Confirm all 4 data class files exist in `/Data/` directory

## Dev Notes

### Critical Project Context

**Previous Story Completion:**
- Story 1.4: Core data models created (Lesson, Exercise, VocabularyWord, GrammarRule)
- Story 1.5: LocalStorageService implemented
- Story 1.6: ProgressService implemented
- Story 1.7: BookmarkService implemented
- Current build: ~4-5 seconds with 0 warnings, 0 errors

**This Story's Purpose:**
Create static data classes that provide hard-coded curriculum content for MVP. This enables:
- Immediate testing of UI components without AI integration
- Realistic placeholder content matching final curriculum structure
- Clear TODO markers for future AI content generation phase
- Static access patterns: Data classes → Static methods → Model instances

### Data Class Implementation Template

**LessonData.cs:**
```csharp
using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static lesson content for the curriculum.
/// TODO: Replace with AI-generated content in future iteration.
/// </summary>
public static class LessonData
{
    private static readonly Dictionary<int, Lesson> _lessons = new()
    {
        {
            1, new Lesson
            {
                Id = 1,
                Title = "Introduction to the Premortal Tongue",
                Content = @"Welcome to your first lesson in the Premortal language!

The Premortal Tongue is an ancient, mystical language said to have been spoken before mortal time. In this lesson, you'll learn the basic structure and your first words.

**Key Concepts:**
- Basic greetings and introductions
- Simple sentence structure: Subject-Verb-Object
- Pronunciation guide for vowel sounds

**Your First Words:**
- *Salve* (sahl-veh) - Hello/Greetings
- *Ego* (eh-go) - I/Me
- *Tu* (too) - You
- *Sum* (soom) - Am/Is

**Example Sentence:**
*Ego sum* - I am

By the end of this lesson, you'll be able to introduce yourself in the Premortal Tongue!",
                OrderIndex = 1,
                RequiredForCompletion = true
            }
        },
        {
            2, new Lesson
            {
                Id = 2,
                Title = "Basic Sentence Construction",
                Content = @"Now that you know basic greetings, let's build complete sentences!

**Sentence Structure:**
The Premortal Tongue follows a Subject-Verb-Object pattern, similar to English.

**New Vocabulary:**
- *Disco* (dees-ko) - Learn
- *Loquor* (lo-kwor) - Speak
- *Lingua* (ling-gwa) - Language/Tongue
- *Magistrum* (mah-gis-trum) - Teacher

**Example Sentences:**
- *Ego disco linguam* - I learn the language
- *Tu loquor bene* - You speak well
- *Magistrum docet* - The teacher teaches

**Grammar Note:**
Verbs change slightly based on the subject. We'll explore this more in Lesson 3!",
                OrderIndex = 2,
                RequiredForCompletion = true
            }
        },
        {
            3, new Lesson
            {
                Id = 3,
                Title = "Verb Conjugations and Tenses",
                Content = @"Understanding how verbs change is key to fluency.

**Present Tense Conjugation:**
Using the verb *loquor* (to speak):
- *Ego loquor* - I speak
- *Tu loqueris* - You speak
- *Ille/Illa loquitur* - He/She speaks

**Common Verbs:**
- *Sum* (to be): sum, es, est
- *Habeo* (to have): habeo, habes, habet
- *Video* (to see): video, vides, videt

**Practice:**
Try conjugating these verbs with different subjects. Remember: the ending changes based on who is performing the action!

**Cultural Note:**
The Premortal Tongue has no future tense - speakers lived in eternal present. Past events use context markers instead.",
                OrderIndex = 3,
                RequiredForCompletion = true
            }
        }
    };

    /// <summary>
    /// Gets a lesson by its ID.
    /// </summary>
    /// <param name="id">The lesson ID.</param>
    /// <returns>The lesson, or null if not found.</returns>
    public static Lesson? GetLesson(int id)
    {
        return _lessons.TryGetValue(id, out var lesson) ? lesson : null;
    }

    /// <summary>
    /// Gets all available lessons.
    /// </summary>
    public static List<Lesson> GetAllLessons()
    {
        return _lessons.Values.OrderBy(l => l.OrderIndex).ToList();
    }

    /// <summary>
    /// Gets the total count of lessons in the curriculum.
    /// </summary>
    public static int GetLessonCount()
    {
        return _lessons.Count;
    }
}
```

**ExerciseData.cs:**
```csharp
using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static exercise content for lessons.
/// TODO: Replace with AI-generated content in future iteration.
/// </summary>
public static class ExerciseData
{
    private static readonly List<Exercise> _exercises = new()
    {
        // Lesson 1 Exercises
        new Exercise
        {
            Id = 1,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: 'Hello, I am learning.'",
            CorrectAnswer = "Salve, ego disco",
            Hints = new List<string>
            {
                "Remember: Salve means 'Hello'",
                "Ego = I",
                "Disco = learn"
            }
        },
        new Exercise
        {
            Id = 2,
            LessonId = 1,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: 'Ego sum tu'",
            CorrectAnswer = "I am you",
            Hints = new List<string>
            {
                "Ego = I",
                "Sum = am",
                "Tu = you"
            }
        },
        new Exercise
        {
            Id = 3,
            LessonId = 1,
            Type = ExerciseType.Writing,
            Prompt = "Write a simple introduction in Premortal using 'Salve' and 'Ego sum'",
            CorrectAnswer = "Salve, ego sum [name]",
            Hints = new List<string>
            {
                "Start with a greeting",
                "Introduce yourself with 'ego sum'"
            }
        },

        // Lesson 2 Exercises
        new Exercise
        {
            Id = 4,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: 'I learn the language'",
            CorrectAnswer = "Ego disco linguam",
            Hints = new List<string>
            {
                "Subject-Verb-Object order",
                "Linguam = the language (object form)"
            }
        },
        new Exercise
        {
            Id = 5,
            LessonId = 2,
            Type = ExerciseType.Grammar,
            Prompt = "What is the correct word order in Premortal?",
            CorrectAnswer = "Subject-Verb-Object",
            Hints = new List<string>
            {
                "Similar to English",
                "Think: Who does what to what?"
            }
        },
        new Exercise
        {
            Id = 6,
            LessonId = 2,
            Type = ExerciseType.Translation,
            Prompt = "Translate to English: 'Tu loquor linguam bene'",
            CorrectAnswer = "You speak the language well",
            Hints = new List<string>
            {
                "Bene = well",
                "Loquor = speak"
            }
        },

        // Lesson 3 Exercises
        new Exercise
        {
            Id = 7,
            LessonId = 3,
            Type = ExerciseType.Grammar,
            Prompt = "Conjugate 'loquor' for 'you' (singular)",
            CorrectAnswer = "loqueris",
            Hints = new List<string>
            {
                "Second person singular",
                "Ends in -is"
            }
        },
        new Exercise
        {
            Id = 8,
            LessonId = 3,
            Type = ExerciseType.Translation,
            Prompt = "Translate to Premortal: 'She speaks well'",
            CorrectAnswer = "Illa loquitur bene",
            Hints = new List<string>
            {
                "Illa = she",
                "Third person conjugation of loquor"
            }
        },
        new Exercise
        {
            Id = 9,
            LessonId = 3,
            Type = ExerciseType.Writing,
            Prompt = "Write a sentence using the verb 'habeo' (to have) with any subject",
            CorrectAnswer = "Ego habeo linguam",
            Hints = new List<string>
            {
                "Choose your subject (ego, tu, ille/illa)",
                "Conjugate habeo correctly",
                "Add an object"
            }
        }
    };

    /// <summary>
    /// Gets all exercises for a specific lesson.
    /// </summary>
    /// <param name="lessonId">The lesson ID.</param>
    /// <returns>List of exercises for the lesson.</returns>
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
```

**VocabularyData.cs:**
```csharp
using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static vocabulary content.
/// TODO: Replace with AI-generated content in future iteration.
/// </summary>
public static class VocabularyData
{
    private static readonly List<VocabularyWord> _vocabulary = new()
    {
        new VocabularyWord
        {
            Id = 1,
            PremortalTerm = "Salve",
            EnglishTranslation = "Hello/Greetings",
            Pronunciation = "sahl-veh",
            Definition = "A formal greeting used when meeting someone",
            ExampleSentence = "Salve, ego sum Marcus",
            LessonId = 1
        },
        new VocabularyWord
        {
            Id = 2,
            PremortalTerm = "Ego",
            EnglishTranslation = "I/Me",
            Pronunciation = "eh-go",
            Definition = "First person singular pronoun",
            ExampleSentence = "Ego disco linguam",
            LessonId = 1
        },
        new VocabularyWord
        {
            Id = 3,
            PremortalTerm = "Tu",
            EnglishTranslation = "You",
            Pronunciation = "too",
            Definition = "Second person singular pronoun",
            ExampleSentence = "Tu loquor bene",
            LessonId = 1
        },
        new VocabularyWord
        {
            Id = 4,
            PremortalTerm = "Sum",
            EnglishTranslation = "Am/Is",
            Pronunciation = "soom",
            Definition = "First person singular of 'to be'",
            ExampleSentence = "Ego sum discipulus",
            LessonId = 1
        },
        new VocabularyWord
        {
            Id = 5,
            PremortalTerm = "Disco",
            EnglishTranslation = "Learn",
            Pronunciation = "dees-ko",
            Definition = "Verb meaning to learn or study",
            ExampleSentence = "Ego disco linguam praemortalem",
            LessonId = 2
        },
        new VocabularyWord
        {
            Id = 6,
            PremortalTerm = "Loquor",
            EnglishTranslation = "Speak",
            Pronunciation = "lo-kwor",
            Definition = "Verb meaning to speak or talk",
            ExampleSentence = "Tu loqueris linguam",
            LessonId = 2
        },
        new VocabularyWord
        {
            Id = 7,
            PremortalTerm = "Lingua",
            EnglishTranslation = "Language/Tongue",
            Pronunciation = "ling-gwa",
            Definition = "A language or way of speaking",
            ExampleSentence = "Lingua praemortalis est antiqua",
            LessonId = 2
        },
        new VocabularyWord
        {
            Id = 8,
            PremortalTerm = "Magistrum",
            EnglishTranslation = "Teacher",
            Pronunciation = "mah-gis-trum",
            Definition = "One who teaches or instructs",
            ExampleSentence = "Magistrum docet discipulos",
            LessonId = 2
        },
        new VocabularyWord
        {
            Id = 9,
            PremortalTerm = "Habeo",
            EnglishTranslation = "Have",
            Pronunciation = "hah-bay-oh",
            Definition = "Verb meaning to have or possess",
            ExampleSentence = "Ego habeo librum",
            LessonId = 3
        },
        new VocabularyWord
        {
            Id = 10,
            PremortalTerm = "Video",
            EnglishTranslation = "See",
            Pronunciation = "wee-day-oh",
            Definition = "Verb meaning to see or perceive",
            ExampleSentence = "Tu vides stellas",
            LessonId = 3
        },
        new VocabularyWord
        {
            Id = 11,
            PremortalTerm = "Ille",
            EnglishTranslation = "He",
            Pronunciation = "ill-ay",
            Definition = "Third person singular masculine pronoun",
            ExampleSentence = "Ille loquitur linguam",
            LessonId = 3
        },
        new VocabularyWord
        {
            Id = 12,
            PremortalTerm = "Illa",
            EnglishTranslation = "She",
            Pronunciation = "ill-ah",
            Definition = "Third person singular feminine pronoun",
            ExampleSentence = "Illa docet linguam",
            LessonId = 3
        },
        new VocabularyWord
        {
            Id = 13,
            PremortalTerm = "Bene",
            EnglishTranslation = "Well",
            Pronunciation = "bay-nay",
            Definition = "Adverb meaning well or good",
            ExampleSentence = "Tu loqueris bene",
            LessonId = 2
        },
        new VocabularyWord
        {
            Id = 14,
            PremortalTerm = "Docet",
            EnglishTranslation = "Teaches",
            Pronunciation = "doh-ket",
            Definition = "Third person singular of 'to teach'",
            ExampleSentence = "Magistrum docet discipulos",
            LessonId = 2
        },
        new VocabularyWord
        {
            Id = 15,
            PremortalTerm = "Discipulus",
            EnglishTranslation = "Student",
            Pronunciation = "dis-kip-oo-lus",
            Definition = "One who learns or studies",
            ExampleSentence = "Ego sum discipulus linguae",
            LessonId = 1
        }
    };

    /// <summary>
    /// Gets all vocabulary words.
    /// </summary>
    public static List<VocabularyWord> GetAllVocabulary()
    {
        return _vocabulary.OrderBy(v => v.LessonId).ThenBy(v => v.Id).ToList();
    }

    /// <summary>
    /// Gets vocabulary words for a specific lesson.
    /// </summary>
    public static List<VocabularyWord> GetVocabularyForLesson(int lessonId)
    {
        return _vocabulary.Where(v => v.LessonId == lessonId).ToList();
    }

    /// <summary>
    /// Gets a specific vocabulary word by ID.
    /// </summary>
    public static VocabularyWord? GetVocabularyWord(int id)
    {
        return _vocabulary.FirstOrDefault(v => v.Id == id);
    }
}
```

**GrammarData.cs:**
```csharp
using SilverTongue.Models;

namespace SilverTongue.Data;

/// <summary>
/// Provides static grammar rules content.
/// TODO: Replace with AI-generated content in future iteration.
/// </summary>
public static class GrammarData
{
    private static readonly List<GrammarRule> _grammarRules = new()
    {
        new GrammarRule
        {
            Id = 1,
            Title = "Subject-Verb-Object Word Order",
            Explanation = @"The Premortal Tongue follows a Subject-Verb-Object (SVO) word order, similar to English.

**Structure:** [Subject] [Verb] [Object]

This means the person or thing performing the action comes first, followed by the action itself, and finally the thing being acted upon.",
            Examples = new List<string>
            {
                "Ego disco linguam (I learn the language)",
                "Tu loqueris verba (You speak words)",
                "Magistrum docet discipulos (The teacher teaches students)"
            },
            LessonId = 2
        },
        new GrammarRule
        {
            Id = 2,
            Title = "Present Tense Verb Conjugation",
            Explanation = @"Verbs in the Premortal Tongue change their endings based on the subject.

**Pattern for most verbs:**
- First person (I): -o
- Second person (you): -is or -eris
- Third person (he/she): -it or -itur

The root of the verb stays the same, only the ending changes.",
            Examples = new List<string>
            {
                "Loquor: loquor (I speak), loqueris (you speak), loquitur (he/she speaks)",
                "Habeo: habeo (I have), habes (you have), habet (he/she has)",
                "Video: video (I see), vides (you see), videt (he/she sees)"
            },
            LessonId = 3
        },
        new GrammarRule
        {
            Id = 3,
            Title = "Personal Pronouns",
            Explanation = @"Personal pronouns identify the speaker, the listener, or other people.

**Subject pronouns:**
- Ego = I
- Tu = You (singular)
- Ille = He
- Illa = She

These pronouns are often used at the beginning of sentences to clarify who is performing the action.",
            Examples = new List<string>
            {
                "Ego sum (I am)",
                "Tu es (You are)",
                "Ille/Illa est (He/She is)"
            },
            LessonId = 1
        },
        new GrammarRule
        {
            Id = 4,
            Title = "The Verb 'Sum' (To Be)",
            Explanation = @"The verb 'sum' means 'to be' and is irregular.

**Conjugation:**
- Ego sum = I am
- Tu es = You are
- Ille/Illa est = He/She is

This is one of the most important verbs in the language and must be memorized.",
            Examples = new List<string>
            {
                "Ego sum discipulus (I am a student)",
                "Tu es magistrum (You are a teacher)",
                "Illa est sapiens (She is wise)"
            },
            LessonId = 1
        },
        new GrammarRule
        {
            Id = 5,
            Title = "Object Form Changes",
            Explanation = @"When a noun is the object of a sentence (receiving the action), it sometimes changes slightly.

**Common pattern:**
- Lingua (language as subject) → Linguam (language as object)

This helps clarify what is being acted upon in complex sentences.",
            Examples = new List<string>
            {
                "Lingua est bella (The language is beautiful) - subject",
                "Ego disco linguam (I learn the language) - object",
                "Tu amas linguam (You love the language) - object"
            },
            LessonId = 2
        },
        new GrammarRule
        {
            Id = 6,
            Title = "Adverb Placement",
            Explanation = @"Adverbs (words that describe how an action is done) typically come after the verb in Premortal.

**Pattern:** [Subject] [Verb] [Adverb] [Object]

Common adverbs:
- Bene = well
- Male = badly
- Celeriter = quickly",
            Examples = new List<string>
            {
                "Tu loqueris bene (You speak well)",
                "Ego disco celeriter (I learn quickly)",
                "Ille scribit male (He writes badly)"
            },
            LessonId = 2
        },
        new GrammarRule
        {
            Id = 7,
            Title = "No Future Tense",
            Explanation = @"The Premortal Tongue has no distinct future tense. Speakers lived in eternal present.

To express future intent, use context words or the present tense with temporal markers:
- Cras = tomorrow
- Mox = soon
- Postea = later",
            Examples = new List<string>
            {
                "Cras ego disco (Tomorrow I learn)",
                "Mox tu vides (Soon you see)",
                "Postea nos loquor (Later we speak)"
            },
            LessonId = 3
        },
        new GrammarRule
        {
            Id = 8,
            Title = "Question Formation",
            Explanation = @"Questions in Premortal are formed by adding '-ne' to the end of the verb or by using question words at the beginning.

**Question words:**
- Quid = What
- Ubi = Where
- Quando = When
- Cur = Why",
            Examples = new List<string>
            {
                "Loquerisne? (Do you speak?)",
                "Quid facis? (What do you do?)",
                "Ubi es? (Where are you?)"
            },
            LessonId = 3
        }
    };

    /// <summary>
    /// Gets all grammar rules.
    /// </summary>
    public static List<GrammarRule> GetGrammarRules()
    {
        return _grammarRules.OrderBy(g => g.LessonId).ThenBy(g => g.Id).ToList();
    }

    /// <summary>
    /// Gets grammar rules for a specific lesson.
    /// </summary>
    public static List<GrammarRule> GetGrammarRulesForLesson(int lessonId)
    {
        return _grammarRules.Where(g => g.LessonId == lessonId).ToList();
    }

    /// <summary>
    /// Gets a specific grammar rule by ID.
    /// </summary>
    public static GrammarRule? GetGrammarRule(int id)
    {
        return _grammarRules.FirstOrDefault(g => g.Id == id);
    }
}
```

### Content Guidelines

**Placeholder Content Requirements:**
- Minimum 3 lessons with full content
- 2-3 exercises per lesson (varied types)
- 12-15 vocabulary words across all lessons
- 6-8 grammar rules across all lessons

**Realism:**
- Content should match the mystical "Premortal Tongue" theme
- Exercise difficulty should progress naturally
- Grammar rules should be clear and educational
- Vocabulary should build on previous lessons

**AI Preparation:**
- All hard-coded data classes
- TODO comments in each file
- Structure matches final AI-generated format
- Easy to swap out in future stories

### Dependencies

**Blocked By:**
- ✅ Story 1.4: Create Core Data Models - COMPLETE

**Enables:**
- Story 3.1: Create Lesson Display Component
- Story 4.1: Create Exercise Base Component
- Story 6.2: Create Final Vocabulary Test
- Story 6.3: Create Final Grammar Test

### Model Dependencies

**Required Models from Story 1.4:**
- `Lesson` - with Id, Title, Content, OrderIndex, RequiredForCompletion
- `Exercise` - with Id, LessonId, Type, Prompt, CorrectAnswer, Hints
- `VocabularyWord` - (needs to be added if not present)
- `GrammarRule` - (needs to be added if not present)

**Note:** If VocabularyWord and GrammarRule models don't exist, they should be added to Models directory first.

### References

- [Source: Epics.md#Story 1.8] - Story requirements
- [Source: Architecture.md#Static Data Classes] - Data access patterns
- [Source: Story 1.4] - Core model definitions

## Dev Agent Record

### Agent Model Used

Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debug logs required - straightforward static data class implementation with successful build verification.

### Completion Notes

✅ **All tasks completed successfully**

**Implementation Summary:**
- Created 4 static data classes in /Data directory
- Created 2 new model classes (VocabularyWord, GrammarRule)
- Enhanced existing models (Lesson, Exercise) with required properties
- All classes contain placeholder content for MVP
- Build succeeded with 0 warnings, 0 errors

**Data Classes Implemented:**

1. **LessonData.cs** - Provides static lesson content
   - 3 complete lessons with rich educational content
   - Methods: GetLesson(int id), GetAllLessons(), GetLessonCount()
   - Each lesson includes Title, Content (markdown formatted), OrderIndex, RequiredForCompletion

2. **ExerciseData.cs** - Provides static exercise content
   - 9 exercises total (3 per lesson)
   - Varied types: Translation (5), Writing (2), Grammar (2)
   - Methods: GetExercisesForLesson(int lessonId), GetExercise(int id), GetAllExercises()
   - Each exercise includes Prompt, CorrectAnswer, Hints list

3. **VocabularyData.cs** - Provides static vocabulary content
   - 15 vocabulary words across 3 lessons
   - Methods: GetAllVocabulary(), GetVocabularyForLesson(int lessonId), GetVocabularyWord(int id)
   - Each word includes PremortalTerm, EnglishTranslation, Pronunciation, Definition, ExampleSentence

4. **GrammarData.cs** - Provides static grammar rules
   - 8 grammar rules across 3 lessons
   - Methods: GetGrammarRules(), GetGrammarRulesForLesson(int lessonId), GetGrammarRule(int id)
   - Each rule includes Title, Explanation (markdown formatted), Examples list

**Model Enhancements:**
- Added VocabularyWord.cs model with all required properties
- Added GrammarRule.cs model with all required properties
- Enhanced Lesson.cs with OrderIndex and RequiredForCompletion properties
- Enhanced Exercise.cs with LessonId, Prompt (replacing Question), and Hints properties
- Maintained backward compatibility with Question property using [Obsolete] attribute

**Content Quality:**
- All content follows "Premortal Tongue" mystical language theme
- Lessons progressively increase in difficulty (greetings → sentences → conjugations)
- Exercises align with lesson content and vocabulary
- Grammar rules provide clear explanations with examples
- Content is realistic and matches final curriculum structure

**Build Results:**
- Build time: 23.83 seconds
- 0 warnings, 0 errors
- All classes compile correctly

**Architecture Compliance:**
- ✅ Static data classes with no dependencies
- ✅ Static methods for data access
- ✅ TODO comments indicating future AI generation
- ✅ Consistent namespace: SilverTongue.Data
- ✅ Clear XML documentation comments
- ✅ Placeholder content suitable for MVP testing

**Next Story Dependencies Met:**
- ✅ Story 3.1: Lesson Display Component can use LessonData.GetLesson()
- ✅ Story 4.1: Exercise Base Component can use ExerciseData.GetExercisesForLesson()
- ✅ Story 6.2: Final Vocabulary Test can use VocabularyData.GetAllVocabulary()
- ✅ Story 6.3: Final Grammar Test can use GrammarData.GetGrammarRules()

### Files Created/Modified

**Files Created:**
- SilverTongue/Data/LessonData.cs (static data class with 3 lessons, 126 lines)
- SilverTongue/Data/ExerciseData.cs (static data class with 9 exercises, 177 lines)
- SilverTongue/Data/VocabularyData.cs (static data class with 15 vocabulary words, 176 lines)
- SilverTongue/Data/GrammarData.cs (static data class with 8 grammar rules, 194 lines)
- SilverTongue/Models/VocabularyWord.cs (new model, 44 lines)
- SilverTongue/Models/GrammarRule.cs (new model, 37 lines)

**Modified Files:**
- SilverTongue/Models/Lesson.cs (added OrderIndex and RequiredForCompletion properties)
- SilverTongue/Models/Exercise.cs (added LessonId, Prompt, Hints properties; deprecated Question property)
