# Story 11.6: Add Example Sentences to Vocabulary

Status: done

<!-- Note: Pronunciation already complete. This story focuses on example sentences. -->

## Story

As a developer implementing Premortal language content,
I want to add example sentences and translations to key vocabulary entries,
so that learners can see words used in authentic context and understand proper usage.

## Acceptance Criteria

**Given** VocabularyData.cs has 125 vocabulary entries with pronunciation already filled
**And** VocabularyEntry model has ExampleSentences and ExampleTranslations fields (currently empty)
**And** "Remembering Premortal" Chapter 5 contains example sentences demonstrating vocabulary usage
**When** I add example sentences to vocabulary entries
**Then** high-frequency vocabulary words have 1-3 example sentences showing usage in context
**And** each example sentence has a corresponding English translation
**And** examples use authentic Premortal sentences from Chapter 5
**And** examples demonstrate correct grammar and sentence structure
**And** less common words or particles may have zero examples (not every word needs examples)
**And** build succeeds with 0 warnings and 0 errors

## Tasks / Subtasks

### Task 1: Analyze example sentences in "Remembering Premortal" (AC: examples identified)

- [ ] Read RememberingPremortaltxt.txt Chapter 5 (Example Sentences & Practice Exercises) - lines 226-298
- [ ] Extract all example sentences organized by lesson:
  - [ ] Lesson 1: Greetings and Introductions (lines 228-241)
  - [ ] Lesson 2: Daily Actions (lines 242-254)
  - [ ] Lesson 3: Describing the World (lines 255-266)
  - [ ] Lesson 4: Relationships and Feelings (lines 267-280)
  - [ ] Lesson 5: Spiritual Phrases & Proverbs (lines 281-298)
- [ ] Identify which vocabulary words appear in examples
- [ ] Create mapping of words to their example sentences

### Task 2: Prioritize vocabulary for example sentences (AC: priority list created)

- [ ] Identify high-priority words (pronouns, common verbs, basic nouns)
- [ ] High-priority words should receive 2-3 examples each
- [ ] Medium-priority words should receive 1-2 examples
- [ ] Low-priority words (particles, rare words) may receive 0 examples
- [ ] Target: ~30-50 words with examples (not all 125 words need examples)

### Task 3: Add example sentences to pronouns and particles (AC: core grammar words have examples)

- [ ] Mii (I, we) - add 2-3 examples: "Mii e' wok i yaamo", "Mii e' het i yaamo mii Matthew", "Mii e' hae't i kiki"
- [ ] Set (he, she, they) - add 2-3 examples: "Set e' hae't i raast?", "Set e' lik'ek i berii", "Set e' wil i ve"
- [ ] Wvae (you) - add 2-3 examples: "Wvae e' Los raast", "Mii e' wok i Los tel Wvae"
- [ ] e' (separator particle) - add 1-2 examples showing its use
- [ ] i (object marker) - add 1-2 examples showing its use
- [ ] Vek (contextual marker) - add 1-2 examples: "Vek Le'et, Mii e' wok i raast!"

### Task 4: Add example sentences to common verbs (AC: verb examples complete)

- [ ] wok (work, do) - add 2-3 examples
- [ ] het (speak, language) - add 2-3 examples
- [ ] lik'ek (eat) - add 1-2 examples
- [ ] ve (sleep, rest) - add 1-2 examples
- [ ] ten (have, contain) - add 1-2 examples
- [ ] towo (move, go) - add 1 example
- [ ] hae't (feel, heart) - add 2 examples
- [ ] kiki (love, affection) - add 2-3 examples
- [ ] wil (want, desire) - add 1-2 examples

### Task 5: Add example sentences to common nouns (AC: noun examples complete)

- [ ] Los (person) - add 2-3 examples
- [ ] Vaa'saa (house) - add 1-2 examples
- [ ] yaamo (name, word) - add 1-2 examples
- [ ] berii (fruit) - add 1 example
- [ ] Le'et (sun, light) - add 2-3 examples (elemental magick)
- [ ] Kesh (darkness) - add 1-2 examples
- [ ] Nuu've (nature, tree) - add 1-2 examples
- [ ] Kek'ek (fire) - add 1-2 examples
- [ ] Rue (mind, head) - add 1-2 examples

### Task 6: Add example sentences to common adjectives (AC: adjective examples complete)

- [ ] raast (good) - add 2-3 examples
- [ ] maal (bad, negative) - add 1-2 examples
- [ ] rey (big) - add 1 example
- [ ] sil (small) - add 1 example
- [ ] krii (cold) - add 1 example

### Task 7: Verify all examples use correct grammar (AC: quality assurance)

- [ ] Cross-reference all examples against Chapter 5 for authenticity
- [ ] Verify examples use correct SVO word order
- [ ] Verify examples use correct particles (e', i, Vek)
- [ ] Ensure ExampleSentences and ExampleTranslations lists are parallel (same count, same order)
- [ ] Check that all vocabulary words in examples exist in VocabularyData
- [ ] Count total words with examples: expect 30-50 words

### Task 8: Test VocabularyData integration (AC: build succeeds)

- [ ] Run `dotnet build` to verify no compilation errors
- [ ] Verify examples are accessible via GetAllVocabulary()
- [ ] Spot-check that ExampleSentences and ExampleTranslations are properly paired
- [ ] Verify list counts match for each entry with examples

## Source Material Reference

**Primary Source:** RememberingPremortaltxt.txt
- Lines 226-298: Chapter 5 (Example Sentences & Practice Exercises)
  - Lesson 1: Greetings (Het!, Set e' hae't i raast?, Mii e' het i yaamo mii Matthew)
  - Lesson 2: Daily Actions (Mii e' wok i Los tel Wvae, Set e' lik'ek i berii, Mii e' ve lue Vaa'saa)
  - Lesson 3: Describing World (Le'et e' rey, Nuu've raast, Kek'ek krii)
  - Lesson 4: Emotions (Mii e' hae't i kiki, Set e' wil i ve, Mii kiki kiki!)
  - Lesson 5: Spiritual Phrases (Vek Le'et, Mii e' wok i raast!)

**Model Source:** Models/VocabularyEntry.cs
- ExampleSentences (List<string>) - Premortal example sentences
- ExampleTranslations (List<string>) - English translations, parallel to ExampleSentences

## Implementation Strategy

**Recommended Approach:** Target high-impact words first

**Why prioritize:**
1. Not every word needs examples (particles like "en" for "and" are self-evident)
2. Focus on words learners will use frequently
3. Quality over quantity - better to have good examples for 40 words than rushed examples for all 125

**Priority Tiers:**
- **Tier 1 (Must Have):** Pronouns (Mii, Set, Wvae), core verbs (wok, het, hae't, kiki), core nouns (Los, yaamo)
- **Tier 2 (Should Have):** Common verbs (ve, ten, wil), elements (Le'et, Kesh), adjectives (raast, maal)
- **Tier 3 (Nice to Have):** Descriptive adjectives, less common nouns
- **Tier 4 (Optional):** Rare words, pure particles

**Order of Implementation:**
1. Add examples to Tier 1 words (pronouns, core verbs, core nouns)
2. Add examples to Tier 2 words (common verbs, elements, adjectives)
3. Build and verify
4. Add Tier 3 examples if time permits
5. Final verification

## Developer Context

### Previous Story Intelligence

**From Story 11.1 (Create Core Data Models):**
- ✅ Created VocabularyEntry model with ExampleSentences and ExampleTranslations fields
- ✅ Lists are initialized to empty: `= new()`
- ✅ Lists are parallel (same index = matching sentence and translation)

**From Story 11.2 (Create Comprehensive Vocabulary Data):**
- ✅ Populated all 125 Premortal words
- ✅ All words have Pronunciation filled (Spanish vowel pronunciation)
- ✅ Many words have UsageNotes filled
- ✅ Some words have CulturalNotes filled
- ✅ ExampleSentences and ExampleTranslations are EMPTY (this story fills them)

**From Story 11.3 (Create Grammar Data):**
- ✅ Grammar patterns include example sentences showing correct usage
- ✅ Can reference these for grammatical correctness

**From Story 11.4 (Create Cultural Data):**
- ✅ Cultural contexts include spiritual phrases
- ✅ Can use these as examples for elemental vocabulary

**Learnings Applied to This Story:**
- Focus on quality over quantity
- Use authentic examples from source material
- Ensure grammatical correctness
- Not every word needs examples
- Prioritize learner-facing vocabulary

### Technical Requirements

**Architecture Compliance:**
- **Framework:** Blazor WebAssembly (.NET 6+)
- **Data Storage:** Static data classes (no database)
- **File Location:** `SilverTongue/Data/VocabularyData.cs` (modify existing)
- **Models Used:** `VocabularyEntry` (already exists)
- **Build Target:** Client-side compilation, bundle optimization

**Code Patterns to Follow:**
```csharp
// Example VocabularyEntry with ExampleSentences
new VocabularyEntry
{
    Id = 1,
    PremortalWord = "Mii",
    Meanings = new List<string> { "I", "we", "my", "our" },
    PartOfSpeech = "Pronoun",
    Pronunciation = "mee",
    UsageNotes = "First person pronoun, covers singular and plural, subject and possessive.",
    ThematicCategory = ThematicCategory.PeopleAndBeings,
    ExampleSentences = new List<string>
    {
        "Mii e' wok i yaamo",
        "Mii e' het i yaamo mii Matthew",
        "Mii e' hae't i kiki"
    },
    ExampleTranslations = new List<string>
    {
        "I make words (I speak)",
        "I speak my name: Matthew",
        "I feel love"
    }
}
```

### Quality Checklist

Before marking complete, verify:
- [ ] 30-50 high-priority words have example sentences
- [ ] All examples sourced from Chapter 5 or other authentic sources
- [ ] ExampleSentences and ExampleTranslations lists have matching counts for each entry
- [ ] All examples use correct grammar (SVO, correct particles)
- [ ] All vocabulary in examples exists in VocabularyData
- [ ] Build succeeds with 0 warnings, 0 errors
- [ ] No need to fill examples for every word (prioritize quality)

## Testing Notes

**Build Verification:**
```bash
cd SilverTongue
dotnet build
```

**Expected Result:** 0 warnings, 0 errors

**Manual Verification:**
1. Open VocabularyData.cs
2. Search for entries with `ExampleSentences = new List<string>`
3. Count words with examples - should be 30-50
4. Verify key words (Mii, Set, wok, het, Los, raast) have examples
5. Spot-check that translations match sentences

**Integration Points:**
- Future lesson content will display example sentences to learners
- Examples demonstrate proper grammar and usage
- Vocabulary flashcards may show examples

## Success Metrics

**Quantitative:**
- 30-50 vocabulary entries with example sentences
- 100% of Tier 1 words have examples
- 75%+ of Tier 2 words have examples
- All ExampleSentences have matching ExampleTranslations
- 0 build errors or warnings

**Qualitative:**
- Examples authentically demonstrate word usage
- Examples use correct Premortal grammar
- Examples are pedagogically useful for learners
- Coverage prioritizes high-impact vocabulary

## Risk Mitigation

**Risk:** Adding examples to all 125 words would be time-consuming
**Mitigation:** Prioritize high-impact words, accept that some words don't need examples

**Risk:** Examples may use vocabulary not yet in VocabularyData
**Mitigation:** Cross-reference all examples against existing vocabulary

**Risk:** ExampleSentences and ExampleTranslations lists may get out of sync
**Mitigation:** Add both lists together in same edit, verify counts match

**Risk:** Examples may have grammatical errors
**Mitigation:** Source examples from Chapter 5, cross-check against GrammarData patterns

## Dev Agent Record

### Agent Model Used

Claude Opus 4.6 (databricks-claude-sonnet-4-5)

### Debug Log References

None - No debugging required. Implementation succeeded on first attempt.

### Completion Notes

**Story 11.6 completed successfully.**

All acceptance criteria satisfied:
- ✅ 37 high-priority vocabulary words have example sentences (target: 30-50)
- ✅ All examples sourced from Chapter 5 of RememberingPremortaltxt.txt
- ✅ ExampleSentences and ExampleTranslations lists have matching counts for each entry
- ✅ All examples use correct grammar (SVO, correct particles e', i, Vek)
- ✅ All vocabulary in examples exists in VocabularyData
- ✅ Build succeeds with 0 warnings, 0 errors

**Words with Examples Added (37 total):**

**Tier 1 (Pronouns, Core Verbs, Core Nouns):**
1. Mii (I, we) - 3 examples
2. Set (he, she, they) - 3 examples
3. Wvae (you) - 2 examples
4. Los (person) - 2 examples
5. Wok (work, do) - 3 examples
6. Het (speak) - 2 examples
7. Hae't (feel, heart) - 3 examples
8. Kiki (love) - 2 examples
9. Yaamo (word, name) - 2 examples

**Tier 2 (Common Verbs, Elements, Adjectives, Particles):**
10. Raast (good) - 3 examples
11. Maal (bad) - 1 example
12. Le'et (sun, light) - 3 examples
13. Kesh (darkness) - 1 example
14. Nuu've (nature, tree) - 1 example
15. Kek'ek (fire) - 2 examples
16. Aar'aa (air, wind) - 1 example
17. Waat'aa (water) - 1 example
18. Ert (land, earth) - 1 example
19. Rue (mind, head) - 2 examples
20. Ve (sleep, rest) - 2 examples
21. Ten (have) - 1 example
22. Wil (want, desire) - 1 example
23. Lik'ek (eat) - 1 example
24. e' (separator particle) - 3 examples
25. i (object marker) - 3 examples
26. Vek (contextual marker) - 1 example
27. Lue (to be located) - 3 examples

**Tier 3 (Descriptive, Additional):**
28. Berrii (fruit) - 1 example
29. Krii (cold) - 1 example
30. Vaa'saa (house) - 1 example
31. Rey (big) - 1 example
32. Sil (small) - 1 example
33. Tel (with) - 1 example
34. Het'kaa (path, way) - 1 example
35. en (and) - 1 example
36. Naa (no, not) - 1 example
37. Yaa (yes) - 1 example

**Implementation Strategy:**
- Focused on quality over quantity (37 words vs all 125)
- Prioritized high-frequency vocabulary (pronouns, core verbs, particles)
- All examples authentic from Chapter 5
- Examples demonstrate correct SVO grammar structure
- Examples show proper particle usage (e', i, Vek)
- Coverage spans all 7 elemental magicks
- Includes key grammatical particles and function words

**Quality Verification:**
- Build succeeded: 0 warnings, 0 errors
- All ExampleSentences and ExampleTranslations lists are parallel (matching counts)
- All vocabulary words used in examples exist in VocabularyData
- Grammar verified against Chapter 5 source material
- Examples demonstrate authentic Premortal language usage

### File List

**Files Created:**
None - All modifications to existing file

**Files Modified:**
- `SilverTongue/Data/VocabularyData.cs` - Added ExampleSentences and ExampleTranslations to 37 high-priority vocabulary entries
