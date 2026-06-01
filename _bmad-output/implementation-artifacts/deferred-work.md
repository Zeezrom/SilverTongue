
## Deferred from: code review of 12-5-create-emotions-and-actions-vocabulary-lessons-33-40 (2026-04-06)

### Vocabulary Gap Review Process Needed

**ACTION REQUIRED for future stories:** Before creating any new lessons, systematically review VocabularyData.cs for missing concept words.

**Discovered gaps during Story 12.5:**
- Missing: "think/thought" concept (added: Pensaa ID 126)
- Missing: "peace/harmony/calm" concept (added: aamonaa ID 127)
- Missing: "joy/happiness/delight" concept (added: haa'kaa ID 128)
- Missing: "early/first" concept (added: prii ID 129)

**Root cause:** Lessons were written assuming vocabulary existed, but VocabularyData had definition mismatches:
- Monor'aast = "fun, playing, game" (NOT peace) - lessons incorrectly used it for "peace"
- Mae = "chosen, called, exclusive" (NOT joy) - lessons incorrectly used it for "joy"
- Khen = "can, is able to" (NOT think) - lessons incorrectly used it for "think"
- Maa'taad → corrected to Maa'taa (removed erroneous 'd')

**Recommendation:**
- Create a vocabulary audit workflow before Epic 12.6 (Lessons 41-45)
- User wants to be involved in adding new words to ensure language completeness
- Add reminder to bmad-create-story workflow: "Check VocabularyData.cs for concept word coverage before writing lesson content"

## Deferred from: code review of 7-1-implement-automatic-progress-saving (2026-04-07)

- **No cancellation token support** [AutoSaveService.cs:106,185] — SaveProgressAsync calls don't accept cancellation tokens. During disposal, final save cannot be cancelled if taking too long. Feature enhancement, not critical for Story 7.1. ProgressService API doesn't support cancellation currently.

- **DateTime comparison vulnerable to clock skew** [AutoSaveService.cs:122,133] — Uses DateTime.UtcNow for comparisons. System clock changes (NTP sync) could break debounce logic. Edge case unlikely in practice. Would require Stopwatch-based duration tracking instead.

- **LocalStorageService overwrites LastUpdated timestamp** [LocalStorageService.cs:108] — SaveProgressAsync internally sets data.LastUpdated = DateTime.UtcNow, overwriting timestamp used for change detection. Pre-existing behavior from Story 1.5. Changing this affects all save call sites, not just auto-save.

- **ProgressData.LastUpdated not updated by all components** [Various components] — Change detection relies on components updating LastUpdated. No enforcement mechanism ensures all components do this correctly. Component responsibility documented in implementation summary. Would require audit of all 30+ story implementations.

- **Performance measurement incomplete** [AutoSaveService.cs:105-107] — Stopwatch measures async call completion, not actual LocalStorage write (JavaScript interop may complete later in browser event loop). True performance measurement requires JS-side timing. Current measurement is "good enough" for warning purposes.

## Deferred from: code review of 7-5-implement-graceful-degradation-for-localstorage-unavailable (2026-04-07)

- **No animation for banner appearance** [app.css:374-384] — Error banner just pops in with no transition. Modern UI should fade/slide in. Polish feature not critical for graceful degradation functionality.

- **No max-width on error banner for ultra-wide monitors** [app.css:374-384] — On ultra-wide monitors (3440px+), banner stretches awkwardly. Design refinement for future, not critical.

- **Comment contradicts PerformFinalSaveAsync implementation** [App.razor:53-56] — Comment says "Closing browser tab loses progress" but PerformFinalSaveAsync (line 386) attempts to save on unload. Pre-existing documentation issue from Story 7.1.

- **Duplicate styling for error-critical and error-error classes** [app.css:387-402] — Both use identical border styling. Design system consolidation issue, not critical for functionality.

- **No responsive mobile styles for error banner** [app.css:374-384] — 1rem padding and button sizing not optimized for mobile touch targets. Epic 8 Responsive Design scope.

## Deferred from: code review of 12-3-create-people-and-beings-vocabulary-lessons-17-24 (2026-04-06)

- **Generic cultural context phrasing** — Cultural contexts use repetitive patterns ("connection," "isolation," "community web"). This is a pre-existing stylistic pattern from Lessons 1-16, not specific to Story 12.3. Consider varying phrasing in future lessons.

- **"Celestial thought" unexplained** — Lesson 18 cultural context mentions "celestial thought" without explanation. This is a broader world-building issue affecting multiple lessons. Consider adding a glossary or lesson explaining Premortal cosmology.

- **Unverified cross-reference to Lesson 6** — Lesson 21 claims pronouns taught in "Lesson 6" but doesn't validate at runtime. This is a pre-existing cross-reference pattern. Consider adding validation or documentation about lesson dependencies.

## Deferred from: code review of 12-2-create-grammar-deep-dive-lessons-9-16-advanced-grammar (2026-04-08)

- **Vocabulary duplication across lessons** — Many words (Los, Mii, Set, wok, raast) repeat with identical pronunciation guides across multiple lessons. This is a design decision about whether vocabulary should build cumulatively or repeat for reinforcement. Not a bug in Story 12.2 implementation.

- **Generic cultural context phrasing** — Cultural contexts use repetitive pattern ("reflects/mirrors/echoes Premortal philosophy/culture/values"). This is a pre-existing stylistic pattern from Lessons 1-8, not introduced in Story 12.2.

- **Missing rationale for repetition limit** — Lesson 14 states "Repeat words 2-3 times (not more)" without explaining consequences of violating the rule. This is a pedagogical style choice affecting all lessons, not specific to this story.

## Deferred from: code review of 12-4-create-nature-and-elements-vocabulary-lessons-25-32 (2026-04-09)

- **Duplicate vocabulary across lessons** — Elements repeated in 6-8 lessons each (Le'et, Kesh, Ert, etc.). Pedagogical design decision from previous stories 12.1-12.3 about vocabulary reinforcement vs. incremental introduction. Not specific to Story 12.4.

- **Grammar rules not fully demonstrated** — Modifier order for multiple adjectives (e.g., "rey raast" vs "raast rey") not explicitly explained. Teaching style choice for discovery learning established in earlier lessons.

- **Celestial vocabulary lacks practical usage** — Lesson 27 provides only spiritual/poetic examples for celestial bodies. Matches spiritual focus pattern from previous lessons. Consider adding everyday usage examples in future lesson revisions.

- **Pronunciation stress markers missing** — Multi-syllable words lack stress indicators (e.g., STRAH-eh-ah vs strah-EH-ah). Not in acceptance criteria requirements, not present in Lessons 1-24. Would require systematic update across all lessons.

- **Cultural context depth concerns** — Symbolic meanings for natural materials (Rok=permanence, Titaa=challenges, Berrii=nourishment) asserted without explicit source grounding. Pre-existing stylistic pattern from Stories 12.1-12.3.


## Deferred from: code review of 12-6-create-advanced-and-practice-lessons-41-45-integration-and-mastery (2026-04-09)

### Pedagogical Enhancement Opportunities

- **Lesson 41 scaffolding**: Introduces 7 connective words (Sol, aat, Key'sol, Dae, Besat, Wil'dae, Thense) simultaneously. Consider gradual introduction across multiple lessons for better retention.

- **Lesson 45 translation breakdowns**: Complex sentence translations provide answers without step-by-step grammar deconstruction. Adding worked examples would help struggling learners understand how grammar rules combine.

- **Proverb memorization techniques**: Lesson 42 states "Memorizing proverbs is a spiritual practice" but provides no practical memorization guidance, repetition exercises, or context for when to recite them.

### Cultural Depth Enhancements

- **Battle cry cultural justification**: Lesson 44 presents developed battle vocabulary (Kill'en, warrior expressions) which seems inconsistent with peace/wisdom-focused culture. CulturalContext addresses this but deeper explanation of Premortal warrior philosophy would strengthen coherence.

### Curriculum Structure Clarification

- **Seven thematic categories documentation**: Lesson 45 claims "238 vocabulary words across 7 thematic categories" but these categories are never explicitly listed or defined anywhere in the 45-lesson curriculum. Consider adding a curriculum overview lesson or reference guide.



## Deferred from: Epic 14 implementation (2026-04-09)

### Translation Cleanup for Reading Passages

**Issue:** Passage translations are literal word-by-word based on VocabularyData.cs (129 words). Due to the fluid nature and symbolic meanings in Premortal language, translations need refinement to better capture intended meaning.

**Examples of needed cleanup:**
- Poetic/archaic words marked as [unknown]: 'nae', 'yi', 'khen', 'vet', 'aall', 'iin', 'wyr', 'simaa'
- Literal translations don't capture symbolic/spiritual meanings
- Some compound phrases need contextual interpretation
- Ceremonial language may have specific cultural meanings beyond literal words

**Recommended approach:**
- User review of all 20 passage translations
- Add missing archaic/poetic words to VocabularyData.cs with proper meanings
- Refine translations to capture symbolic/spiritual intent
- Add more detailed cultural context notes
- Consider adding 'Literal Translation' vs 'Interpretive Translation' fields

**Affected passages:** All 20 passages in PassageData.cs, especially:
- Passage 1: Ahri's Song (archaic forms: nae, yi, khen, mae)
- Passage 5: Maelos' Ritual (ritual terms: aat, mun, simaa, vet)
- Passage 16: The Path of Darkness (complex spiritual language: iin, yi, aat)

**Priority:** Medium - functional now, but refinement needed for language accuracy


## Deferred from: Lessons 46-60 Vocabulary Expansion (2026-04-09)

### Vocabulary Integration Enhancements

- **IntroducedInLesson field not populated**: New vocabulary words (IDs 239-283) taught in Lessons 46-60 do not have IntroducedInLesson field set in VocabularyData.cs. This breaks vocabulary-lesson linkage that exists for words from Lessons 1-45. However, spec explicitly prohibited modifying VocabularyData.cs. Future enhancement: Add separate mapping or modify VocabularyData with proper IntroducedInLesson values.

- **No runtime validation of vocabulary count**: Lesson 60 hardcodes "283 vocabulary words" without runtime verification that VocabularyData.cs actually contains exactly 283 entries. If vocabulary is added/removed in future, this becomes inaccurate. Consider dynamic count: `VocabularyData.GetAllVocabulary().Count`.

- **Pronunciation consistency not enforced**: Lessons show pronunciations (e.g., "kay-loo-eh") but nothing guarantees exact match with VocabularyData.cs entries. One typo creates conflicting information. Consider single source of truth or validation.

- **Missing compile-time vocabulary existence check**: Lessons reference words like "Mem'rii", "Bravek", "Ferek" without validation these exist in VocabularyData. Typo in lesson = broken reference. Would require code generation or unit tests to validate.

### Pedagogical Design Enhancements

- **Exercise answers displayed inline**: All exercises provide answers immediately visible (e.g., Lesson 46 line 2717-2720). Students see answers before attempting, reducing practice value. Consider spoiler text, separate answer key, or interactive quiz component.

- **No progressive difficulty enforcement**: Lesson 46 has trivial 4-word translations. Lesson 60 expects multi-paragraph story translation. Nothing enforces graduated complexity. Consider difficulty rating system or structured progression guidelines.

- **Example sentence complexity jumps**: Early lessons show simple sentences. Lesson 53 suddenly presents complex multi-clause constructions. Subjective assessment but may benefit from smoother difficulty curve review.

- **Final exercise fluency-level complexity**: Lesson 60 expects translation of 8-paragraph English story with perfect grammar, vocabulary selection, and cultural idioms. This is fluency-level work, not learning assessment. Consider simplifying or marking as "challenge exercise."

- **Review lessons lack source citations**: Lessons 57-59 claim to "review" vocabulary but never cite which original lessons introduced the words. Students can't trace back. Enhancement: Add "Introduced in Lesson X" references.

### Content Quality Enhancements

- **Seven Elements information delayed**: Lesson 46 mentions "Seven Elements" but doesn't list them until Lesson 60 (14 lessons later). Students need complete information when concept introduced. Consider listing all seven in Lesson 46 or creating dedicated lesson.

- **Cultural context verbosity**: Lesson 52 CulturalContext is 150+ words - too verbose for sidebar. Other lessons have 50-80 words. Consider moving extensive cultural notes to separate cultural guide or breaking into smaller chunks.

- **Cultural context repetition**: Seven Elements concept appears in Lessons 46, 52, and 60 with largely redundant explanations. Consider consolidating or cross-referencing to avoid repetition.

**Priority:** Low - All enhancements improve quality but current implementation is functional and meets requirements.

