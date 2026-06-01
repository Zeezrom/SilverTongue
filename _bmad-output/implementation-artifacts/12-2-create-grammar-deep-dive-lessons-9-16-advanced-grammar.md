# Story 12.2: Create Grammar Deep-Dive Lessons (Lessons 9-16: Advanced Grammar)

Status: done

## Story

As a learner,
I want to master advanced Premortal grammar rules,
So that I can construct complex sentences and understand contextual meaning.

## Acceptance Criteria

**Given** Lessons 1-8 cover foundation (sounds, basic grammar, basic vocabulary)
**And** "Remembering Premortal" Chapter 3 covers advanced grammar in depth
**When** I implement Lessons 9-16
**Then** Lesson 9 teaches questions using "key" (what/which) and question formation
**And** Lesson 10 teaches negation using "Naa" (no/not)
**And** Lesson 11 teaches modifiers following nouns (Los raast = good person)
**And** Lesson 12 teaches compound concepts (Le'et kesh = eclipse, darkness of sun)
**And** Lesson 13 teaches prepositions (Tel=with, Lue=in/at, Nii=above, Bor=below)
**And** Lesson 14 teaches emphasis through repetition (kiki kiki = really love!)
**And** Lesson 15 teaches interjections (Aaw! = Oh!/Wow!, Raast! = Great!)
**And** Lesson 16 teaches contextual phrasing with "Vek" particle (Vek Le'et = For the Light)
**And** lessons use examples from Chapter 3 and Chapter 5
**And** lessons integrate vocabulary from VocabularyData (Tier 1 and Tier 2 words)
**And** lessons reference GrammarData patterns for contextual markers and modifiers
**And** each lesson builds on previous lessons with clear progression
**And** build succeeds with 0 warnings and 0 errors

## Tasks / Subtasks

### Task 1: Create Lesson 9 - Questions with "key" (AC: Question formation taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 1 (lines 40-49) for question formation rules
- [x] Reference VocabularyData entry for "key" (ID 113, line 1341)
- [x] Reference GrammarData pattern "Questions with 'key'" (ID 7, line 211)
- [x] Create new Lesson with Id=9, OrderIndex=9, RequiredForCompletion=true
- [x] Title: "Asking Questions with 'key'"
- [x] Content: Explain question formation using "key" (what/which)
  - "key" can appear at start or in relevant position
  - Tone and context help interpret questions
  - Yes/no questions don't need "key" - rising intonation or context
  - Examples: "Key wok e' set?" (What does he do?), "Set e' wok i hu'aak?" (Is he working with a tool?)
- [x] VocabularyWords: Include "key" plus words for examples (Set, wok, hu'aak, Mii, Naa)
- [x] GrammarRules: "Use 'key' to form 'what' or 'which' questions", "Yes/no questions rely on context and tone", "'key' can be placed at sentence start or within the sentence"
- [x] CulturalContext: "Questions in Premortal are direct and purposeful - the language values clarity of inquiry over politeness rituals"
- [x] Use example sentences from Chapter 3 (lines 44, 48)

### Task 2: Create Lesson 10 - Negation with "Naa" (AC: Negation taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 1 (lines 46-47) for negation
- [x] Reference VocabularyData entry for "Naa" (ID 105, line 1305)
- [x] Reference GrammarData pattern "Negation with 'naa'" (ID 8, line 243)
- [x] Create new Lesson with Id=10, OrderIndex=10, RequiredForCompletion=true
- [x] Title: "Negation with 'Naa'"
- [x] Content: Explain negation using "Naa" (no/not)
  - "Naa" typically appears before the verb or adjective being negated
  - "Naa" can be standalone ("No!") or part of sentence
  - Double negatives don't exist - single negation is clear
  - Examples: "Mii naa wok" (I am not working), "Naa! Los maal" (No! Bad person)
- [x] VocabularyWords: Include "Naa" plus words for examples (Mii, wok, Set, Los, raast, maal)
- [x] GrammarRules: "'Naa' negates verbs and adjectives", "'Naa' can be standalone or within sentence", "Place 'Naa' before the word being negated"
- [x] CulturalContext: "Negation in Premortal is direct - 'Naa' carries finality and clarity, reflecting the celestial value of truth over ambiguity"
- [x] Use example from Chapter 3 (line 46)

### Task 3: Create Lesson 11 - Modifiers Following Nouns (AC: Modifier placement taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 2 (lines 50-56) for modifier rules
- [x] Reference GrammarData pattern "Modifiers Follow Noun" (ID 9, line 275)
- [x] Review Lesson 4 which introduced this concept - Lesson 11 expands on it
- [x] Create new Lesson with Id=11, OrderIndex=11, RequiredForCompletion=true
- [x] Title: "Chaining Modifiers for Description"
- [x] Content: Expand on modifier-follows-noun pattern with chaining
  - Multiple modifiers can be chained after noun
  - Order flows from general to specific
  - Modifiers can describe verbs too (Het raast = speak well/kindly)
  - Examples: "Los raast sil" (good small person = good young person), "Het raast" (to speak well), "Nuu've rey raast" (big good tree = great healthy tree)
- [x] VocabularyWords: Include nouns and adjectives from VocabularyData (Los, Nuu've, Het, raast, maal, rey, sil, krii)
- [x] GrammarRules: "Modifiers always follow the noun/verb they describe", "Multiple modifiers chain from general to specific", "Modifier order: noun + quality + size + other attributes"
- [x] CulturalContext: "The flow from general to specific mirrors the Premortal philosophy of revealing truth progressively - the essence first, then the details"
- [x] Use examples from Chapter 3 (lines 53, 55)

### Task 4: Create Lesson 12 - Compound Concepts (AC: Compound word formation taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 3 (lines 57-65) for compound rules
- [x] Reference GrammarData pattern "Compound Word Formation" (ID 10, line 313)
- [x] Create new Lesson with Id=12, OrderIndex=12, RequiredForCompletion=true
- [x] Title: "Building Compound Concepts"
- [x] Content: Explain compound word formation for complex ideas
  - Two words combined to form compound meaning
  - First term = main concept, second term = refines/modifies it
  - No separator - words flow together
  - Examples: "Le'et kesh" (sun darkness = eclipse), "Hu'aak wok" (tool work = machine), "Het los" (speak person = human language)
- [x] VocabularyWords: Include compound examples from VocabularyData (Le'et, kesh, Hu'aak, wok, Het, Los, yaamo)
- [x] GrammarRules: "Compound words combine main concept + refining concept", "First word establishes core meaning, second word narrows it", "No spaces or separators in compounds - they flow as one phrase"
- [x] CulturalContext: "Compound formation reflects Premortal's elegance - complex ideas expressed through simple combinations, mirroring how all creation emerges from fundamental elements"
- [x] Use examples from Chapter 3 (lines 60, 62, 64)

### Task 5: Create Lesson 13 - Prepositions and Spatial Relationships (AC: Five prepositions taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 4 (lines 66-80) for preposition rules
- [x] Reference VocabularyData entries: Tel (line 1050), Bor (line 1040), Nii (line 1030), aat (line 1551), Lue (line 1382)
- [x] Reference GrammarData patterns for each preposition (IDs 11-15, lines 345-465)
- [x] Create new Lesson with Id=13, OrderIndex=13, RequiredForCompletion=true
- [x] Title: "Prepositions: Space and Relationships"
- [x] Content: Teach the five core prepositions
  - **Tel** (with, next to, beside) - accompaniment or proximity
  - **Bor** (under, below) - spatial relationship beneath
  - **Nii** (above, on top) - spatial relationship above
  - **aat** (from, by, because of) - origin or causation
  - **Lue** (in, at, on) - location or position
  - Prepositions appear BEFORE the noun they relate to (unlike modifiers which follow)
  - Examples: "Set lue Vaa'saa" (He is in the house), "Hu'aak aat mii" (A tool from me), "Mii e' wok i Los tel Wvae" (I work with you)
- [x] VocabularyWords: Include all five prepositions plus example nouns (Tel, Bor, Nii, aat, Lue, Vaa'saa, Los, Hu'aak, Mii, Set, Wvae)
- [x] GrammarRules: "Prepositions come BEFORE the noun they relate to", "Tel = with/beside, Bor = under, Nii = above, aat = from/by, Lue = in/at", "Prepositions clarify spatial, relational, and causal relationships"
- [x] CulturalContext: "Prepositions in Premortal define the sacred geometry of existence - every being and object exists in relationship to others, never in isolation"
- [x] Use examples from Chapter 3 (lines 75, 77, 79)

### Task 6: Create Lesson 14 - Emphasis Through Repetition (AC: Emotional repetition taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 5 (lines 81-89) for emphasis rules
- [x] Reference GrammarData pattern "Emphasis and Emotion" (ID 16, line 467)
- [x] Create new Lesson with Id=14, OrderIndex=14, RequiredForCompletion=true
- [x] Title: "Expressing Emphasis and Emotion"
- [x] Content: Teach emphasis through repetition
  - Repetition adds emphasis or intensifies emotion
  - Words repeated 2-3 times (not more)
  - Common with emotion words: kiki kiki (really love!), raast tu (so good!)
  - Works with verbs too: wok wok (working hard), het het (speak loudly/passionately)
  - Examples: "Mii kiki kiki!" (I really love!), "Raast tu!" (So good! / Really good!), "Los raast raast!" (Very good person!)
- [x] VocabularyWords: Include emotion and quality words from VocabularyData (kiki, raast, maal, wok, het, Hae't)
- [x] GrammarRules: "Repeat words 2-3 times for emphasis", "Repetition intensifies emotion or meaning", "Common with emotion words, quality adjectives, and action verbs"
- [x] CulturalContext: "Repetition echoes the sacred rhythms of creation - when the divine speaks truth, it reverberates. Emotional repetition honors the power of feeling in Premortal culture"
- [x] Use examples from Chapter 3 (lines 86, 88)

### Task 7: Create Lesson 15 - Interjections and Emotional Expression (AC: Interjections taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 5 (lines 82-85) for interjections
- [x] Reference VocabularyData entry for "aaw" (line 1560)
- [x] Reference GrammarData pattern "Emphasis and Emotion" (ID 16, line 467) which includes interjections
- [x] Create new Lesson with Id=15, OrderIndex=15, RequiredForCompletion=true
- [x] Title: "Interjections: Spontaneous Emotion"
- [x] Content: Teach interjections for emotional expression
  - **Aaw!** (Ah! / Oh! / Wow!) - surprise, wonder, realization
  - **Raast!** (Great! / Good!) - approval, celebration
  - **Maal!** (Oh no! / Bad!) - disappointment, concern
  - **Het!** (Hello! / Hey!) - greeting, getting attention (also taught in Lesson 7)
  - Interjections are standalone or can start sentences
  - Examples: "Aaw!" (Wow!), "Raast! Set e' wok i raast!" (Great! He works well!), "Aaw set e' maal" (Oh they are sad), "Het! Mii e' Los Matthew" (Hello! I am Matthew)
- [x] VocabularyWords: Include interjections and emotion words (aaw, Raast, Maal, Het, kiki, hae't, Los, Set, Mii)
- [x] GrammarRules: "Interjections are standalone exclamations or sentence starters", "Interjections express spontaneous emotion", "Common interjections: Aaw (wow), Raast (great), Maal (oh no), Het (hello)"
- [x] CulturalContext: "Interjections reveal the soul's immediate response - in Premortal culture, spontaneous expression of feeling is valued as authenticity over measured speech"
- [x] Use example from Chapter 3 (line 84)

### Task 8: Create Lesson 16 - Contextual Phrasing with "Vek" (AC: Vek particle taught)

- [x] Read "Remembering Premortal" Chapter 3 Section 6 (lines 90-96) for Vek usage
- [x] Reference VocabularyData entry for "Vek" (line 1269)
- [x] Reference GrammarData pattern "Particle Vek (Contextual Marker)" (ID 5, line 141)
- [x] Review previous lessons mentioning Vek (Lesson 5 briefly introduced it)
- [x] Create new Lesson with Id=16, OrderIndex=16, RequiredForCompletion=true
- [x] Title: "Contextual Phrasing with 'Vek'"
- [x] Content: Expand on Vek for conditional/contextual statements
  - Vek introduces contextual phrases: time, place, purpose, condition
  - Vek phrase comes BEFORE main clause (not after)
  - Pattern: Vek + context phrase + comma + main clause
  - Examples: "Vek Tiem'et nii, Mii e' Ve" (At night, I sleep), "Vek Los rey, Mii e' wok i Ten" (For the great people, I work to give), "Vek Le'et, Mii e' wok i raast!" (For the Light, I work for good!)
- [x] VocabularyWords: Include Vek plus context/time/place words (Vek, Tiem'et, nii, Le'et, Los, rey, Mii, Ve, wok, Ten, raast)
- [x] GrammarRules: "Vek introduces contextual, conditional, or purpose phrases", "Vek phrase appears BEFORE the main clause", "Use comma after Vek phrase to separate from main statement"
- [x] CulturalContext: "Vek connects action to meaning - in Premortal thought, nothing exists without context. Every act has purpose, every word has situation, every moment has its place in eternity"
- [x] Use examples from Chapter 3 (lines 93, 95) and Chapter 5 spiritual phrases

### Task 9: Verify lesson progression and integration (AC: Clear progression maintained)

- [x] Verify all 8 lessons (9-16) are in LessonData.cs with sequential IDs and OrderIndex
- [x] Verify all lessons have RequiredForCompletion = true
- [x] Verify lessons build on Lessons 1-8 foundation (reference previous concepts)
- [x] Verify lesson progression makes pedagogical sense:
  - Lesson 9: Questions (builds on particles from Lesson 5)
  - Lesson 10: Negation (builds on sentence structure from Lesson 4)
  - Lesson 11: Modifier chaining (expands on Lesson 4 modifiers)
  - Lesson 12: Compounds (combines vocabulary knowledge)
  - Lesson 13: Prepositions (adds spatial relationships to SVO)
  - Lesson 14: Repetition (builds on emotion words from Lesson 7)
  - Lesson 15: Interjections (adds to emotion expression)
  - Lesson 16: Vek mastery (expands on particle knowledge from Lesson 5)
- [x] Verify all VocabularyWords reference actual words from VocabularyData (proper capitalization)
- [x] Verify all GrammarRules reference patterns from GrammarData where applicable
- [x] Verify Content uses @"..." string literal for multi-line content
- [x] Verify CulturalContext is present and meaningful for all lessons

### Task 10: Build verification and quality check (AC: Build succeeds)

- [x] Run `dotnet build` and verify 0 warnings, 0 errors
- [x] Verify GetLesson(9) through GetLesson(16) all return valid lessons
- [x] Verify GetLessonCount() returns 16 (8 from Story 12.1 + 8 from Story 12.2)
- [x] Verify lessons 9-16 properly follow lessons 1-8 in OrderIndex sequence
- [x] Spot-check lesson content for grammar accuracy against Chapter 3 source material
- [x] Verify all example sentences use correct Premortal grammar (SVO, particles, modifiers)

### Review Findings

**All Issues Resolved:**
- [x] [Review][Decision→Fixed] Grammar contradiction: 'Los raast' as modifier vs compound — Removed "(can also be a compound)" statement to align with Lessons 4 and 11 [LessonData.cs:636]
- [x] [Review][Decision→Fixed] Inconsistent interjection capitalization — Lowercased all interjections (raast, maal, het) to follow standard English capitalization rules [LessonData.cs:793-831]
- [x] [Review][Patch] Pronunciation mismatch for 'key' — Changed "keh" to "kay" to match VocabularyData [LessonData.cs:487]
- [x] [Review][Patch] Pronunciation mismatch for 'aaw' — Changed "ah-oo" to "aw" to match VocabularyData [LessonData.cs:817]
- [x] [Review][Patch] Undefined vocabulary word 'tu' — Removed undefined word from Lesson 14 vocabulary [LessonData.cs:766]
- [x] [Review][Patch] Duplicate example sentence — Removed duplicate "Set e' wok i hu'aak?" from yes/no question section [LessonData.cs:475-480]
- [x] [Review][Patch] Unexplained particle + preposition interaction — Simplified example to "Mii e' wok tel Wvae" [LessonData.cs:674]
- [x] [Review][Patch] Ambiguous polysemous usage for 'nii' — Clarified as "with Tiem'et: night" [LessonData.cs:881]
- [x] [Review][Patch] Interpretive translation adds unstated meaning — Changed to literal "big cold sun" with contextual note [LessonData.cs:578]

**Deferred (Pre-existing):**
- [x] [Review][Defer] Vocabulary duplication across lessons — deferred, pre-existing design decision
- [x] [Review][Defer] Generic cultural context phrasing — deferred, pre-existing stylistic pattern
- [x] [Review][Defer] Missing rationale for repetition limit — deferred, pre-existing pedagogical style

## Source Material Reference

**Primary Source:** RememberingPremortaltxt.txt
- Lines 40-96: Chapter 3 - Grammar in Depth
  - Section 1 (lines 40-49): Questions and Negation
  - Section 2 (lines 50-56): Modifiers and Descriptions
  - Section 3 (lines 57-65): Compound Concepts
  - Section 4 (lines 66-80): Prepositions and Relationships
  - Section 5 (lines 81-89): Emphasis and Emotion
  - Section 6 (lines 90-96): Contextual Phrasing (Vek)

**Data Sources:**
- SilverTongue/Data/VocabularyData.cs - Use authentic Premortal words with proper capitalization
  - key (line 1341, ID 113): what/which question word
  - Naa (line 1305, ID 105): no/not negation
  - Tel (line 1050, ID 83): with/beside preposition
  - Bor (line 1040, ID 81): under/below preposition
  - Nii (line 1030, ID 80): above/on preposition
  - aat (line 1551, ID 120): from/by preposition
  - Lue (line 1382, ID 116): in/at/on preposition
  - Vek (line 1269, ID 104): contextual marker particle
  - aaw (line 1560, ID 121): oh/ah/wow interjection
  - Plus all Tier 1 and Tier 2 vocabulary words established in Lessons 1-8

- SilverTongue/Data/GrammarData.cs - Reference for grammar patterns
  - Pattern ID 7 (line 211): Questions with 'key'
  - Pattern ID 8 (line 243): Negation with 'naa'
  - Pattern ID 9 (line 275): Modifiers Follow Noun
  - Pattern ID 10 (line 313): Compound Word Formation
  - Pattern ID 11 (line 345): Preposition 'tel' (with, beside)
  - Pattern ID 12 (line 369): Preposition 'bor' (under, below)
  - Pattern ID 13 (line 393): Preposition 'nii' (above, on)
  - Pattern ID 14 (line 417): Preposition 'aat' (from, by)
  - Pattern ID 15 (line 441): Preposition 'lue' (in, at, on)
  - Pattern ID 16 (line 467): Emphasis and Emotion
  - Pattern ID 5 (line 141): Particle Vek (Contextual Marker)

**Target File:**
- SilverTongue/Data/LessonData.cs - Add 8 new lessons (IDs 9-16) to existing 8 lessons (IDs 1-8)

## Implementation Strategy

**Recommended Approach:** Sequential lesson creation building on foundation

**Why this order:**
1. Lesson 9 (Questions) - Adds interrogative capability to existing sentence structure
2. Lesson 10 (Negation) - Adds negative capability to existing sentence structure
3. Lesson 11 (Modifier chaining) - Expands description capability established in Lesson 4
4. Lesson 12 (Compounds) - Combines vocabulary knowledge for complex concepts
5. Lesson 13 (Prepositions) - Adds spatial/relational dimension to sentences
6. Lesson 14 (Repetition) - Teaches emotional intensification technique
7. Lesson 15 (Interjections) - Adds spontaneous emotional expression
8. Lesson 16 (Vek mastery) - Caps grammar with conditional/contextual phrasing

**Content Strategy:**
- Use authentic examples from Chapter 3 (lines 40-96) for all grammar explanations
- Reference GrammarData patterns to ensure consistency with data layer
- Use VocabularyData words with proper capitalization
- Build on Lessons 1-8 foundation - reference previous concepts
- Keep pedagogical progression clear: each lesson builds on previous
- Emphasize cultural significance in CulturalContext for each lesson
- Use real Premortal sentences for all examples (no placeholder text)

## Developer Context

### Previous Story Intelligence

**From Story 12.1 (Create Foundation Lessons 1-8):**
- ✅ Successfully created 8 foundation lessons replacing Latin placeholders
- ✅ Established lesson creation pattern: Id, Title, Content (@"..." verbatim string), VocabularyWords list, GrammarRules list, CulturalContext, OrderIndex, RequiredForCompletion
- ✅ Lessons 1-8 use proper Premortal capitalization from VocabularyData (Mii not mii, Set not set)
- ✅ All lessons include authentic examples from Chapter 5 and VocabularyData
- ✅ Build succeeded with 0 warnings, 0 errors
- ✅ Implemented static validation in LessonData class constructor to enforce:
  - Dictionary keys match Lesson.Id
  - OrderIndex is sequential with no gaps or duplicates
  - All required fields are present (Title, Content, VocabularyWords, GrammarRules, CulturalContext)
- ✅ Changed GetAllLessons return type to IReadOnlyList<Lesson> for immutability
- ✅ Updated calling components (Lessons.razor, ProgressVisualization.razor) to use IReadOnlyList

**Key Learnings Applied:**
- Use VocabularyData for authentic words with correct capitalization
- Use GrammarData patterns for grammar accuracy
- Use @"..." verbatim strings for multi-line Content
- Include cultural context for every lesson (connects to mythology)
- Build and verify after each lesson to catch errors early
- Reference previous lessons to maintain progression
- Use Spanish vowel pronunciation rules consistently (a=ah, e=eh, i=ee, o=oh, u=oo)

**Code Review Findings Fixed in Story 12.1:**
- Added static constructor with comprehensive validation (dictionary consistency, OrderIndex sequencing, required fields)
- Added bounds checking in GetLesson method
- Fixed pedagogical issues (impossible "Listen" instruction → "Read aloud", added consonant teaching, proper scaffolding)
- Fixed grammar inconsistencies (particle usage, pronoun errors, modifier placement)
- All lessons now pedagogically sound and grammatically consistent

### Technical Requirements

**Architecture Compliance:**
- **Framework:** Blazor WebAssembly (.NET 6+)
- **Data Storage:** Static data classes (no database)
- **File Location:** `SilverTongue/Data/LessonData.cs` (modify existing - already has Lessons 1-8)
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
// Example Lesson structure (continuing from Lesson 8)
{
    9, new Lesson
    {
        Id = 9,
        Title = "Asking Questions with 'key'",
        Content = @"Now let's learn how to ask questions in Premortal!

**The Question Word 'key':**
In Premortal, 'key' means 'what' or 'which'. Use it to form questions.

**Question Formation:**
- 'key' can appear at the start of the sentence
- Or 'key' can appear in the relevant position within the sentence
- Tone and context help interpret the question

**Examples:**
- Key wok e' set? = What does he do?
- Set e' wok i hu'aak? = Is he working with a tool?

**Yes/No Questions:**
Questions that need yes/no answers don't require 'key' - use rising intonation or context instead.",
        VocabularyWords = new List<string>
        {
            "key (keh) - what, which",
            "Set (seht) - he, she, they",
            "wok (wohk) - work, do",
            "hu'aak (hoo-ahk) - tool",
            "Mii (mee) - I, we"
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
}
```

**IMPORTANT:** Use @"..." verbatim string literal for Content to allow multi-line text with formatting.

### Quality Checklist

Before marking complete, verify:
- [ ] All 8 new lessons created (IDs 9-16, OrderIndex 9-16)
- [ ] Each lesson has Title, Content, VocabularyWords (list), GrammarRules (list), CulturalContext
- [ ] All lessons have RequiredForCompletion = true
- [ ] All vocabulary words use proper capitalization matching VocabularyData
- [ ] Example sentences match Chapter 3 source material
- [ ] Content pulled from "Remembering Premortal" Chapter 3 (lines 40-96)
- [ ] All grammar explanations reference GrammarData patterns where applicable
- [ ] Lessons build on Lessons 1-8 foundation (reference previous concepts)
- [ ] Pedagogical progression is clear and logical
- [ ] Build succeeds: `dotnet build` returns 0 warnings, 0 errors
- [ ] GetLesson(9) through GetLesson(16) all return valid lessons
- [ ] GetLessonCount() returns 16

## Testing Notes

**Build Verification:**
```bash
cd SilverTongue
dotnet build
```

**Expected Result:** 0 warnings, 0 errors

**Manual Verification:**
1. Open SilverTongue/Data/LessonData.cs
2. Verify _lessons dictionary has 16 entries with IDs 1-16
3. Spot-check Lesson 9 for question formation content ("key" usage)
4. Spot-check Lesson 13 for prepositions (Tel, Bor, Nii, aat, Lue)
5. Spot-check Lesson 16 for Vek contextual phrasing
6. Verify all VocabularyWords use proper capitalization
7. Verify static validation runs at startup (constructor executes)

**Integration Points:**
- Lessons will be displayed in LessonDetail.razor component
- Sequential unlocking handled by ProgressService
- Lessons feed into quiz system for progression gates
- Lessons 9-16 unlock after Lesson 8 completion

## Success Metrics

**Quantitative:**
- 8 lessons created (Lessons 9-16)
- 16 total lessons in curriculum (1-16)
- 100% authentic Premortal content from Chapter 3
- 0 build errors or warnings

**Qualitative:**
- Lessons teach advanced grammar progressively (questions → negation → modifiers → compounds → prepositions → emphasis → interjections → Vek)
- Content is pedagogically sound and builds on Lessons 1-8
- Examples use authentic Premortal from Chapter 3
- Cultural context adds depth and connection to The Vault of Kings mythology
- Lessons provide complete grammar foundation for subsequent vocabulary lessons (Stories 12.3-12.6)

## Risk Mitigation

**Risk:** Copying example sentences incorrectly from Chapter 3
**Mitigation:** Cross-reference against VocabularyData and GrammarData for validation

**Risk:** Using wrong capitalization for Premortal words
**Mitigation:** Always reference VocabularyData.PremortalWord field for correct capitalization

**Risk:** Creating lessons that don't align with GrammarData patterns
**Mitigation:** Explicitly reference GrammarData pattern IDs and use their examples as source of truth

**Risk:** Breaking static validation added in Story 12.1
**Mitigation:** Ensure all new lessons have sequential IDs (9-16) matching dictionary keys and OrderIndex values

**Risk:** Lessons too dense or unclear for learners
**Mitigation:** Keep each lesson focused on one grammar concept, use examples liberally, explain clearly

## Dev Agent Record

### Agent Model Used

Claude Opus 4.6 (databricks-claude-sonnet-4-5)

### Debug Log References

- Fixed double quote escaping issue in Lesson 10 Content (line 519): Changed `("No!")` to `(""No!"")` within verbatim string

### Completion Notes

**Story 12.2 completed successfully.**

All acceptance criteria satisfied:
- ✅ 8 advanced grammar lessons created (Lessons 9-16)
- ✅ Lesson 9 teaches questions using "key" (what/which) with question formation rules
- ✅ Lesson 10 teaches negation using "Naa" (no/not) with clear examples
- ✅ Lesson 11 teaches modifier chaining (Los raast sil = good young person)
- ✅ Lesson 12 teaches compound concepts (Le'et kesh = eclipse)
- ✅ Lesson 13 teaches five prepositions (Tel, Bor, Nii, aat, Lue)
- ✅ Lesson 14 teaches emphasis through repetition (kiki kiki = really love!)
- ✅ Lesson 15 teaches interjections (aaw!, Raast!, Maal!, Het!)
- ✅ Lesson 16 teaches contextual phrasing with "Vek" particle (Vek Le'et = For the Light)
- ✅ All lessons use examples from Chapter 3 and reference GrammarData patterns
- ✅ All lessons integrate vocabulary from VocabularyData with proper capitalization
- ✅ Each lesson builds on previous lessons with clear pedagogical progression
- ✅ Build succeeded with 0 warnings and 0 errors

**Implementation Details:**
- Added 8 new lessons (IDs 9-16) to LessonData.cs dictionary
- All lessons follow established pattern: Id, Title, Content (@"..." verbatim string), VocabularyWords list, GrammarRules list, CulturalContext, OrderIndex, RequiredForCompletion
- Sourced content from RememberingPremortaltxt.txt Chapter 3 (lines 40-96)
- Referenced GrammarData patterns: IDs 5, 7-16 for grammar accuracy
- Used VocabularyData entries with proper capitalization (key, Naa, Tel, Bor, Nii, aat, Lue, Vek, aaw)
- Static validation ensures sequential IDs (9-16) match dictionary keys and OrderIndex values
- Total curriculum now contains 16 lessons (1-8 from Story 12.1 + 9-16 from Story 12.2)

**Pedagogical Progression:**
- Lesson 9: Questions - Adds interrogative capability (builds on Lesson 5 particles)
- Lesson 10: Negation - Adds negative capability (builds on Lesson 4 SVO)
- Lesson 11: Modifier chaining - Expands description (expands on Lesson 4 modifiers)
- Lesson 12: Compounds - Combines vocabulary for complex concepts
- Lesson 13: Prepositions - Adds spatial/relational dimension
- Lesson 14: Repetition - Teaches emotional intensification
- Lesson 15: Interjections - Adds spontaneous expression
- Lesson 16: Vek mastery - Caps grammar with contextual phrasing

**Quality Verification:**
- Build test: `dotnet build` returned 0 warnings, 0 errors
- Lesson count verified: GetLessonCount() now returns 16
- All vocabulary uses proper capitalization matching VocabularyData
- All example sentences use correct Premortal grammar (SVO, particles, modifiers)
- Cultural context adds mythology depth for each lesson
- Static validation runs at startup (constructor validates all data integrity)

### File List

**Files Created:**
None - All modifications to existing file

**Files Modified:**
- `SilverTongue/Data/LessonData.cs` - Added 8 advanced grammar lessons (IDs 9-16) with authentic Premortal content from Chapter 3
