# Story 11.1: Create Core Data Models for Language System

Status: done

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer implementing Premortal language content,
I want enhanced data models that support all linguistic information from "Remembering Premortal",
so that I can populate the application with complete, authentic Premortal vocabulary, grammar, and cultural content.

## Acceptance Criteria

**Given** the "Remembering Premortal" language document exists with 200+ vocabulary words, complete grammar system, and cultural context
**When** I create data models for the language system
**Then** I have models that can represent:
- All vocabulary entries with multiple meanings, pronunciation, usage notes, thematic categories, and cultural context
- Grammar rules with particles, sentence patterns, and examples
- Sentence patterns for compound word formation
- Cultural context including elemental magick, proverbs, and traditional phrases
- Thematic categories matching the 7 categories in "Remembering Premortal"
**And** all models follow established C# naming conventions (PascalCase)
**And** all models include comprehensive XML documentation
**And** models are designed for static data compilation (no database dependencies)

## Tasks / Subtasks

### Task 1: Create enhanced VocabularyEntry model (AC: vocabulary representation)

- [x] Read existing `Models/VocabularyWord.cs` to understand current structure
- [x] Enhance VocabularyEntry model with new fields:
  - [x] PremortalWord (string) - the Premortal term
  - [x] Meanings (List<string>) - multiple English meanings (some words have 5+ meanings)
  - [x] PartOfSpeech (string) - "Noun", "Verb", "Modifier", "Particle", etc.
  - [x] Pronunciation (string) - phonetic guide following Spanish vowel pronunciation
  - [x] UsageNotes (string?) - optional notes on usage and context
  - [x] CulturalNotes (string?) - optional cultural/spiritual significance
  - [x] ThematicCategory (ThematicCategory enum) - which of 7 categories
  - [x] ExampleSentences (List<string>) - multiple example sentences in Premortal
  - [x] ExampleTranslations (List<string>) - English translations of example sentences
  - [x] IntroducedInLesson (int?) - optional lesson where word is first introduced
- [x] Add comprehensive XML documentation to all properties
- [x] Ensure model is serialization-friendly (properties, not fields)

### Task 2: Create ThematicCategory enum (AC: category organization)

- [x] Create new enum `ThematicCategory` in Models folder
- [x] Define 7 categories from "Remembering Premortal":
  - [x] PeopleAndBeings = 1
  - [x] NatureAndElements = 2
  - [x] EmotionsAndMind = 3
  - [x] ObjectsAndTools = 4
  - [x] SocietyAndCulture = 5
  - [x] QualitiesAndDescriptions = 6
  - [x] NumbersAndQuantities = 7
- [x] Add XML documentation explaining each category with examples

### Task 3: Create GrammarPattern model (AC: grammar rules representation)

- [x] Read existing `Models/GrammarRule.cs` to understand current structure
- [x] Create new `GrammarPattern` model with fields:
  - [x] Id (int) - unique identifier
  - [x] PatternName (string) - e.g., "SVO Structure", "Particle e'", "Modifier Follows Noun"
  - [x] Category (string) - "Sentence Structure", "Particles", "Modifiers", "Questions", "Negation"
  - [x] Description (string) - detailed explanation of the pattern
  - [x] Examples (List<GrammarExample>) - list of example objects
  - [x] IntroducedInLesson (int?) - optional lesson reference
- [x] Create nested `GrammarExample` class with:
  - [x] PremortalSentence (string)
  - [x] EnglishTranslation (string)
  - [x] Breakdown (string?) - optional word-by-word explanation
- [x] Add comprehensive XML documentation

### Task 4: Create SentencePattern model (AC: compound word formation)

- [x] Create `SentencePattern` model for compound word construction patterns
- [x] Add fields:
  - [x] Id (int)
  - [x] PatternType (string) - "Compound Word", "Prepositional Phrase", "Complex Sentence"
  - [x] Formula (string) - e.g., "Noun1 + Noun2 = Compound", "Vek + Context + Sentence"
  - [x] Description (string)
  - [x] Examples (List<SentenceExample>)
- [x] Create nested `SentenceExample` class with:
  - [x] Components (List<string>) - individual words that combine
  - [x] Result (string) - the combined phrase or sentence
  - [x] EnglishMeaning (string)
- [x] Add XML documentation

### Task 5: Create CulturalContext model (AC: cultural content representation)

- [x] Create `CulturalContext` model for spiritual and cultural content
- [x] Add fields:
  - [x] Id (int)
  - [x] ContextType (string) - "Elemental Magick", "Proverb", "Blessing", "Battle Cry", "Traditional Saying"
  - [x] ElementAssociation (string?) - optional: "Light", "Darkness", "Fire", "Water", "Air", "Nature", "Earth"
  - [x] PremortalPhrase (string)
  - [x] EnglishTranslation (string)
  - [x] CulturalSignificance (string) - explanation of meaning and usage
  - [x] UsageContext (string) - when/how it's used (e.g., "Paladin battle cry", "Farewell blessing")
  - [x] SourceReference (string?) - optional reference to The Vault of Kings books
- [x] Add XML documentation

### Task 6: Review and validate all models (AC: consistency and completeness)

- [x] Verify all models follow established C# naming conventions (PascalCase for public members)
- [x] Verify all models have comprehensive XML documentation
- [x] Verify all models use properties (not fields) for serialization compatibility
- [x] Verify all string properties are initialized to string.Empty or marked nullable with ?
- [x] Verify all collection properties are initialized with new()
- [x] Create summary document of all new models for reference

## Dev Notes - Implementation Context

### Epic 11 Overview & Story Context

**Epic Goal:** Create foundational data architecture for Premortal language content

This is **Story 1 of 6-8** in Epic 11. This story creates the core data models that all subsequent stories will use to populate with actual Premortal language content from "Remembering Premortal" document.

**What happens after this story:**
- Story 11.2: Populate VocabularyData with all 200+ words from the dictionary
- Story 11.3: Populate GrammarData with all grammar rules and patterns
- Story 11.4: Populate CulturalData with elemental context and traditional phrases
- Story 11.5: Organize vocabulary by thematic categories for lesson progression
- Story 11.6: Add pronunciation guides and usage examples to all entries

**Why these models matter:**
The existing models (VocabularyWord, GrammarRule) are too basic to represent the richness of the Premortal language. The "Remembering Premortal" document contains:
- 200+ vocabulary words with multiple meanings per word
- Complete grammar system with particles (e', i, Vek)
- 7 thematic categories for vocabulary organization
- Cultural and spiritual context tied to 6 elemental magicks
- Compound word formation patterns
- Traditional phrases, proverbs, and blessings

Without enhanced models, we cannot accurately represent this complexity.

### Critical Language Context

**Source Document:** `RememberingPremortaltxt.txt` (project root)

**Premortal Language Characteristics:**
- **Phonetic System:** Spanish vowel pronunciation (a=ah, e=eh, i=ee, o=oh, u=oo), apostrophe (') for glottal stop
- **Grammar:** SVO structure (Subject-Verb-Object) like Spanish, modifiers follow nouns
- **Particles:** e' (separates subject from verb), i (introduces direct object), Vek (contextual marker)
- **Pronouns:** Mii (I/we), Set (he/she/it/they), Wvae (you/your)
- **Simplicity:** No explicit tense or plurality marking - derived from context
- **Compound Formation:** Words combine to create complex meanings (e.g., Le'et + kesh = eclipse)

**7 Thematic Categories from Document:**
1. **People & Beings:** Los, Maa'ywe, Naa'ywe, Raa'maa, Maalaam, Bik'bek, Snae, Sorb'ek (~15 words)
2. **Nature & Elements:** Le'et, Waat'aa, Nuu've, Rok, Strae'aa, Kek'ek, Kesh, Aar'aa (~20 words)
3. **Emotions & Mind:** Hae't, Rue, Naa't, Wil, Kiki, Vaar'aa, Maal, Raast (~15 words)
4. **Objects & Tools:** Hu'aak, Hu'aam, Rob, Yuvwae, Yaakaa, Rosu, Soorii, Suishy (~15 words)
5. **Society & Culture:** Vor, Vaa'saa, Wok, Het, Het'kaa, Mun, Maa, Saewy (~15 words)
6. **Qualities & Descriptions:** Raast, Maal, Sil, Rey, Wite, Rev, Vlu, Yel, Kesh, Nevwae, Vwr (~20 words)
7. **Numbers & Quantities:** Un, Tut, Vive, Mune, Rae (~5 words)

**Cultural Context - 6 Elemental Magicks:**
- **Darkness (Kesh):** Shadows, mystery
- **Light (Le'et):** Purity, protection (Paladin element)
- **Nature (Nuu've):** Living things, growth
- **Air (Aar'aa):** Wind, soul, ethereal
- **Fire (Kek'ek):** Passion, warmth, vitality
- **Water (Waat'aa):** Liquids, cleansing
- **(Earth/Ert is also mentioned as 7th element)**

### Existing Architecture Patterns

**Location:** All models go in `/Models/` folder

**File Structure:**
```
SilverTongue/
├── Models/
│   ├── VocabularyWord.cs (existing - will be enhanced)
│   ├── GrammarRule.cs (existing - will be enhanced)
│   ├── Lesson.cs (existing)
│   ├── Exercise.cs (existing)
│   ├── ProgressData.cs (existing)
│   ├── QuizResult.cs (existing)
│   ├── Assessment.cs (existing)
│   ├── ErrorInfo.cs (existing)
│   ├── ErrorType.cs (existing enum)
│   ├── ExerciseSubmission.cs (existing)
│   └── [NEW MODELS TO CREATE]
├── Data/
│   ├── VocabularyData.cs (existing - placeholder content)
│   ├── GrammarData.cs (existing - placeholder content)
│   ├── LessonData.cs (existing)
│   └── ExerciseData.cs (existing)
```

**Naming Conventions:**
- All classes: PascalCase (e.g., `VocabularyEntry`, `ThematicCategory`)
- All properties: PascalCase (e.g., `PremortalWord`, `EnglishMeaning`)
- All methods: PascalCase (e.g., `GetVocabulary()`)
- Namespaces: `SilverTongue.Models`

**Model Patterns to Follow:**

1. **Initialization Pattern:**
```csharp
public class ExampleModel
{
    public string RequiredProperty { get; set; } = string.Empty;
    public string? OptionalProperty { get; set; }  // nullable for optional
    public List<string> Collection { get; set; } = new();
}
```

2. **XML Documentation Pattern:**
```csharp
/// <summary>
/// Represents a [description of what the class models].
/// </summary>
public class ExampleModel
{
    /// <summary>
    /// [Description of property purpose and usage].
    /// </summary>
    public string Property { get; set; } = string.Empty;
}
```

3. **Enum Pattern:**
```csharp
/// <summary>
/// Defines [description of enum purpose].
/// </summary>
public enum ExampleEnum
{
    /// <summary>
    /// [Description of enum value].
    /// </summary>
    Value1 = 1,

    /// <summary>
    /// [Description of enum value].
    /// </summary>
    Value2 = 2
}
```

### Current State Analysis

**Existing VocabularyWord Model (needs enhancement):**
Located at: `SilverTongue/Models/VocabularyWord.cs`

Current structure:
- Id (int)
- PremortalTerm (string)
- EnglishTranslation (string) - single translation, needs to be List<string>
- Pronunciation (string)
- Definition (string)
- ExampleSentence (string) - single example, needs to be List<string>
- LessonId (int)

**Missing fields needed:**
- Multiple meanings (many words have 5+ definitions)
- Part of speech
- Usage notes
- Cultural notes
- Thematic category
- Multiple example sentences with translations

**Existing GrammarRule Model (needs companion models):**
Located at: `SilverTongue/Models/GrammarRule.cs`

Current structure:
- Id (int)
- Title (string)
- Explanation (string)
- Examples (List<string>)
- LessonId (int)

**Needs companion models:**
- GrammarPattern (more structured than simple rules)
- SentencePattern (for compound formation)
- Structured example objects (not just string lists)

**Existing Data Classes (placeholder content):**
- `Data/VocabularyData.cs` - currently has LATIN placeholder words (Salve, Ego, Tu), NOT Premortal
- `Data/GrammarData.cs` - currently has generic grammar rules
- These will be populated with real Premortal content in Stories 11.2-11.6

### Why Not Just Edit Existing Models?

**Design Decision:** Create new enhanced models rather than modify existing ones.

**Rationale:**
1. **Non-Breaking:** Existing code using VocabularyWord/GrammarRule continues to work
2. **Migration Path:** Can gradually migrate from old to new models
3. **Clear Separation:** Old models = placeholder era, new models = real Premortal era
4. **Testing:** Can test new models independently before full migration

**Naming Strategy:**
- Keep existing: `VocabularyWord`, `GrammarRule`
- Create new: `VocabularyEntry`, `GrammarPattern`, `SentencePattern`, `CulturalContext`

Alternatively, if you prefer to enhance existing models:
- Rename `VocabularyWord` to `VocabularyEntry` (breaking change)
- Add new fields to existing `GrammarRule` (non-breaking)
- Add companion models for patterns and cultural content

**Recommendation:** Create new models for clarity and safety. The old models can be deprecated in Story 11.6 after full migration.

### Technical Requirements

**C# Version:** Project uses .NET 8.0 (or .NET 10.0 based on recent file paths)

**Required Patterns:**
1. Properties (not fields) for all data
2. Nullable reference types enabled (`string?` for optional)
3. Collection initialization with `= new()` or `= new List<Type>()`
4. XML documentation on all public types and members
5. Namespace: `SilverTongue.Models`

**Serialization Considerations:**
- Models will be compiled into static Data classes
- Must be JSON-serializable for bookmark export/import
- No circular references
- No complex types that don't serialize well

**Example Complete Model:**
```csharp
using System.Collections.Generic;

namespace SilverTongue.Models;

/// <summary>
/// Represents a comprehensive vocabulary entry in the Premortal language.
/// Supports multiple meanings, cultural context, and thematic categorization.
/// </summary>
public class VocabularyEntry
{
    /// <summary>
    /// Unique identifier for the vocabulary entry.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The Premortal word or term.
    /// </summary>
    public string PremortalWord { get; set; } = string.Empty;

    /// <summary>
    /// List of English meanings/translations. Many Premortal words have multiple meanings.
    /// </summary>
    public List<string> Meanings { get; set; } = new();

    /// <summary>
    /// Part of speech (e.g., "Noun", "Verb", "Modifier", "Particle").
    /// </summary>
    public string PartOfSpeech { get; set; } = string.Empty;

    /// <summary>
    /// Pronunciation guide following Spanish vowel rules.
    /// </summary>
    public string Pronunciation { get; set; } = string.Empty;

    /// <summary>
    /// Optional usage notes explaining context or special considerations.
    /// </summary>
    public string? UsageNotes { get; set; }

    /// <summary>
    /// Optional cultural or spiritual significance of the word.
    /// </summary>
    public string? CulturalNotes { get; set; }

    /// <summary>
    /// Thematic category this word belongs to (7 categories total).
    /// </summary>
    public ThematicCategory ThematicCategory { get; set; }

    /// <summary>
    /// List of example sentences in Premortal demonstrating usage.
    /// </summary>
    public List<string> ExampleSentences { get; set; } = new();

    /// <summary>
    /// English translations of example sentences (same order as ExampleSentences).
    /// </summary>
    public List<string> ExampleTranslations { get; set; } = new();

    /// <summary>
    /// Optional lesson number where this word is first introduced.
    /// </summary>
    public int? IntroducedInLesson { get; set; }
}
```

### Testing Approach

**For This Story:**
This story creates data models (POCOs - Plain Old CLR Objects) only. Testing approach:
1. **Compilation Test:** Models must compile without errors
2. **Documentation Test:** All public members must have XML documentation
3. **Instantiation Test:** Models must be instantiable with default constructors
4. **Serialization Test:** Models must serialize/deserialize to JSON successfully

**No complex logic to test** - these are data containers only.

**Testing in Subsequent Stories:**
- Story 11.2: Test that real Premortal vocabulary populates correctly
- Story 11.3: Test grammar pattern data loads correctly
- Story 11.4: Test cultural context data loads correctly

### Dependencies & Blockers

**Prerequisites:**
- None - this is the first story in Epic 11

**Blocks:**
- Story 11.2 (populate vocabulary) - depends on VocabularyEntry model
- Story 11.3 (populate grammar) - depends on GrammarPattern model
- Story 11.4 (populate cultural data) - depends on CulturalContext model

**External Dependencies:**
- "Remembering Premortal" document must be available (already exists at project root)
- No external libraries needed (all standard .NET types)

### Common Pitfalls to Avoid

1. **DON'T** use fields instead of properties (breaks serialization)
   - ❌ `private string _word;`
   - ✅ `public string Word { get; set; } = string.Empty;`

2. **DON'T** forget to initialize collections
   - ❌ `public List<string> Examples { get; set; }`  // null by default
   - ✅ `public List<string> Examples { get; set; } = new();`

3. **DON'T** forget nullable annotations for optional properties
   - ❌ `public string UsageNotes { get; set; }`  // compiler warning
   - ✅ `public string? UsageNotes { get; set; }`  // explicitly optional

4. **DON'T** omit XML documentation
   - ❌ `public string Word { get; set; }`  // no docs
   - ✅ `/// <summary>The Premortal word.</summary>`
        `public string Word { get; set; }`

5. **DON'T** use complex types that don't serialize
   - ❌ `public Dictionary<string, Func<string, bool>> Validators { get; set; }`
   - ✅ `public Dictionary<string, string> SimpleData { get; set; }`

6. **DON'T** create circular references
   - ❌ `VocabularyEntry.Lesson` → `Lesson.Vocabulary` → circular
   - ✅ Use IDs to reference, not object references

7. **DON'T** mix naming conventions
   - ❌ `public string premortalWord { get; set; }`  // camelCase
   - ✅ `public string PremortalWord { get; set; }`  // PascalCase

### File List (To Be Created)

This story will create the following new files:

1. **SilverTongue/Models/VocabularyEntry.cs** (new model)
2. **SilverTongue/Models/ThematicCategory.cs** (new enum)
3. **SilverTongue/Models/GrammarPattern.cs** (new model)
4. **SilverTongue/Models/GrammarExample.cs** (new nested class or separate file)
5. **SilverTongue/Models/SentencePattern.cs** (new model)
6. **SilverTongue/Models/SentenceExample.cs** (new nested class or separate file)
7. **SilverTongue/Models/CulturalContext.cs** (new model)

**Alternative Approach:**
Instead of creating new files, could enhance existing files:
- Enhance `VocabularyWord.cs` → add new fields
- Enhance `GrammarRule.cs` → add new fields

**Recommended:** Create new files for clarity and non-breaking changes. Existing models can be marked `[Obsolete]` in Story 11.6 after migration.

### Success Criteria Summary

✅ **Story is complete when:**
1. All 7 new model files created in `SilverTongue/Models/`
2. All models follow C# naming conventions (PascalCase)
3. All models have comprehensive XML documentation
4. All string properties initialized to `string.Empty` or marked nullable `?`
5. All collection properties initialized with `new()`
6. ThematicCategory enum has all 7 categories with documentation
7. All models compile without errors or warnings
8. All models are serialization-friendly (properties, no complex types)

✅ **Ready for Story 11.2:**
- VocabularyEntry model ready to receive 200+ word entries
- ThematicCategory enum ready to categorize words
- Models support all data from "Remembering Premortal" document

## Dev Agent Record

### Agent Model Used

Claude Opus 4.6 (databricks-claude-sonnet-4-5)

### Debug Log References

No debugging required. All models compiled successfully on first build with 0 warnings and 0 errors.

### Completion Notes

Successfully created all 7 new data models for the Premortal language system:

1. **ThematicCategory.cs** - Enum defining the 7 vocabulary categories from "Remembering Premortal"
   - Includes comprehensive XML documentation for each category
   - Lists example words and approximate word counts per category
   - Supports curriculum organization and progressive vocabulary building

2. **VocabularyEntry.cs** - Enhanced vocabulary model replacing the basic VocabularyWord
   - Supports multiple meanings per word (many Premortal words have 5+ definitions)
   - Includes cultural notes and usage notes for context
   - Links to ThematicCategory for organization
   - Multiple example sentences with parallel translations
   - Optional lesson assignment for curriculum planning

3. **GrammarExample.cs** - Supporting class for grammar pattern examples
   - Premortal sentence, English translation, optional breakdown
   - Used by GrammarPattern to provide concrete examples

4. **GrammarPattern.cs** - Structured grammar rule representation
   - Replaces/enhances basic GrammarRule model
   - Categorizes patterns (Sentence Structure, Particles, Modifiers, etc.)
   - List of structured GrammarExample objects

5. **SentenceExample.cs** - Supporting class for compound word formation
   - Shows component words, result, and English meaning
   - Used by SentencePattern to teach compound construction

6. **SentencePattern.cs** - Patterns for complex sentence and compound word construction
   - Formula templates (e.g., "Noun1 + Noun2 = Compound")
   - Teaches how to combine simple elements into sophisticated expressions
   - List of structured SentenceExample objects

7. **CulturalContext.cs** - Cultural and spiritual content model
   - Links language to The Vault of Kings mythology
   - Includes elemental magick associations
   - Proverbs, blessings, battle cries, traditional sayings
   - Optional book/chapter references for story immersion

**Design Decisions:**
- Created NEW models rather than modifying existing VocabularyWord and GrammarRule
- Maintains backward compatibility with existing code
- Provides clear migration path for future stories
- All models follow C# conventions: PascalCase, properties (not fields), XML documentation
- All string properties initialized to string.Empty or marked nullable with ?
- All collection properties initialized with new()
- Models are JSON-serializable for bookmark export/import

**Validation:**
- ✅ Project builds successfully (dotnet build)
- ✅ 0 warnings, 0 errors
- ✅ All models follow established patterns from architecture
- ✅ Comprehensive XML documentation on all public members
- ✅ Ready for Story 11.2 to populate with real Premortal vocabulary

**Next Story:** Story 11.2 will populate VocabularyData.cs with all 200+ words from the complete Premortal dictionary using these new models.

### File List

**Files Created:**
- SilverTongue/Models/ThematicCategory.cs
- SilverTongue/Models/VocabularyEntry.cs
- SilverTongue/Models/GrammarExample.cs
- SilverTongue/Models/GrammarPattern.cs
- SilverTongue/Models/SentenceExample.cs
- SilverTongue/Models/SentencePattern.cs
- SilverTongue/Models/CulturalContext.cs

**Files Modified:**
None - all new models created without modifying existing code
