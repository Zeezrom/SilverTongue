# SilverTongue - Phase 2 Epic Breakdown

## Overview

This document defines the Phase 2 epics for SilverTongue, focusing on actual language content creation and feature completion. Phase 1 (Epics 1-10) established the technical foundation and application infrastructure. Phase 2 (Epics 11-15) populates the application with real Premortal language content and completes the missing features.

## Phase 1 Completion Status

**What was completed in Phase 1 (Epics 1-10):**
- ✅ Complete application framework and technical infrastructure
- ✅ Design system and visual identity
- ✅ UI component structure (lessons, exercises, quizzes, assessments)
- ✅ Exercise and quiz mechanics (functional with placeholder data)
- ✅ Progress persistence infrastructure (LocalStorage, bookmarks)
- ✅ Responsive design and accessibility
- ✅ Performance optimization
- ✅ Deployment configuration and documentation

**What still needs completion:**
- ❌ Actual Premortal language content (currently placeholder data)
- ❌ 3 lessons exist but with filler content; need 42+ more lessons
- ❌ Passages page (currently "Coming Soon")
- ❌ Glossary page (currently "Coming Soon")
- ❌ Progress page (currently "Coming Soon")

## Phase 2 Scope: Content & Features

Phase 2 focuses on:
1. **Learning the Premortal language** from "Remembering Premortal" document
2. **Creating comprehensive curriculum** with 45 real lessons
3. **Implementing missing pages** (Passages, Glossary, Progress)
4. **Populating all content** with authentic Premortal language

## Language Learning Foundation

**Source Document:** `RememberingPremortaltxt.txt` (project root)

**Language Characteristics:**
- **Vocabulary:** 200+ words organized into 7 thematic categories
- **Grammar:** SVO structure, particles (e', i, Vek), modifiers follow nouns
- **Pronunciation:** Spanish vowels, glottal stop ('), every letter pronounced
- **Cultural Context:** 6 elemental magicks (Darkness, Light, Nature, Air, Fire, Water, Earth)
- **Usage:** Simple, context-driven, emotion-infused
- **Compound Formation:** Words combine to create complex meanings

**Thematic Categories:**
1. People & Beings (~15 words)
2. Nature & Elements (~20 words)
3. Emotions & Mind (~15 words)
4. Objects & Tools (~15 words)
5. Society & Culture (~15 words)
6. Qualities & Descriptions (~20 words)
7. Numbers & Quantities (~5 words)
8. Additional vocabulary (~95 words in complete dictionary)

**Example Authentic Text:** "Ahri's Song" - traditional song sung in Premortal with English interpretation provided

## Epic List - Phase 2

### Epic 11: Premortal Language Foundation & Data Architecture

**User Outcome:** The application has a structured, maintainable system for storing and accessing all Premortal language data

**What this delivers:**
- Complete Premortal vocabulary organized in structured data classes (200+ words)
- Grammar rules and patterns documented in code
- Language reference system accessible throughout the application
- Foundation for all lesson content, exercises, and assessments
- Structured data models for vocabulary entries (word, pronunciation, meanings, examples, cultural notes)
- Organized thematic categories matching "Remembering Premortal" structure

**Technical Implementation:**
- Create comprehensive `VocabularyData.cs` with all 200+ words
- Create `GrammarData.cs` with rules, particles, sentence patterns
- Create `CulturalData.cs` with elemental magick context, proverbs, traditions
- Create data models: `VocabularyEntry`, `GrammarRule`, `SentencePattern`, `CulturalContext`
- Organize data by thematic categories for curriculum progression
- Add pronunciation guides and usage examples for each vocabulary entry

**Why this matters:**
Without this foundation, we cannot create authentic lesson content. This epic establishes the "source of truth" for all Premortal language content used throughout the application.

**Estimated Stories:** 6-8 stories

---

### Epic 12: Complete Curriculum Creation (45 Lessons)

**User Outcome:** Users can progress through a comprehensive, professionally-designed curriculum that teaches genuine fluency in Premortal

**What this delivers:**
- 45 complete lessons with authentic Premortal content
- Replace placeholder content in existing 3 lessons
- Create 42 new lessons from scratch
- Each lesson includes: vocabulary, grammar concepts, cultural context, exercises, and quiz
- Progressive difficulty from beginner (basic sounds) to advanced (complex compound words, spiritual phrases)
- Alignment with "Remembering Premortal" pedagogy and structure

**Curriculum Structure (45 Lessons):**

**Foundation Block (Lessons 1-5):**
- Lesson 1: Sounds and Writing System (phonetics, pronunciation, apostrophe)
- Lesson 2: Basic Grammar Particles (e', i, pronouns)
- Lesson 3: Simple Sentences (SVO structure, first vocabulary)
- Lesson 4: Questions and Negation (key, naa)
- Lesson 5: Modifiers and Descriptions (adjectives following nouns)

**Vocabulary Building Blocks (Lessons 6-35):**

*People & Beings (Lessons 6-9):*
- Lesson 6: Basic Persons (Los, Maa'ywe, Naa'ywe)
- Lesson 7: Family Relationships (Raa'maa, parent terms)
- Lesson 8: Land Animals (Maalaam)
- Lesson 9: Birds, Fish, and Insects (Bik'bek, Tss, Sorb'ek, Snae)

*Nature & Elements (Lessons 10-14):*
- Lesson 10: Sun and Moon (Le'et, Strae'aa, Selest)
- Lesson 11: Earth and Stone (Ert, Rok, Titaa)
- Lesson 12: Water and Liquids (Waat'aa)
- Lesson 13: Plants and Nature (Nuu've)
- Lesson 14: Fire, Air, and Darkness (Kek'ek, Aar'aa, Kesh)

*Emotions & Mind (Lessons 15-18):*
- Lesson 15: Heart and Feelings (Hae't, emotions)
- Lesson 16: Mind and Wisdom (Rue, Naa't, knowledge)
- Lesson 17: Love and Affection (Kiki, Vaar'aa)
- Lesson 18: Good, Evil, and Will (Raast, Maal, Wil)

*Objects & Tools (Lessons 19-22):*
- Lesson 19: Tools and Devices (Hu'aak, Hu'aam)
- Lesson 20: Clothing and Containers (Rob, Yuvwae)
- Lesson 21: Materials and Shapes (Yaakaa, Rosu, Soorii, Suishy)
- Lesson 22: Movement and Travel (Towo)

*Society & Culture (Lessons 23-27):*
- Lesson 23: Home and Building (Vaa'saa, indoor vs outdoor)
- Lesson 24: Community and Groups (Vor, society)
- Lesson 25: Language and Communication (Het, Het'kaa, Yaamo)
- Lesson 26: Work and Creation (Wok, activity)
- Lesson 27: Wealth and Material (Maa, world concepts)

*Qualities & Descriptions (Lessons 28-31):*
- Lesson 28: Size and Position (Sil, Rey, Nii, Bor)
- Lesson 29: Colors (Wite, Rev, Vlu, Yel, Kesh, Kol)
- Lesson 30: Temperature and State (Krii, Kek'ek, physical qualities)
- Lesson 31: Change and Difference (Vwr, Nevwae)

*Numbers & Quantities (Lessons 32-34):*
- Lesson 32: Basic Numbers (Un, Tut, Vive)
- Lesson 33: Quantities and Counting (Mune, Rae)
- Lesson 34: Time Concepts (Tiem'et, time-related vocabulary)

*Advanced Grammar (Lesson 35):*
- Lesson 35: Contextual Phrasing and Vek (complex sentence structures)

**Cultural & Spiritual Immersion (Lessons 36-39):**
- Lesson 36: The Six Elements of Magick (Kesh, Le'et, Nuu've, Aar'aa, Kek'ek, Waat'aa + Ert)
- Lesson 37: Proverbs and Traditional Sayings (spiritual phrases)
- Lesson 38: Blessings and Battle Cries (Paladin phrases, elemental invocations)
- Lesson 39: Cultural Context from The Vault of Kings (story-world integration)

**Reading & Mastery (Lessons 40-45):**
- Lesson 40: Reading Practice - Simple Passages (short texts)
- Lesson 41: Reading Practice - Moderate Passages (longer narratives)
- Lesson 42: Ahri's Song - Line by Line Analysis (traditional song translation)
- Lesson 43: Compound Word Formation (creating complex meanings)
- Lesson 44: Advanced Sentence Construction (putting it all together)
- Lesson 45: Final Review and Certification Preparation (comprehensive review)

**Implementation Approach:**
- Each lesson is a separate story (45 stories total)
- Each story creates authentic content using VocabularyData and GrammarData from Epic 11
- Exercises and quizzes use real Premortal translations (no more placeholders)
- Progressive vocabulary introduction (new words build on previous lessons)
- Cultural context woven throughout, not isolated

**Technical Details:**
- Update `Data/LessonData.cs` to include all 45 lessons
- Create authentic exercises in `Data/ExerciseData.cs` for each lesson
- Create authentic quizzes in quiz data structures
- Ensure lesson unlocking logic accommodates 45 lessons
- Maintain existing component structure (no UI changes needed)

**Why this matters:**
This is the core content of the application. Without real, handcrafted Premortal lessons, the app is just a beautiful shell. This epic transforms SilverTongue into a legitimate language learning tool.

**Estimated Stories:** 45 stories (one per lesson) + 3 stories for framework setup

---

### Epic 13: Reading Passages Feature

**User Outcome:** Users can read and comprehend authentic Premortal passages, testing their reading fluency

**What this delivers:**
- Implement the Passages page (currently "Coming Soon" placeholder)
- Create 10-15 reading passages in Premortal at graded difficulty levels
- Each passage includes: Premortal text, English translation toggle, comprehension questions
- Passages drawn from The Vault of Kings world (story excerpts, cultural texts, traditional songs)
- Reading passages demonstrate real-world usage of vocabulary and grammar
- Users can test comprehension without seeing translation first

**Passage Types:**
- **Level 1 (Beginner):** Simple greetings and introductions (3-4 passages)
- **Level 2 (Intermediate):** Short narratives and descriptions (4-5 passages)
- **Level 3 (Advanced):** Complex texts and spiritual phrases (3-4 passages)
- **Cultural Texts:** Ahri's Song, traditional blessings, proverbs

**UI/UX Design:**
- Passage selection screen (list of passages with difficulty indicators)
- Passage reader with Premortal text displayed in EB Garamond font
- Translation toggle button (show/hide English translation)
- Comprehension questions after reading
- Progress tracking (which passages completed)

**Technical Implementation:**
- Create `Pages/Passages.razor` (replace "Coming Soon" page)
- Create `PassageData.cs` with all passage content
- Create `PassageReaderComponent.razor` for displaying passages
- Create `ComprehensionQuiz.razor` for post-reading questions
- Integrate with progress tracking (save completed passages)

**Why this matters:**
Reading authentic texts is crucial for language fluency. This feature lets users apply their vocabulary and grammar knowledge in real reading contexts, similar to how they'll read Premortal passages in The Vault of Kings books.

**Estimated Stories:** 8-10 stories

---

### Epic 14: Vocabulary Glossary Feature

**User Outcome:** Users can search, browse, and reference all Premortal vocabulary in a comprehensive glossary

**What this delivers:**
- Implement the Glossary page (currently "Coming Soon" placeholder)
- Searchable, filterable glossary of all 200+ Premortal words
- Each entry includes: Premortal word, pronunciation guide, English meanings, usage examples, cultural notes
- Organize by thematic categories or alphabetically
- Search by Premortal word or English meaning
- Filter by category, lesson introduced, or part of speech

**UI/UX Design:**
- Search bar at top of page
- Filter controls (category, lesson, part of speech)
- Alphabetical or categorical organization
- Vocabulary cards showing word details
- Click to expand for full definition, examples, and cultural context
- Responsive layout (grid on desktop, list on mobile)

**Technical Implementation:**
- Create `Pages/Glossary.razor` (replace "Coming Soon" page)
- Use VocabularyData from Epic 11 as data source
- Implement search algorithm (fuzzy matching for Premortal and English)
- Implement filter functionality
- Create `VocabularyCard.razor` component for displaying entries
- Add pronunciation audio or phonetic guides (optional enhancement)

**Why this matters:**
A comprehensive glossary is essential for learners to look up vocabulary while reading or reviewing. It serves as a quick reference tool and reduces frustration when encountering forgotten words.

**Estimated Stories:** 6-8 stories

---

### Epic 15: Enhanced Progress Tracking & Statistics

**User Outcome:** Users can view detailed progress statistics, achievements, and learning analytics

**What this delivers:**
- Implement the Progress page (currently "Coming Soon" placeholder)
- Comprehensive dashboard showing learning progress across all dimensions
- Lesson completion statistics (45 lessons, percentage complete)
- Vocabulary mastery tracking (words learned, words remaining)
- Quiz score history and trends
- Time spent learning (session duration tracking)
- Achievements and milestones (unlocking elements, completing categories)
- Visual charts and graphs (MudCharts integration)

**Dashboard Sections:**
1. **Overview:** Total progress percentage, lessons completed, certification status
2. **Lesson Progress:** Visual grid of all 45 lessons (completed, current, locked)
3. **Vocabulary Mastery:** Words learned by category, visual breakdown
4. **Assessment History:** Quiz scores over time, final test attempts
5. **Achievements:** Milestones reached (10 lessons complete, first element mastered, etc.)
6. **Learning Stats:** Total time spent, average session length, streak tracking

**UI/UX Design:**
- Dashboard layout with cards for each section
- Interactive charts using MudBlazor MudChart components
- Color-coded progress indicators (element colors for categories)
- Achievement badges with mystical styling
- Responsive layout adapting to mobile/tablet/desktop

**Technical Implementation:**
- Create `Pages/Progress.razor` (replace "Coming Soon" page)
- Create `ProgressStats.cs` model for analytics calculations
- Extend `ProgressData.cs` to track detailed statistics
- Implement chart components using MudCharts
- Create achievement system logic
- Save extended progress data to LocalStorage
- Calculate time spent using session timestamps

**Why this matters:**
Progress visibility increases motivation and engagement. Users need to see their advancement toward fluency, understand their strengths/weaknesses, and celebrate milestones. This transforms learning from abstract to concrete.

**Estimated Stories:** 10-12 stories

---

## Implementation Strategy

### Recommended Epic Order:

1. **Epic 11 first** (Language Foundation) - Everything else depends on this
2. **Epic 12 next** (45 Lessons) - Core content creation, most time-intensive
3. **Epic 14 then** (Glossary) - Uses vocabulary from Epic 11, supports lesson learning
4. **Epic 13 then** (Passages) - Tests reading comprehension, relies on vocabulary mastery
5. **Epic 15 last** (Progress Tracking) - Analytics layer, benefits from complete content

### Story Creation Approach:

**Epic 11:** Create all foundational data structures in 6-8 focused stories
**Epic 12:** Create lessons in blocks (5 lessons per story = 9 stories, or 1 lesson per story = 45 stories)
- Recommend: 1 story per lesson for maximum focus and quality
**Epic 13:** Create passages page and content in 8-10 stories
**Epic 14:** Create glossary page and functionality in 6-8 stories
**Epic 15:** Create progress dashboard in 10-12 stories

### Content Creation Principles:

1. **Authenticity:** All content must align with "Remembering Premortal" document
2. **Pedagogy:** Lessons follow natural language learning progression
3. **Context:** Cultural and spiritual context woven throughout
4. **Practice:** Every vocabulary word and grammar rule practiced in exercises
5. **Testing:** Comprehension verified through quizzes and reading passages
6. **Review:** Spaced repetition and cumulative review built into curriculum

### Quality Standards:

- Every vocabulary word from the dictionary appears in at least one lesson
- Every grammar rule explained with examples and practice
- Exercises use varied, authentic Premortal sentences
- Quizzes test understanding, not just memorization
- Cultural context connects language to The Vault of Kings world
- Passages provide real-world reading practice

## Success Criteria - Phase 2 Completion

**Phase 2 is complete when:**
- ✅ All 200+ vocabulary words structured in VocabularyData
- ✅ All grammar rules documented in GrammarData
- ✅ 45 complete lessons with authentic Premortal content
- ✅ 3 existing lessons updated with real content (no placeholders)
- ✅ Passages page functional with 10-15 reading texts
- ✅ Glossary page functional with searchable 200+ word database
- ✅ Progress page functional with comprehensive statistics dashboard
- ✅ Zero "Coming Soon" placeholder pages remain
- ✅ Users can achieve genuine fluency in Premortal

**Application Status After Phase 2:**
- Fully functional language learning application
- Complete curriculum teaching Premortal fluency
- All features implemented (no placeholders)
- Ready for user testing and feedback
- Ready for production launch and marketing

## Estimated Timeline

**Epic 11:** 2-3 weeks (foundational data creation)
**Epic 12:** 8-12 weeks (45 lessons - most intensive)
**Epic 13:** 2-3 weeks (passages feature)
**Epic 14:** 2-3 weeks (glossary feature)
**Epic 15:** 3-4 weeks (progress dashboard)

**Total Phase 2 estimate:** 17-25 weeks (4-6 months)

Note: Timeline assumes one developer working systematically through content creation. Parallel work on multiple epics could reduce duration but requires careful coordination.

## Risk Assessment

**High Risk Areas:**
1. **Content Quality:** Ensuring all 45 lessons are pedagogically sound and engaging
2. **Scope Creep:** Temptation to add more lessons or features during creation
3. **Consistency:** Maintaining consistent language usage across all 45 lessons
4. **Burnout:** Content creation is intensive; breaks and variety needed

**Mitigation Strategies:**
1. Use "Remembering Premortal" as authoritative reference for all content
2. Complete Epic 11 thoroughly before starting Epic 12
3. Review every 5 lessons for consistency and quality
4. Work on multiple epics in parallel to maintain variety and motivation

## Additional Considerations

**Future Enhancements (Post-Phase 2):**
- Audio pronunciation for all vocabulary words
- Interactive flashcard games
- Community features (leaderboards, sharing progress)
- Additional reading passages from published books
- Author commentary and cultural deep-dives
- Mobile app version (Blazor Hybrid)

**Content Maintenance:**
- Language evolves: plan for vocabulary additions
- User feedback integration: adjust lessons based on user difficulty reports
- Book releases: add new passages and cultural content as series expands
