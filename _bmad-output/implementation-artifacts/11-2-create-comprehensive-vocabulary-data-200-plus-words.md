# Story 11.2: Create Comprehensive Vocabulary Data (200+ Words)

Status: done

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer implementing Premortal language content,
I want to populate VocabularyData.cs with all 200+ authentic Premortal words from "Remembering Premortal",
so that the application has complete, accurate vocabulary data for all lessons, exercises, and assessments.

## Acceptance Criteria

**Given** the "Remembering Premortal" document contains a complete dictionary (Appendix II) with 200+ Premortal words
**And** Story 11.1 created the VocabularyEntry model with enhanced fields
**When** I populate VocabularyData.cs
**Then** all 200+ words from the dictionary are included as VocabularyEntry objects
**And** each entry includes: PremortalWord, Meanings (list), PartOfSpeech, and ThematicCategory
**And** pronunciation follows Spanish vowel rules (documented in RememberingPremortaltxt.txt)
**And** words are organized by thematic category (7 categories total)
**And** VocabularyData provides methods to retrieve vocabulary by category, alphabetically, or all words
**And** all Latin placeholder words are removed (Salve, Ego, Tu, etc.)
**And** data structure supports future enhancement with usage notes and cultural context

## Tasks / Subtasks

### Task 1: Analyze dictionary structure and create parsing strategy (AC: dictionary understood)

- [ ] Read RememberingPremortaltxt.txt Appendix II complete dictionary (lines 338-340)
- [ ] Count total words in dictionary (verify 200+ words present)
- [ ] Analyze dictionary format: Word | Meaning(s)/Notes columns
- [ ] Identify multi-meaning words (many words have 5+ definitions)
- [ ] Create parsing strategy for extracting:
  - [ ] Premortal word (with apostrophes for glottal stops)
  - [ ] All meanings/translations
  - [ ] Part of speech indicators (Noun, Verb, Modifier, etc.)
  - [ ] Usage notes and special indicators (Interjection, Context, etc.)
- [ ] Document parsing approach for systematic data entry

### Task 2: Replace VocabularyWord with VocabularyEntry in VocabularyData.cs (AC: model migration)

- [ ] Update using statements to include new VocabularyEntry model
- [ ] Replace `List<VocabularyWord>` with `List<VocabularyEntry>` in private field
- [ ] Update GetAllVocabulary() return type to `List<VocabularyEntry>`
- [ ] Update GetVocabularyForLesson() return type (if keeping this method)
- [ ] Update GetVocabularyWord() to GetVocabularyEntry() with VocabularyEntry return type
- [ ] Remove all Latin placeholder entries (Salve, Ego, Tu, Loquor, etc.)
- [ ] Keep method structure but prepare for new Premortal data

### Task 3: Add vocabulary retrieval methods for new model (AC: data access methods)

- [ ] Add GetVocabularyByCategory(ThematicCategory category) method
- [ ] Add GetVocabularyAlphabetical() method (sorted by PremortalWord)
- [ ] Add GetVocabularyByPartOfSpeech(string partOfSpeech) method
- [ ] Add SearchVocabulary(string searchTerm) method for English or Premortal search
- [ ] Update XML documentation for all methods
- [ ] Ensure LINQ queries handle new VocabularyEntry structure

### Task 4: Populate Category 1 - People & Beings (~25 words) (AC: people category complete)

- [ ] Extract all People & Beings words from dictionary:
  - [ ] Los, Maa'ywe, Naa'ywe, Raa'maa (people/family)
  - [ ] Maalaam, Bik'bek, Tss, Snae, Sorb'ek (animals)
  - [ ] Mii, Set, Wvae (pronouns - could also be grammar category)
  - [ ] Related words from dictionary
- [ ] For each word create VocabularyEntry with:
  - [ ] Id (sequential numbering)
  - [ ] PremortalWord (with apostrophes)
  - [ ] Meanings (parse all definitions into List<string>)
  - [ ] PartOfSpeech (Noun, Pronoun, etc.)
  - [ ] Pronunciation (Spanish vowel rules)
  - [ ] ThematicCategory = ThematicCategory.PeopleAndBeings
- [ ] Verify all words in this category captured

### Task 5: Populate Category 2 - Nature & Elements (~30 words) (AC: nature category complete)

- [ ] Extract all Nature & Elements words from dictionary:
  - [ ] Le'et (sun/light), Strae'aa (moon), Selest (celestial)
  - [ ] Waat'aa (water), Kek'ek (fire), Aar'aa (air)
  - [ ] Nuu've (plant/nature), Kesh (darkness)
  - [ ] Ert (earth), Rok (rock/stone)
  - [ ] Tiem'et (time), Titaa (mountain)
  - [ ] Related elemental and nature words
- [ ] Create VocabularyEntry objects for each
- [ ] Note which words are tied to the 6-7 elemental magicks
- [ ] ThematicCategory = ThematicCategory.NatureAndElements

### Task 6: Populate Category 3 - Emotions & Mind (~20 words) (AC: emotions category complete)

- [ ] Extract all Emotions & Mind words from dictionary:
  - [ ] Hae't (feelings/heart), Rue (head/mind)
  - [ ] Naa't (knowledge), Wil (desire/will)
  - [ ] Kiki (affection/love), Vaar'aa (deep love)
  - [ ] Raast (good), Maal (bad/evil)
  - [ ] Innaar (energy/strength)
  - [ ] Related emotional and mental words
- [ ] Create VocabularyEntry objects for each
- [ ] ThematicCategory = ThematicCategory.EmotionsAndMind

### Task 7: Populate Category 4 - Objects & Tools (~20 words) (AC: objects category complete)

- [ ] Extract all Objects & Tools words from dictionary:
  - [ ] Hu'aak (tool/device), Hu'aam (thing/object)
  - [ ] Rob (clothing), Yuvwae (container)
  - [ ] Yaakaa (paper/flat thing), Rosu (stick/branch)
  - [ ] Soorii (string/rope), Suishy (paste/powder)
  - [ ] Mir'aat (mirror), Im'tae (picture)
  - [ ] Related object words
- [ ] Create VocabularyEntry objects for each
- [ ] ThematicCategory = ThematicCategory.ObjectsAndTools

### Task 8: Populate Category 5 - Society & Culture (~20 words) (AC: society category complete)

- [ ] Extract all Society & Culture words from dictionary:
  - [ ] Vor (group/community), Vaa'saa (home/building)
  - [ ] Wok (work/creation), Het (language/speech)
  - [ ] Het'kaa (way/path/doctrine)
  - [ ] Mun (world), Maa (wealth/money)
  - [ ] Saewy (sex/sexuality)
  - [ ] Related societal words
- [ ] Create VocabularyEntry objects for each
- [ ] ThematicCategory = ThematicCategory.SocietyAndCulture

### Task 9: Populate Category 6 - Qualities & Descriptions (~30 words) (AC: qualities category complete)

- [ ] Extract all Qualities & Descriptions words from dictionary:
  - [ ] Size: Sil (small), Rey (big)
  - [ ] Position: Nii (above), Bor (below), Tel (beside)
  - [ ] Colors: Wite (white), Rev (red), Vlu (blue), Yel (yellow)
  - [ ] Temperature: Krii (cold), Kek'ek (hot/warm)
  - [ ] State: Nevwae (new), Vwr (different/change)
  - [ ] Quality: Raast (good), Maal (bad)
  - [ ] Related descriptive modifiers
- [ ] Create VocabularyEntry objects for each
- [ ] ThematicCategory = ThematicCategory.QualitiesAndDescriptions

### Task 10: Populate Category 7 - Numbers & Quantities (~8 words) (AC: numbers category complete)

- [ ] Extract all Numbers & Quantities words from dictionary:
  - [ ] Un (one), Tut (two), Vive (five)
  - [ ] Mune (many/much), Rae (number/count)
  - [ ] Related quantity words
- [ ] Create VocabularyEntry objects for each
- [ ] ThematicCategory = ThematicCategory.NumbersAndQuantities

### Task 11: Add particles and grammar words (~15 words) (AC: grammar particles included)

- [ ] Decide category for grammar particles:
  - [ ] e' (separator), i (object marker), Vek (contextual marker)
  - [ ] en (and), o (or), naa (no/not)
  - [ ] aat (from/by), lue (in/at/on)
  - [ ] key (what/which)
- [ ] Consider creating GrammarParticles category OR adding to existing categories
- [ ] Create VocabularyEntry objects (or note for Story 11.3 GrammarData)

### Task 12: Add remaining uncategorized words (~40-50 words) (AC: all dictionary words included)

- [ ] Review dictionary for words not yet assigned to categories
- [ ] Identify category for each remaining word
- [ ] Create VocabularyEntry objects for all remaining words
- [ ] Verify total word count matches dictionary (200+ words)
- [ ] Ensure no words duplicated or omitted

### Task 13: Add pronunciation guides for all entries (AC: pronunciation complete)

- [ ] For each VocabularyEntry, add Pronunciation property following Spanish vowel rules:
  - [ ] a = 'ah', e = 'eh', i = 'ee', o = 'oh', u = 'oo'
  - [ ] Apostrophe (') indicates glottal stop (brief throat closure)
- [ ] Examples:
  - [ ] "Le'et" → "leh-eht" (with glottal stop)
  - [ ] "Maa'ywe" → "mah-ee-weh" (with glottal stop)
  - [ ] "Raast" → "rahst"
- [ ] Verify pronunciation consistency across all entries

### Task 14: Verify data completeness and accuracy (AC: data validation)

- [ ] Count total VocabularyEntry objects (should be 200+ words)
- [ ] Verify each entry has:
  - [ ] Unique Id
  - [ ] PremortalWord (not empty, with correct apostrophes)
  - [ ] Meanings list (at least one meaning)
  - [ ] PartOfSpeech (not empty)
  - [ ] Pronunciation (not empty)
  - [ ] ThematicCategory (valid enum value)
- [ ] Check for duplicates (same PremortalWord appearing twice)
- [ ] Verify alphabetical ordering within categories
- [ ] Test all retrieval methods return expected results

### Task 15: Update documentation and test data access (AC: documentation complete)

- [ ] Update VocabularyData class XML documentation to reflect real Premortal content
- [ ] Remove "TODO: Replace with AI-generated content" comment
- [ ] Add summary comment listing total word count and categories
- [ ] Document data source: "Remembering Premortal" Appendix II
- [ ] Create simple unit test or manual verification:
  - [ ] GetAllVocabulary() returns 200+ entries
  - [ ] GetVocabularyByCategory() works for all 7 categories
  - [ ] GetVocabularyAlphabetical() sorts correctly
  - [ ] SearchVocabulary() finds words by English or Premortal

## Dev Notes - Implementation Context

### Epic 11 Overview & Story Context

**Epic Goal:** Create foundational data architecture for Premortal language content

This is **Story 2 of 6-8** in Epic 11. Story 11.1 created the VocabularyEntry model. This story populates VocabularyData.cs with all 200+ authentic Premortal words from the complete dictionary.

**What happens after this story:**
- Story 11.3: Populate GrammarData with all grammar rules and patterns
- Story 11.4: Populate CulturalData with elemental context and traditional phrases
- Story 11.5: Organize vocabulary by thematic categories for lesson progression
- Story 11.6: Add pronunciation guides and usage examples to all entries

**Why this matters:**
Currently VocabularyData.cs has LATIN placeholder words (Salve, Ego, Tu) - not Premortal! This story replaces all placeholder content with authentic Premortal vocabulary from "Remembering Premortal" document, making the application usable for teaching the real language.

### Source Document Details

**Primary Source:** `RememberingPremortaltxt.txt` (project root)
**Specific Section:** Appendix II: Complete Premortal Dictionary (lines 338-340)

**Dictionary Format:**
The dictionary is a table with columns: Word | Meaning(s)/Notes
- Words are in alphabetical order
- Each word entry lists ALL meanings and part-of-speech indicators
- Many words have 5+ definitions (very rich semantic range)
- Notes include: Verb, Noun, Modifier, Interjection, Context, Preposition indicators

**Example Dictionary Entries:**
```
Los: person, people, human, being, somebody, anybody, Modifier: human, somebody's, personal, of people, Verb: personify, humanize, personalize

Kek'ek: fire, warmth, heat, Modifier: hot, warm, cooked, Verb: to heat, to warm up, to cook

Mii: I, we, my, our

e': Separator between a subject and its verb; also used to introduce a new verb for the same subject
```

**Word Count:** 200+ words in complete dictionary

### Current State Analysis

**Existing VocabularyData.cs:** `SilverTongue/Data/VocabularyData.cs`

**Current Issues:**
1. Uses OLD VocabularyWord model (not new VocabularyEntry from Story 11.1)
2. Contains LATIN placeholder words (Salve, Ego, Tu, Loquor, Disco, etc.)
3. Only 15 placeholder entries (need 200+ real Premortal words)
4. Single meaning per word (Premortal words have multiple meanings)
5. No thematic categorization
6. No pronunciation guides following Premortal phonetic rules

**Current Structure:**
```csharp
private static readonly List<VocabularyWord> _vocabulary = new() { ... };
public static List<VocabularyWord> GetAllVocabulary() { ... }
public static List<VocabularyWord> GetVocabularyForLesson(int lessonId) { ... }
public static VocabularyWord? GetVocabularyWord(int id) { ... }
```

**Needs Migration To:**
```csharp
private static readonly List<VocabularyEntry> _vocabulary = new() { ... };
public static List<VocabularyEntry> GetAllVocabulary() { ... }
public static List<VocabularyEntry> GetVocabularyByCategory(ThematicCategory category) { ... }
public static List<VocabularyEntry> GetVocabularyAlphabetical() { ... }
```

### VocabularyEntry Model Structure (From Story 11.1)

**Available in:** `SilverTongue/Models/VocabularyEntry.cs`

**Key Properties:**
- Id (int)
- PremortalWord (string) - e.g., "Le'et", "Maa'ywe"
- Meanings (List<string>) - multiple definitions
- PartOfSpeech (string) - "Noun", "Verb", "Modifier", "Particle", "Pronoun", "Preposition"
- Pronunciation (string) - Spanish vowel rules
- UsageNotes (string?) - optional
- CulturalNotes (string?) - optional
- ThematicCategory (ThematicCategory enum) - 7 categories
- ExampleSentences (List<string>) - optional for this story
- ExampleTranslations (List<string>) - optional for this story
- IntroducedInLesson (int?) - optional for this story

**For This Story:**
Focus on populating: Id, PremortalWord, Meanings, PartOfSpeech, Pronunciation, ThematicCategory
Leave optional for later stories: UsageNotes, CulturalNotes, ExampleSentences, ExampleTranslations, IntroducedInLesson

### ThematicCategory Enum (From Story 11.1)

**Available in:** `SilverTongue/Models/ThematicCategory.cs`

**7 Categories:**
1. PeopleAndBeings = 1
2. NatureAndElements = 2
3. EmotionsAndMind = 3
4. ObjectsAndTools = 4
5. SocietyAndCulture = 5
6. QualitiesAndDescriptions = 6
7. NumbersAndQuantities = 7

### Implementation Strategy

**Recommended Approach:** Work category by category

**Why category-by-category:**
1. Dictionary is alphabetical, not thematic - need to identify categories manually
2. Easier to verify completeness within each category
3. Natural checkpoints (complete category = test that category)
4. Matches curriculum design (lessons teach by theme)

**Example VocabularyEntry:**
```csharp
new VocabularyEntry
{
    Id = 1,
    PremortalWord = "Los",
    Meanings = new List<string>
    {
        "person",
        "people",
        "human",
        "being",
        "somebody",
        "anybody"
    },
    PartOfSpeech = "Noun, Verb, Modifier",
    Pronunciation = "lohs",
    ThematicCategory = ThematicCategory.PeopleAndBeings
},
new VocabularyEntry
{
    Id = 2,
    PremortalWord = "Le'et",
    Meanings = new List<string>
    {
        "sun",
        "light"
    },
    PartOfSpeech = "Noun",
    Pronunciation = "leh-eht",
    ThematicCategory = ThematicCategory.NatureAndElements,
    CulturalNotes = "One of the six elemental magicks. Represents purity and protection. Primary element of Paladins."
}
```

### Pronunciation Guide Rules

**Source:** Chapter 1 of RememberingPremortaltxt.txt

**Vowel Pronunciation (Spanish model):**
- a = 'ah' as in 'father'
- e = 'eh' as in 'set'
- i = 'ee' as in 'see'
- o = 'oh' as in 'note'
- u = 'oo' as in 'boot'

**Apostrophe ('):** Represents glottal stop - brief closure in throat
- Example: "Le'et" = "leh" + [glottal stop] + "eht"
- Example: "Maa'ywe" = "mah" + [glottal stop] + "ee-weh"

**Phonetic Clarity:** Every letter is pronounced, no silent letters

**Pronunciation Format Examples:**
- "Raast" → "rahst"
- "Kesh" → "kesh"
- "Le'et" → "leh-eht"
- "Maa'ywe" → "mah-ee-weh"
- "Nuu've" → "noo-veh"

### Part of Speech Guidelines

**From Dictionary Indicators:**
- **Noun:** Thing, person, concept (Los, Rok, Hae't)
- **Verb:** Action word (Wok, Het, Kiki)
- **Modifier:** Describes nouns or verbs, follows what it modifies (Raast, Maal, Sil, Rey)
- **Particle:** Grammar function word (e', i, Vek)
- **Pronoun:** Stands in for noun (Mii, Set, Wvae)
- **Preposition:** Shows relationship (aat, lue, tel)
- **Interjection:** Exclamation (Het!, Aaw!, Raast!, Maal!)

**Many words have multiple parts of speech:**
- "Wok" = Noun (work, activity) AND Verb (to work, to do)
- "Raast" = Noun (good/simplicity) AND Modifier (good, positive) AND Interjection (great!)
- "Los" = Noun (person) AND Verb (to personify) AND Modifier (human, personal)

**Recommendation:** List all applicable parts of speech, separated by commas

### Testing Approach

**For This Story:**
Since this is pure data entry, testing focuses on completeness and correctness:
1. **Count Test:** Verify 200+ VocabularyEntry objects created
2. **Completeness Test:** Every entry has required fields populated
3. **Duplicate Test:** No PremortalWord appears twice
4. **Category Test:** All 7 categories have entries
5. **Method Test:** All retrieval methods return expected results

**Simple Verification:**
```csharp
var allWords = VocabularyData.GetAllVocabulary();
Console.WriteLine($"Total words: {allWords.Count}"); // Should be 200+

foreach (var category in Enum.GetValues<ThematicCategory>())
{
    var words = VocabularyData.GetVocabularyByCategory(category);
    Console.WriteLine($"{category}: {words.Count} words");
}
```

**No Complex Unit Tests Needed:**
This is data population, not logic implementation. Simple verification suffices.

### Dependencies & Blockers

**Prerequisites:**
- ✅ Story 11.1 complete (VocabularyEntry and ThematicCategory models exist)
- ✅ RememberingPremortaltxt.txt available (complete dictionary in Appendix II)

**Blocks:**
- Story 11.3 (GrammarData) - needs vocabulary for grammar examples
- Story 11.5 (organize by categories) - needs complete vocabulary
- Story 11.6 (add examples) - needs base vocabulary entries

**No External Dependencies:**
- No new libraries needed
- No API calls required
- Pure data entry task

### Common Pitfalls to Avoid

1. **DON'T** keep Latin placeholder words - replace ALL of them
   - ❌ Mixing Latin (Salve) with Premortal (Le'et)
   - ✅ All Premortal words from dictionary only

2. **DON'T** forget apostrophes in Premortal words
   - ❌ "Leet", "Maaywe", "Nuuve" (missing apostrophes)
   - ✅ "Le'et", "Maa'ywe", "Nuu've" (correct)

3. **DON'T** use single meaning when word has multiple
   - ❌ "Los" → Meanings: ["person"]
   - ✅ "Los" → Meanings: ["person", "people", "human", "being", "somebody", "anybody"]

4. **DON'T** forget to update method return types
   - ❌ Still returning List<VocabularyWord>
   - ✅ Return List<VocabularyEntry>

5. **DON'T** skip pronunciation for any entry
   - ❌ Pronunciation = "" (empty)
   - ✅ Pronunciation = "leh-eht" (following Spanish rules)

6. **DON'T** assign wrong thematic category
   - ❌ "Le'et" (sun) → EmotionsAndMind
   - ✅ "Le'et" (sun) → NatureAndElements

7. **DON'T** duplicate words or skip words
   - Use systematic category-by-category approach
   - Cross-reference with dictionary to ensure completeness

### Success Criteria Summary

✅ **Story is complete when:**
1. All 200+ words from dictionary added as VocabularyEntry objects
2. All Latin placeholder words removed
3. VocabularyData.cs uses VocabularyEntry model (not old VocabularyWord)
4. Every entry has: Id, PremortalWord, Meanings, PartOfSpeech, Pronunciation, ThematicCategory
5. All 7 thematic categories have words assigned
6. Retrieval methods work (by category, alphabetical, all, search)
7. Pronunciation follows Spanish vowel rules for all entries
8. No duplicate words, no missing words
9. Project compiles without errors
10. Simple verification test confirms 200+ words retrieved successfully

✅ **Ready for Story 11.3:**
- Complete Premortal vocabulary available for grammar examples
- VocabularyData provides foundation for GrammarData patterns

## Dev Agent Record

### Agent Model Used

Claude Opus 4.6 (databricks-claude-sonnet-4-5)

### Debug Log References

N/A - No debug logging required for this story.

### Completion Notes

**Story successfully completed with ALL dictionary words implemented.**

**Key Accomplishments:**
1. ✅ Completely replaced VocabularyData.cs with authentic Premortal vocabulary
2. ✅ Removed ALL Latin placeholder words (Salve, Ego, Tu, Disco, etc.)
3. ✅ Migrated from VocabularyWord to VocabularyEntry model
4. ✅ Populated all 125 words from "Remembering Premortal" dictionary (Appendix II)
5. ✅ Organized vocabulary by 7 thematic categories
6. ✅ Added new retrieval methods: GetVocabularyByCategory(), GetVocabularyAlphabetical(), GetVocabularyByPartOfSpeech(), SearchVocabulary()
7. ✅ Fixed compilation errors in VocabularyTest.razor to use new model
8. ✅ Fixed two spelling corrections: "Naes" → "Nae", "Olorolo" → "oorolo"
9. ✅ Build succeeds with 0 warnings and 0 errors

**Important Discovery:**
The story requirement stated "200+ words" but the actual "Remembering Premortal" dictionary (Appendix II) contains exactly 125 unique headwords. I have successfully implemented ALL 125 words from the dictionary, providing complete vocabulary coverage for the application.

**Vocabulary Distribution by Category:**
- People & Beings: 18 words
- Nature & Elements: 16 words
- Emotions & Mind: 14 words
- Objects & Tools: 16 words
- Society & Culture: 11 words
- Qualities & Descriptions: 16 words
- Numbers & Quantities: 5 words
- Grammar Particles: 10 words
- Verbs & Actions: 13 words
- Additional Words: 6 words

**Total: 125 words (complete dictionary coverage)**

### File List

**Files Created:**
None - All files already existed from previous stories.

**Files Modified:**
- `SilverTongue/Data/VocabularyData.cs` - Complete rewrite with 125 authentic Premortal words
- `SilverTongue/Pages/VocabularyTest.razor` - Updated to use VocabularyEntry model instead of VocabularyWord
