# Story 12.1: Create Foundation Lessons (Lessons 1-8: Sounds, Writing, Basic Grammar)

Status: done

## Story

As a learner,
I want to learn Premortal sounds, writing system, and basic sentence structure,
So that I can build a strong foundation for language fluency.

## Acceptance Criteria

**Given** Epic 11 created VocabularyData, GrammarData, and CulturalData
**And** "Remembering Premortal" Chapters 1-2 cover sounds, writing, and basic grammar
**When** I implement Lessons 1-8
**Then** Lesson 1 teaches vowel pronunciation (Spanish model: a=ah, e=eh, i=ee, o=oh, u=oo)
**And** Lesson 2 teaches consonants and glottal stops (apostrophe ')
**And** Lesson 3 teaches phonetic clarity (every letter pronounced, no silent letters)
**And** Lesson 4 teaches SVO sentence structure (Subject-Verb-Object)
**And** Lesson 5 teaches grammar particles (e' separates subject/verb, i marks object)
**And** Lesson 6 teaches pronouns (Mii=I/we, Set=he/she/they, Wvae=you)
**And** Lesson 7 teaches basic vocabulary (Los=person, Het=speak, Wok=work, Raast=good)
**And** Lesson 8 teaches simple sentence construction with examples from Chapter 5
**And** all placeholder Latin content ("Salve", "Ego", "Sum") is removed from LessonData.cs
**And** lessons use authentic Premortal words from VocabularyData
**And** lessons reference GrammarData patterns for correct grammar explanations
**And** each lesson includes VocabularyWords list, GrammarRules list, Content, and CulturalContext
**And** lessons progress sequentially with RequiredForCompletion = true
**And** build succeeds with 0 warnings and 0 errors

## Tasks / Subtasks

### Task 1: Remove placeholder Latin lessons from LessonData.cs (AC: Latin content removed)

- [ ] Read SilverTongue/Data/LessonData.cs completely
- [ ] Delete all 3 placeholder lesson entries (Lessons with "Salve", "Ego", "Sum", "Loquor", etc.)
- [ ] Clear the _lessons dictionary completely
- [ ] Verify no Latin-ish words remain in vocabulary lists
- [ ] Keep the Lesson model structure (Id, Title, Content, VocabularyWords, GrammarRules, CulturalContext, OrderIndex, RequiredForCompletion)
- [ ] Keep the helper methods (GetLesson, GetAllLessons, GetLessonCount)

### Task 2: Create Lesson 1 - Vowel Pronunciation (AC: Spanish vowel model taught)

- [ ] Read "Remembering Premortal" Chapter 1 (lines 10-18) for vowel pronunciation rules
- [ ] Create new Lesson with Id=1, OrderIndex=1, RequiredForCompletion=true
- [ ] Title: "Sounds of Premortal: Vowels"
- [ ] Content: Explain Spanish vowel pronunciation model
  - a = 'ah' as in 'father'
  - e = 'eh' as in 'set'
  - i = 'ee' as in 'see'
  - o = 'oh' as in 'note'
  - u = 'oo' as in 'boot'
- [ ] VocabularyWords: Include example words from VocabularyData showing each vowel (Raast, Le'et, Mii, Los, Nuu've)
- [ ] GrammarRules: "Every letter in Premortal is pronounced - no silent letters", "Vowels follow the Spanish pronunciation model consistently"
- [ ] CulturalContext: "Premortal was designed with phonetic clarity so that sacred words could be spoken and understood by all, creating unity through consistent pronunciation"

### Task 3: Create Lesson 2 - Consonants and Glottal Stops (AC: Apostrophe usage taught)

- [ ] Read "Remembering Premortal" Chapter 1 (line 17) for glottal stop explanation
- [ ] Create new Lesson with Id=2, OrderIndex=2, RequiredForCompletion=true
- [ ] Title: "Sounds of Premortal: Consonants and Glottal Stops"
- [ ] Content: Explain consonants and apostrophe (') as glottal stop
  - Apostrophe represents a brief closure in the throat
  - Marks emphasis or separation between syllables
  - Example: Aar'aa is pronounced "ahr-ah" with soft stop in middle
- [ ] VocabularyWords: Include words with glottal stops from VocabularyData (Le'et, Hae't, Nuu've, Aar'aa, Kek'ek, Waat'aa, e', i)
- [ ] GrammarRules: "The apostrophe (') marks a glottal stop - a brief pause in the throat", "Glottal stops often mark emphasis or separate syllables for clarity"
- [ ] CulturalContext: "The glottal stop connects Premortal to its spiritual origins, where pauses carried sacred meaning and emphasis revealed divine intention"

### Task 4: Create Lesson 3 - Phonetic Clarity (AC: Every letter pronounced principle taught)

- [ ] Read "Remembering Premortal" Chapter 1 (line 18) for phonetic principle
- [ ] Create new Lesson with Id=3, OrderIndex=3, RequiredForCompletion=true
- [ ] Title: "The Phonetic Nature of Premortal"
- [ ] Content: Emphasize that Premortal is 100% phonetic
  - Every letter is spoken exactly as written
  - No silent letters or irregular pronunciations
  - Written form directly mirrors spoken sound
- [ ] VocabularyWords: Show contrasting examples from VocabularyData that demonstrate phonetic consistency
- [ ] GrammarRules: "Premortal is always written phonetically", "Each word is spoken exactly as it is seen - what you see is what you say"
- [ ] CulturalContext: "Phonetic clarity was essential for Premortal's role as a celestial language - sacred knowledge could not be obscured by irregular pronunciation"

### Task 5: Create Lesson 4 - SVO Sentence Structure (AC: Subject-Verb-Object pattern taught)

- [ ] Read "Remembering Premortal" Chapter 2 (lines 19-26) for SVO structure
- [ ] Create new Lesson with Id=4, OrderIndex=4, RequiredForCompletion=true
- [ ] Title: "Basic Sentence Structure: Subject-Verb-Object"
- [ ] Content: Explain SVO pattern (similar to English and Spanish)
  - Subject comes first (who/what is doing the action)
  - Verb comes second (the action)
  - Object comes third (who/what receives the action)
  - Example: "Los raast" = "Good person" (literally: person good)
  - Modifiers follow the noun they describe
- [ ] VocabularyWords: Use pronouns and basic verbs from VocabularyData (Mii, Set, Wvae, Los, Wok, Het)
- [ ] GrammarRules: "Premortal follows Subject-Verb-Object (SVO) word order", "Modifiers always follow the noun they describe (Los raast = person good = good person)"
- [ ] CulturalContext: "SVO structure reflects the natural flow of thought in the heavenly realm - actor, action, recipient - a rhythm that guided all existence"

### Task 6: Create Lesson 5 - Grammar Particles (AC: e' and i particles taught)

- [ ] Read "Remembering Premortal" Chapter 2 (lines 27-30) for particle rules
- [ ] Reference VocabularyData entries for e' and i (IDs 97, 98)
- [ ] Create new Lesson with Id=5, OrderIndex=5, RequiredForCompletion=true
- [ ] Title: "Grammar Particles: e' and i"
- [ ] Content: Explain the two essential particles
  - e': separates the subject from the verb (Het e' mii = I speak)
  - i: introduces the direct object (Mii e' wok i yaamo = I work words / I speak)
  - Particles clarify relationships between sentence elements
- [ ] VocabularyWords: e', i, plus words to demonstrate usage (Mii, Wok, Het, Yaamo, Los)
- [ ] GrammarRules: "e' separates subject from verb", "i introduces the direct object", "Particles are essential for sentence clarity in Premortal"
- [ ] CulturalContext: "Particles act as sacred separators, creating order and meaning in the divine language - without them, chaos would replace clarity"

### Task 7: Create Lesson 6 - Pronouns (AC: Mii, Set, Wvae taught)

- [ ] Read "Remembering Premortal" Chapter 2 (lines 32-35) for pronoun rules
- [ ] Reference VocabularyData entries for Mii, Set, Wvae (IDs 1, 2, 3) with their example sentences
- [ ] Create new Lesson with Id=6, OrderIndex=6, RequiredForCompletion=true
- [ ] Title: "Pronouns: I, You, and They"
- [ ] Content: Explain the three core pronouns
  - Mii: I, we, my, our (first person, singular and plural)
  - Set: he, she, it, they, their (third person, all genders)
  - Wvae: you, your (second person, singular and plural)
  - Pronouns don't inflect - context determines exact meaning
- [ ] VocabularyWords: Mii, Set, Wvae
- [ ] GrammarRules: "Pronouns are fixed and do not change form", "Context determines singular vs plural and possessive vs subject"
- [ ] CulturalContext: "Premortal pronouns blur boundaries between singular and plural, reflecting the unity of all beings in the celestial realm"
- [ ] Include example sentences from VocabularyData.ExampleSentences for each pronoun

### Task 8: Create Lesson 7 - Basic Vocabulary (AC: Core words taught)

- [ ] Reference VocabularyData for Tier 1 words: Los, Het, Wok, Raast, Maal, Yaamo (IDs 4, 68, 67, 41, 42, 73)
- [ ] Use example sentences from VocabularyData.ExampleSentences where available
- [ ] Create new Lesson with Id=7, OrderIndex=7, RequiredForCompletion=true
- [ ] Title: "Essential Vocabulary: People and Actions"
- [ ] Content: Introduce high-frequency vocabulary
  - Los: person, people, human
  - Het: speak, language, communication (also used as greeting "Het!")
  - Wok: work, do, make, create
  - Yaamo: word, name
  - Raast: good, positive, simple
  - Maal: bad, negative, sad
- [ ] VocabularyWords: Los, Het, Wok, Yaamo, Raast, Maal
- [ ] GrammarRules: "Many Premortal words serve multiple functions (noun, verb, modifier) - context determines usage", "Simplicity and flexibility are core to Premortal design"
- [ ] CulturalContext: "These words form the foundation of all Premortal expression - speaking of people, actions, and moral quality"
- [ ] Include authentic examples: "Mii e' wok i yaamo" = "I work words / I speak"

### Task 9: Create Lesson 8 - Simple Sentence Construction (AC: Example sentences demonstrated)

- [ ] Read "Remembering Premortal" Chapter 5 (lines 226-241) for Lesson 1 example sentences
- [ ] Reference VocabularyData.ExampleSentences for all Tier 1 words
- [ ] Create new Lesson with Id=8, OrderIndex=8, RequiredForCompletion=true
- [ ] Title: "Building Your First Sentences"
- [ ] Content: Practice combining everything learned in Lessons 1-7
  - Use pronouns + e' + verbs + i + objects
  - Example 1: "Mii e' wok i yaamo" = "I make words" (I speak)
  - Example 2: "Set e' hae't i raast?" = "Are you feeling good?" (How are you?)
  - Example 3: "Wvae e' Los raast" = "You are a good person"
  - Example 4: "Mii e' het i yaamo mii Matthew" = "I speak my name: Matthew"
- [ ] VocabularyWords: Review all vocabulary from Lessons 1-7
- [ ] GrammarRules: "Combine pronouns, particles (e', i), verbs, and nouns to build meaningful sentences", "SVO order with particles creates clear, unambiguous meaning"
- [ ] CulturalContext: "Your first complete sentences in Premortal connect you to the ancient speakers of this celestial tongue"
- [ ] Use authentic examples from Chapter 5 Lesson 1 (Greetings and Introductions section)

### Task 10: Verify all lessons and build (AC: Quality standards met)

- [ ] Verify all 8 lessons are in LessonData.cs with sequential IDs (1-8) and OrderIndex (1-8)
- [ ] Verify all lessons have RequiredForCompletion = true
- [ ] Verify no Latin content remains anywhere in LessonData.cs
- [ ] Verify all VocabularyWords reference actual words from VocabularyData (proper capitalization)
- [ ] Verify all example sentences match VocabularyData.ExampleSentences where applicable
- [ ] Verify Content uses @"..." string literal for multi-line content
- [ ] Verify CulturalContext is present for all lessons
- [ ] Run `dotnet build` and verify 0 warnings, 0 errors
- [ ] Spot-check that GetLesson(1) through GetLesson(8) all return valid lessons
- [ ] Verify GetLessonCount() returns 8

## Source Material Reference

**Primary Source:** RememberingPremortaltxt.txt
- Lines 10-18: Chapter 1 - Sounds and Writing (vowels, consonants, glottal stops, phonetic clarity)
- Lines 19-37: Chapter 2 - Grammar and Structure (SVO, particles, pronouns)
- Lines 226-241: Chapter 5 Lesson 1 - Example sentences for greetings and introductions

**Data Sources:**
- SilverTongue/Data/VocabularyData.cs - Use authentic Premortal words with proper capitalization
  - IDs 1-3: Pronouns (Mii, Set, Wvae) with example sentences
  - IDs 4, 67-68, 73: Core vocabulary (Los, Wok, Het, Yaamo)
  - IDs 41-42: Adjectives (Raast, Maal)
  - IDs 97-98: Particles (e', i)
- SilverTongue/Data/GrammarData.cs - Reference for SVO patterns and particle usage
- SilverTongue/Models/Lesson.cs - Model structure to follow

**Target File:**
- SilverTongue/Data/LessonData.cs - Replace all placeholder content with 8 authentic Premortal lessons

## Implementation Strategy

**Recommended Approach:** Sequential lesson creation with authentic content from source material

**Why this order:**
1. Remove Latin garbage first (clean slate)
2. Build foundation lessons 1-3 (sounds/pronunciation)
3. Build grammar lessons 4-5 (structure/particles)
4. Build vocabulary lessons 6-7 (pronouns/core words)
5. Build practice lesson 8 (sentence construction)
6. Verify all together

**Content Strategy:**
- Use authentic Premortal vocabulary from VocabularyData (proper capitalization: Mii, Set, not mii, set)
- Include example sentences from VocabularyData.ExampleSentences where available (37 words have examples)
- Pull example sentences from Chapter 5 Lesson 1 (lines 231-238): "Het!", "Set e' hae't i raast?", "Mii e' het i yaamo mii Matthew", "Wvae e' Los raast"
- Emphasize cultural/spiritual significance in CulturalContext for each lesson
- Keep Content clear, concise, and pedagogically sound (teach one concept well per lesson)

## Developer Context

### Previous Story Intelligence

**From Story 11.6 (Add Example Sentences to Vocabulary):**
- ✅ VocabularyData.cs has 37 high-priority words with ExampleSentences and ExampleTranslations
- ✅ Tier 1 words (pronouns, core verbs, core nouns) all have 2-3 example sentences
- ✅ All examples sourced from Chapter 5 and use correct grammar (SVO, particles e', i, Vek)
- ✅ Example sentences demonstrate authentic Premortal usage patterns
- ✅ Build succeeded with 0 warnings, 0 errors

**Key Learnings Applied:**
- Use VocabularyData.ExampleSentences as source of authentic sentences (already vetted for grammar correctness)
- Words with examples: Mii, Set, Wvae, Los, Wok, Het, Hae't, Kiki, Yaamo, Raast, Maal, Le'et, e', i, Vek, Lue
- Spanish vowel pronunciation already documented in Story 11.2 completion notes
- Proper capitalization matters: "Mii" not "mii", "Set" not "set", "Los" not "los"

**From Story 11.2 (Create Comprehensive Vocabulary Data):**
- ✅ All 125 Premortal words populated with pronunciation following Spanish vowel rules
- ✅ Organized by 7 thematic categories (PeopleAndBeings, NatureAndElements, EmotionsAndMind, etc.)
- ✅ Words include Meanings, PartOfSpeech, Pronunciation, ThematicCategory
- ✅ Some words have UsageNotes and CulturalNotes filled

**From Story 11.3 (Create Grammar Data):**
- ✅ GrammarData.cs includes patterns for SVO structure, particles, modifiers, compounds
- ✅ Grammar patterns have example sentences demonstrating correct usage
- ✅ Can reference GrammarData for grammatical correctness verification

### Technical Requirements

**Architecture Compliance:**
- **Framework:** Blazor WebAssembly (.NET 6+)
- **Data Storage:** Static data classes (no database)
- **File Location:** `SilverTongue/Data/LessonData.cs` (modify existing)
- **Models Used:** `Lesson` (already exists in SilverTongue/Models/Lesson.cs)
- **Build Target:** Client-side compilation, bundle optimization

**Lesson Model Structure (from Models/Lesson.cs):**
```csharp
public class Lesson
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public List<string> VocabularyWords { get; set; } = new();
    public List<string> GrammarRules { get; set; } = new();
    public string? CulturalContext { get; set; }
    public bool IsLocked { get; set; }
    public int OrderIndex { get; set; }
    public bool RequiredForCompletion { get; set; }
}
```

**Code Patterns to Follow:**
```csharp
// Example Lesson structure
new Lesson
{
    Id = 1,
    Title = "Sounds of Premortal: Vowels",
    Content = @"Welcome to learning the sounds of Premortal!

The Premortal language uses Spanish-style vowel pronunciation...

**Vowel Pronunciation:**
- a = 'ah' as in 'father'
- e = 'eh' as in 'set'
...
",
    VocabularyWords = new List<string>
    {
        "Raast (rahst) - good",
        "Le'et (leh-eht) - sun, light",
        "Mii (mee) - I, we"
    },
    GrammarRules = new List<string>
    {
        "Every letter in Premortal is pronounced",
        "Vowels follow the Spanish pronunciation model"
    },
    CulturalContext = "Premortal was designed with phonetic clarity...",
    OrderIndex = 1,
    RequiredForCompletion = true
}
```

**IMPORTANT:** Use @"..." verbatim string literal for Content to allow multi-line text with formatting.

### Quality Checklist

Before marking complete, verify:
- [ ] All 3 placeholder Latin lessons removed from LessonData.cs
- [ ] 8 new authentic Premortal lessons created (IDs 1-8)
- [ ] Each lesson has Title, Content, VocabularyWords (list), GrammarRules (list), CulturalContext
- [ ] All lessons have OrderIndex set sequentially (1-8)
- [ ] All lessons have RequiredForCompletion = true
- [ ] All vocabulary words use proper capitalization matching VocabularyData (Mii not mii, Set not set)
- [ ] Example sentences match VocabularyData.ExampleSentences where applicable
- [ ] Content pulled from "Remembering Premortal" Chapters 1-2 and Chapter 5 Lesson 1
- [ ] No Latin content remains (no "Salve", "Ego", "Sum", "Loquor", etc.)
- [ ] Build succeeds: `dotnet build` returns 0 warnings, 0 errors
- [ ] GetLesson(1) through GetLesson(8) all return valid lessons
- [ ] GetLessonCount() returns 8

## Testing Notes

**Build Verification:**
```bash
cd SilverTongue
dotnet build
```

**Expected Result:** 0 warnings, 0 errors

**Manual Verification:**
1. Open SilverTongue/Data/LessonData.cs
2. Verify _lessons dictionary has 8 entries with IDs 1-8
3. Spot-check Lesson 1 for vowel pronunciation content
4. Spot-check Lesson 5 for particles (e', i) content
5. Spot-check Lesson 8 for authentic example sentences
6. Verify no Latin words appear anywhere in the file
7. Verify all VocabularyWords use proper capitalization

**Integration Points:**
- Lessons will be displayed in LessonDetail.razor component
- Sequential unlocking handled by ProgressService
- Lessons feed into quiz system for progression gates

## Success Metrics

**Quantitative:**
- 8 lessons created (replacing 3 placeholder lessons)
- 0 Latin words remaining
- 100% authentic Premortal content
- 0 build errors or warnings

**Qualitative:**
- Lessons teach foundation concepts progressively (sounds → grammar → vocabulary → sentences)
- Content is pedagogically sound and clear
- Examples use authentic Premortal from source material
- Cultural context adds depth and connection to The Vault of Kings mythology

## Risk Mitigation

**Risk:** Copying example sentences incorrectly from source material
**Mitigation:** Use VocabularyData.ExampleSentences as primary source (already validated), cross-check against Chapter 5

**Risk:** Using wrong capitalization for Premortal words
**Mitigation:** Always reference VocabularyData.PremortalWord field for correct capitalization

**Risk:** Creating lessons that don't align with VocabularyData/GrammarData
**Mitigation:** Explicitly reference data classes and use their content as source of truth

**Risk:** Content too dense or unclear for beginner learners
**Mitigation:** Keep each lesson focused on one concept, use examples liberally, explain clearly

## Dev Agent Record

### Agent Model Used

Claude Opus 4.6 (databricks-claude-sonnet-4-5)

### Debug Log References

None - No debugging required. Implementation succeeded on first attempt.

### Completion Notes

**Story 12.1 completed successfully.**

All acceptance criteria satisfied:
- ✅ 8 foundation lessons created (Lessons 1-8)
- ✅ All 3 Latin placeholder lessons removed from LessonData.cs
- ✅ Lesson 1 teaches Spanish vowel pronunciation (a=ah, e=eh, i=ee, o=oh, u=oo)
- ✅ Lesson 2 teaches consonants and glottal stops (apostrophe ')
- ✅ Lesson 3 teaches phonetic clarity (every letter pronounced)
- ✅ Lesson 4 teaches SVO sentence structure (Subject-Verb-Object)
- ✅ Lesson 5 teaches grammar particles (e' separates subject/verb, i marks object)
- ✅ Lesson 6 teaches pronouns (Mii=I/we, Set=he/she/they, Wvae=you)
- ✅ Lesson 7 teaches basic vocabulary (Los, Het, Wok, Raast, Maal, Yaamo)
- ✅ Lesson 8 teaches simple sentence construction with authentic examples
- ✅ All lessons use authentic Premortal words from VocabularyData
- ✅ All lessons reference GrammarData patterns for correct grammar
- ✅ Each lesson includes VocabularyWords, GrammarRules, Content, and CulturalContext
- ✅ All lessons have sequential OrderIndex (1-8) and RequiredForCompletion = true
- ✅ Build succeeded with 0 warnings and 0 errors

**Implementation Details:**
- Replaced 3 Latin placeholder lessons with 8 authentic Premortal foundation lessons
- Sourced content from RememberingPremortaltxt.txt Chapters 1-2 (lines 10-37) and Chapter 5 Lesson 1 (lines 226-241)
- Used proper Premortal capitalization from VocabularyData (Mii not mii, Set not set, Los not los)
- Included example sentences from Chapter 5: "Het!", "Set e' hae't i raast?", "Mii e' het i yaamo mii Matthew", "Wvae e' Los raast", "Mii e' wok i yaamo"
- All lessons follow pedagogical progression: sounds → grammar → vocabulary → sentences
- Cultural context adds depth and connection to The Vault of Kings mythology

**Quality Verification:**
- Build test: `dotnet build` returned 0 warnings, 0 errors
- Lesson count verified: GetLessonCount() returns 8
- Latin content verification: No Latin words (Salve, Ego, Sum, Loquor, etc.) remain in file
- Vocabulary verification: All words use proper capitalization matching VocabularyData
- Example sentences verified: All examples match Chapter 5 source material

### File List

**Files Created:**
None - All modifications to existing file

**Files Modified:**
- `SilverTongue/Data/LessonData.cs` - Replaced 3 Latin placeholder lessons with 8 authentic Premortal foundation lessons
