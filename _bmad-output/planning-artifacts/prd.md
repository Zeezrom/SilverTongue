---
stepsCompleted: ['step-01-init', 'step-02-discovery', 'step-02b-vision', 'step-02c-executive-summary', 'step-03-success', 'step-04-journeys', 'step-05-domain', 'step-06-innovation', 'step-07-project-type', 'step-08-scoping', 'step-09-functional', 'step-10-nonfunctional', 'step-11-polish']
inputDocuments: ['RememberingPremortaltxt.txt']
workflowType: 'prd'
briefCount: 0
researchCount: 0
brainstormingCount: 0
projectDocsCount: 0
classification:
  projectType: 'web_app'
  domain: 'edtech'
  complexity: 'medium'
  projectContext: 'greenfield'
  techStack: 'blazor'
  platform: 'browser-based'
---

# Product Requirements Document - SilverTongue

**Author:** Matt
**Date:** 2026-03-30

## Executive Summary

SilverTongue is a web-based language learning application that teaches Premortal, the constructed ancient language from The Vault of Kings fantasy book series. The app transforms casual readers into initiated insiders by enabling them to read entire chapters and passages in the books written exclusively in Premortal - content that remains hidden to readers who haven't learned the language.

**Target Users:** Fans of The Vault of Kings series who want deeper connection to the story world and access to hidden narrative content.

**Problem Solved:** Readers encounter Premortal passages in the books but cannot understand them. Current alternatives (translation guides, glossaries) provide answers without the journey. SilverTongue provides structured, gamified progression from beginner to fluency, unlocking story comprehension through genuine language acquisition.

**Success Vision:** Readers achieve fluency in Premortal, enabling them to read all story content without translation. A community of Premortal speakers emerges who can converse with the author at events and with each other, creating an inner circle of deeply engaged fans.

### What Makes This Special

**Story-Integrated Learning:** Unlike novelty constructed language apps (Klingon, Elvish), learning Premortal has immediate narrative payoff. Every lesson unlocks comprehension of specific story passages, creating continuous motivation through story revelation rather than abstract achievement badges.

**Living Language with Emotional Depth:** Premortal vocabulary is built around spiritual and emotional essence, not just functional communication. Words carry meaning that connects to emotion, mythology, and the elemental magic system of the world. The language is actively spoken by its creator (the author), making it a living bridge between fans and the story universe.

**Access as Reward:** True fans earn access to story content that casual readers never see. The app doesn't just teach a language - it grants the key to hidden knowledge, transforming language learning from academic exercise to narrative discovery.

## Project Classification

**Project Type:** Web Application (Blazor)
**Domain:** Educational Technology
**Complexity:** Medium
**Project Context:** Greenfield (new build)
**Platform:** Browser-based
**Deployment:** Private initially (author use and testing), with planned publication to author's website for fan access

## Success Criteria

### User Success

Users achieve fluency in Premortal when they:
- **Complete all lessons and exercises** in the sequential curriculum
- **Pass the vocabulary flashcard test** covering all ~200 Premortal words
- **Pass the grammar test** demonstrating understanding of sentence structure, particles, and modifiers

**Functional Outcomes of Fluency:**
- Read and comprehend all Premortal passages in The Vault of Kings books without translation
- Hold basic conversations in Premortal with the author at events or with other learners
- Write and speak original sentences correctly in Premortal
- Understand the spiritual and emotional depth of vocabulary, not just literal translations

**Success Moment:** The "aha!" moment occurs when learners realize they can read a Premortal passage in the books and fully understand both meaning and emotional resonance without referring back to the app.

### Business Success

**Phase 1 - Author Mastery (Months 1-3):**
- Author (Matt) achieves native-level fluency and confidence in Premortal
- Speaking feels natural and effortless, as if born speaking the language
- Author can confidently demonstrate the language at events

**Phase 2 - Public Launch (Months 3-6):**
- App is polished to professional quality standards
- Successfully embedded in existing Wix website via iframe
- Author feels confident advertising SilverTongue to reader base
- Readers actively engage with the app

**Key Success Metric:** Readers report that learning Premortal is **FUN and enjoyable**, not just educational. Engagement and satisfaction are as important as completion rates.

**Long-term Vision:**
- Community of fluent Premortal speakers emerges
- Fans quote Premortal to each other at events and on social media
- Readers provide testimonials about deepened connection to The Vault of Kings through language learning

### Technical Success

**Core Technical Requirements:**
- **Progress Persistence:** User progress automatically saves via browser LocalStorage, persisting across sessions
- **Bookmark System:** Users can export/import progress codes to transfer between devices or browsers
- **Performance:** Lesson loads complete within 1-2 seconds maximum
- **Wix Integration:** App successfully embeds in Wix website via iframe with no integration issues
- **Input Handling:** Regular apostrophe (') input works seamlessly for glottal stop notation
- **No Database Required:** All functionality operates client-side without backend database dependencies
- **Browser Compatibility:** Works reliably in modern browsers (Chrome, Firefox, Safari, Edge)

**Reliability Standards:**
- Zero data loss of user progress when using LocalStorage correctly
- Exercises provide accurate feedback on answers
- Tests score correctly and consistently

### Measurable Outcomes

**Author Metrics:**
- Author completes 100% of curriculum and achieves subjective fluency confidence
- App successfully deploys to Wix site and receives public traffic

**User Engagement Metrics (Aspirational):**
- Completion rate: % of users who finish all lessons and pass final tests
- Session engagement: Average time spent per session
- Return rate: % of users who return after first session
- Qualitative feedback: User testimonials about enjoyment and learning experience

## User Journeys

### Journey 1: Sam - The Initiated Insider (Primary User - Success Path)

**Sam, 14, dedicated fan of The Vault of Kings**

**Opening Scene: The Book Signing Discovery**

Sam waits nervously in line at the book signing, clutching his worn copy of The Vault of Kings. He's read the series three times, and there's one thing that's been driving him crazy - the Premortal passages. He's tried to decode them, compared them across chapters, but they remain mysterious.

When he reaches the front of the line, he asks Matt: "What does the song in Chapter 12 actually mean? The one Ahri sings in Premortal?"

Matt smiles. "You can find out yourself. Premortal isn't just flavor text - it's a real language I spent years developing. Every passage means something specific. I even built an app called SilverTongue that teaches it."

Sam's eyes widen. A real language. An app. A way to unlock the hidden parts of the story he loves.

**Rising Action: First Steps**

That night, Sam navigates to Matt's website and finds SilverTongue embedded on the page. No signup, no barriers - just a "Start Learning" button.

He clicks it.

**Lesson 1: Sounds and Writing** appears. The interface is clean, welcoming. He learns that vowels follow Spanish pronunciation, that every letter is spoken. He types his first Premortal word: "raast" (good). The app confirms - correct! A little progress bar fills slightly.

The lessons flow: grammar particles, basic vocabulary, simple sentence construction. Each lesson has interactive exercises - translate this, build that sentence, identify the meaning. Sam gets some wrong, but the app explains why and lets him retry. No judgment, just learning.

After an hour, Sam realizes he can read simple Premortal sentences. He opens his book to a passage he's seen dozens of times and suddenly recognizes words: "Le'et" (sun), "kiki" (love), "mii" (I). They're starting to click.

**Weeks Pass: Building Fluency**

Sam returns every few days, sometimes daily when he's hooked. The app remembers exactly where he left off - Lesson 8, halfway through the grammar exercises. He unlocks lessons sequentially, building on previous knowledge.

Some sessions are harder than others. Lesson 14 on compound concepts trips him up - he fails the quiz twice. But the app generates new practice exercises, fresh examples that help the pattern click. He passes on the third try.

He starts experimenting - opening his book between lessons, trying to read Premortal passages before he's "supposed to." Some make sense now. Others remain mysterious, teasing knowledge that's coming soon.

**Climax: The Final Tests**

Three months later, Sam reaches the end. The app presents two final challenges:
- **Vocabulary Flashcard Test:** All ~200 words, random order
- **Grammar Test:** Build sentences, identify particles, demonstrate understanding

His heart races. This is it - proof he's really learned this.

He takes the vocabulary test. Card after card - "Waat'aa" (water), "Kek'ek" (fire), "Het'kaa" (path/doctrine). He knows them. Not just their translations, but their spiritual meanings, their emotional weight. He aces it.

The grammar test is harder, but he works through it methodically. Subject-verb-object. Modifiers follow nouns. Particles connect ideas. He finishes. The app processes his answers.

**Result: FLUENT**

A message appears: "Congratulations! You are now fluent in Premortal. You can read all passages in The Vault of Kings and speak with other learners."

The app offers a bookmark code to save his progress, but Sam doesn't need it - he's done. He's achieved what he set out to do.

**Resolution: The Payoff**

Sam reopens his book. This time, when he reaches the Premortal passages, he doesn't skip them. He reads them fluently, understanding not just the words but the emotion, the mythology, the spiritual depth woven into every line.

Ahri's song in Chapter 12 - the one that started this whole journey - finally makes complete sense. He understands why she sings it, what the words mean to the magic of Nature, how they connect to the elemental system. It's beautiful.

He texts his friend who also reads the series: "Dude, I learned Premortal. The passages aren't just decoration - they're actual story."

His friend: "Wait, you can DO that?"

Sam grins. He's part of the inner circle now. He's fluent in the sacred language.

### Journey 2: Matt - The Language Creator (Author/First User - Mastery Path)

**Matt Taylor, author and creator of Premortal**

**Opening Scene: The Credibility Challenge**

Matt has spent years developing Premortal - the grammar structure, the ~200 word vocabulary, the spiritual and emotional depth built into every term. He's written it into The Vault of Kings, weaving entire passages and songs in the ancient language. It's real. It's complete.

But there's a problem: Matt created it on paper. He knows the rules intellectually, but he doesn't *speak* it fluently. Not the way someone who grew up with a language speaks it. When he looks at a Premortal passage in his own book, he sometimes has to think about it, reference his notes, double-check his own grammar.

This won't work. If he tells readers "you can learn this language" and then can't demonstrate it himself confidently at events, his credibility crumbles. If someone asks "how do you say 'I give knowledge to the people'?" and he has to pause, look uncertain, or check his notes - they'll assume the language is fake. Aesthetic decoration, not real linguistic construction.

Matt needs to become *the* authority on Premortal. Not just its creator on paper, but its most fluent living speaker.

**Rising Action: Building SilverTongue and Learning His Own Language**

Matt builds SilverTongue with a dual purpose: teach fans, but first, teach himself. He feeds the complete "Remembering Premortal" document into the app's curriculum design. Every grammar rule, every vocabulary word, every cultural context note.

Then he becomes his own first student.

**Week 1: The Foundations**

Matt starts at Lesson 1, even though he "knows" this material. Sounds and writing. Subject-verb-object structure. Grammar particles: e', i, Vek. He works through the exercises like any other learner.

Something happens that surprises him: the exercises reveal gaps. He created the rule that modifiers follow nouns, but when the app asks him to construct "good small person" (Los raast sil), he instinctively puts "sil" before "raast." Wrong. The app corrects him. He created the rule but hasn't internalized it.

This is exactly what he needs. Not just knowing the rules intellectually, but drilling them until they're automatic.

**Weeks 2-6: Drilling to Fluency**

Matt progresses through every lesson methodically. Translation exercises force him to think in Premortal, not just translate from English. Writing exercises make him construct original sentences without referencing his grammar notes.

He fails lessons sometimes. Lesson 9 on compound concepts - he has to retry the quiz. Lesson 15 on contextual phrasing with "Vek" - he gets the particle placement wrong twice before it clicks.

The app doesn't judge. It just presents new exercises, reinforces the patterns, lets him try again. Slowly, the language moves from his notes into his muscle memory.

He tests himself outside the app: looks at Premortal passages in his own books and translates them aloud without checking his reference documents. Tries to improvise sentences: "Vek Le'et, mii e' wok i raast!" (For the Light, I work for good!) It flows. It feels natural.

**Week 8: The Confidence Test**

Matt reaches the final assessments. Vocabulary flashcard test - all 200 words. He knows he created these words, but can he recall them instantly, without hesitation?

He takes the test. The flashcards fly by. "Nuu've" (nature), "Hae't" (feelings), "Sorb'ek" (insect). He knows them. Not from his notes - from drilling them dozens of times through the app. He aces it.

Grammar test next. Construct complex sentences. Identify particle usage. Demonstrate understanding of modifiers and compound concepts. He works through it confidently. Pass.

**Climax: The Public Demonstration**

A month later, Matt is at a book signing. A reader approaches and says, "I heard you can actually learn Premortal. Is that real, or is it just made-up fantasy words?"

Matt smiles. "It's real. Ask me to say anything in Premortal."

The reader thinks. "How do you say... 'I love the story you created'?"

Without hesitation, Matt responds: "Mii e' kiki i het'kaa wvae e' wok."

The reader's eyes widen. "Wait, you actually speak it?"

"Want to learn it yourself?" Matt gestures to a poster advertising SilverTongue.

Another reader overhears and asks a harder question: "What does Ahri's song in Chapter 12 mean line by line?"

Matt recites it from memory in Premortal, then translates each line fluidly. He doesn't check notes. He doesn't hesitate. The language is in him now, not just on paper.

**Resolution: Living Authority**

Matt isn't just the creator of Premortal anymore - he's its most fluent living speaker. When he demonstrates the language at events, fans see immediately that this isn't aesthetic decoration. It's real, functional, complete.

SilverTongue didn't just teach his readers. It taught him. And now when he says "The Vault of Kings contains a fully-fledged language," he can prove it on the spot.

His confidence is absolute. Premortal isn't just something he created - it's something he *speaks*.

## Innovation & Novel Patterns

### Detected Innovation Areas

SilverTongue introduces three genuinely innovative patterns in language learning and educational technology:

**1. Story-Integrated Learning Model**

Unlike traditional language learning applications that use abstract gamification (streaks, badges, leaderboards), SilverTongue uses **narrative payoff as the primary motivator**. Each lesson unlocks comprehension of specific story passages in The Vault of Kings books. Learners aren't chasing arbitrary achievement metrics - they're gaining access to hidden knowledge that casual readers cannot access.

This creates an **initiation model** where fluency transforms readers from passive observers into initiated insiders. The motivation is intrinsic and story-driven rather than extrinsic and game-driven. Language learning becomes the key to hidden narrative content, transforming it from academic exercise to treasure hunt.

**2. Premortal's Linguistic Design Philosophy**

Most constructed languages (Klingon, Elvish, Esperanto) prioritize either linguistic complexity or cultural flavor. Premortal takes a radically different approach:

- **Extreme Minimalism:** ~200 total words make complete fluency genuinely achievable (not aspirational)
- **Emotional/Spiritual Essence:** Words carry meaning beyond literal translation, connecting to mythology and elemental magic
- **Context-Based Grammar:** Tense, plurality, and nuance derived from context rather than explicit marking, reducing cognitive load
- **Phonetic Accessibility:** No silent letters, Spanish vowel sounds, regular pronunciation rules - learn once, apply everywhere

This combination of **achievable mastery + emotional depth** is unique among constructed languages. Learners can reach native-level fluency rather than perpetual intermediate competence.

**3. AI-Learns-Then-Teaches Curriculum Model**

Traditional language learning app development follows: Creator → Human curriculum designers → Hand-crafted exercises → Static content.

SilverTongue pioneers an **AI-as-expert-learner-turned-teacher** model:
- AI (Claude) learns Premortal to expert fluency from the "Remembering Premortal" documentation
- AI generates curriculum based on its mastery, not template-filling
- AI creates dynamic practice exercises with genuine linguistic understanding
- Content adapts on retry with fresh examples reinforcing patterns

**Validation Proof:** The language creator (Matt) becomes the first student. If the AI-generated curriculum can correct the creator's own mistakes and guide him to native fluency in his own language, it demonstrates genuine linguistic understanding rather than pattern-matching.

### Market Context & Competitive Landscape

**Traditional Language Learning Apps:**
- Duolingo, Rosetta Stone, Babbel: Abstract gamification, streaks, badges
- Motivation through external rewards and social pressure
- Generalized languages with broad applicability

**Constructed Language Apps:**
- Klingon Language Institute, Duolingo Klingon/High Valyrian: Academic or novelty learning
- No narrative integration with source material
- Learning for its own sake or fan credibility

**No Known Precedent For:**
- Language learning that literally unlocks hidden narrative content in books
- Story revelation as primary motivation mechanism
- AI-learns-first curriculum generation approach
- Constructed language designed specifically for achievable fluency (~200 words)

### Validation Approach

**Author-as-First-Student Validation:**
- Matt (creator) completes entire curriculum before public launch
- Success metric: Native-level confidence and instant recall in public demonstrations
- Proof of concept: If creator achieves fluency using AI-generated curriculum, system works

**Story-Integration Validation:**
- Compare user engagement patterns to traditional language apps
- Measure completion rates (hypothesis: higher due to narrative motivation)
- Track return rates and session persistence
- Qualitative feedback: Do users report story access as motivating factor?

**AI Teaching Quality Validation:**
- Creator validates accuracy of all AI-generated exercises
- Exercises must teach correctly, even correcting creator's mistakes
- Fresh content on retry must reinforce patterns, not confuse learners

### Risk Mitigation

**Risk: Language Too Difficult**
- Mitigation: Premortal's minimalism (~200 words, context-based grammar) reduces complexity
- Sequential gating ensures strong foundation before advanced concepts
- Retry mechanism with fresh exercises prevents frustration without repetition fatigue

**Risk: AI Teaching Incorrectly**
- Mitigation: Creator validation of all curriculum before public launch
- Author becomes first student and catches errors during personal learning journey
- Continuous refinement based on creator's fluency testing

**Risk: Story Access Creates Frustration**
- Mitigation: Transparent messaging - readers know upfront that fluency unlocks content
- Language designed for achievability, not perpetual learning
- Clear completion criteria (vocabulary test + grammar test = fluent)

**Risk: Static Content Gets Boring**
- Mitigation: AI generates varied exercises on retry
- Multiple exercise types per lesson (translation, writing, sentence construction)
- Fresh practice content prevents monotony while reinforcing patterns

## Web Application Specific Requirements

### Project-Type Overview

SilverTongue is a Single Page Application (SPA) built with Blazor WebAssembly. The SPA architecture enables instant navigation between lessons without page reloads, creating a fluid learning experience. Content loads once at initial page load, with subsequent lesson transitions happening client-side for optimal performance and engagement.

### Technical Architecture Considerations

**Single Page Application (SPA) Architecture:**
- Blazor WebAssembly for client-side execution
- All lesson content and exercise logic runs in the browser
- Instant navigation between lessons (no page reloads)
- Progressive loading: initial app shell loads first, lessons load on-demand
- State management handled client-side via LocalStorage

**Why SPA for SilverTongue:**
- Sequential lesson progression benefits from instant transitions
- Exercise interactions need immediate feedback without round-trips
- User progress tracking requires persistent client-side state
- Offline-capable once loaded (no server dependencies after initial load)

### Browser Compatibility

**Supported Browsers:**
- Chrome (last 2 versions)
- Firefox (last 2 versions)
- Safari (last 2 versions)
- Edge (last 2 versions)

**Browser Feature Requirements:**
- LocalStorage API (for progress persistence)
- ES6+ JavaScript support (Blazor WASM compilation target)
- WebAssembly support (required for Blazor)
- CSS Grid and Flexbox (for responsive layouts)

**Not Supporting:**
- Internet Explorer (any version)
- Legacy browsers without WebAssembly support
- Mobile browsers older than 2 years

### Responsive Design Strategy

**Desktop-First Approach:**
- Primary design optimized for desktop/laptop screens (1024px+ width)
- Keyboard and mouse interactions prioritized
- Larger text input areas for writing exercises
- Multi-column layouts where appropriate

**Responsive Breakpoints:**
- Desktop: 1024px and above (primary target)
- Tablet: 768px - 1023px (responsive adaptation)
- Mobile: 320px - 767px (responsive adaptation)

**Mobile Adaptations:**
- Single-column lesson layout
- Touch-friendly button sizing (minimum 44px tap targets)
- Simplified navigation for smaller screens
- Adjusted font sizes for readability on mobile
- Progress indicators adapt to smaller viewports

**Not Required:**
- Mobile-specific features (geolocation, camera, push notifications)
- Native app wrappers (PWA features)
- Offline-first design (although SPA enables some offline capability)

### Performance Targets

**Initial Load Performance:**
- First Contentful Paint (FCP): < 2 seconds on broadband
- Time to Interactive (TTI): < 3 seconds on broadband
- Total initial load (including Blazor WASM): < 5 seconds

**Runtime Performance:**
- Lesson transitions: < 200ms (instant feel)
- Exercise feedback: < 100ms (immediate response)
- Progress save operations: < 50ms (imperceptible)
- Memory usage: < 150MB for entire app session

**Asset Optimization:**
- Blazor WASM trimming enabled (reduce bundle size)
- Lesson content lazy-loaded (not all at once)
- CSS and JavaScript minified
- Images optimized (if any graphics used)

### SEO Strategy

**SEO Not Required:**
- App embedded in Wix site (Wix handles site-level SEO)
- Users discover through author's website navigation, not search engines
- Lesson content intentionally not indexed (learning experience is sequential, not searchable)
- No meta tags, schema markup, or sitemap generation needed for app itself

**Wix Site SEO (Handled by Wix):**
- Landing page describing SilverTongue indexed by search engines
- Author's existing site SEO directs traffic to app
- App itself is a tool, not content to be discovered

### Accessibility Level

**Accessibility Requirements:**
- Not targeting WCAG compliance for MVP
- Standard HTML semantics (for basic screen reader compatibility)
- Keyboard navigation not required beyond browser defaults
- No high-contrast mode or screen reader optimizations

**Rationale:**
- MVP focuses on core learning functionality
- Target audience (book fans) not identified as requiring accessibility accommodations
- Accessibility can be added post-MVP if needed

**Future Consideration:**
- If user feedback requests accessibility features, can be added in growth phase
- Standard HTML structure provides baseline for future accessibility enhancements

### Implementation Considerations

**Blazor WebAssembly Specifics:**
- .NET 6+ runtime required
- Client-side only (no server-side rendering)
- LocalStorage accessed via JavaScript interop
- Regular apostrophe (') input works natively in Blazor forms

**State Management:**
- User progress stored in browser LocalStorage as JSON
- No external state management library needed (Blazor component state sufficient)
- Bookmark export/import serializes LocalStorage state to base64 string

**Iframe Embedding for Wix:**
- App hosted as standalone Blazor WASM site
- Wix embeds via iframe element
- Responsive iframe sizing (width: 100%, height: auto or fixed)
- No cross-origin issues (app runs independently)

**No Backend Required:**
- All functionality client-side
- No API endpoints, authentication, or database
- Lesson content bundled with app at build time
- Exercise validation logic runs in browser

## Project Scoping & Phased Development

### MVP Strategy & Philosophy

**MVP Approach:** Problem-Solving MVP

SilverTongue's MVP validates the core hypothesis: Can AI-generated curriculum teach Premortal to complete fluency, making hidden story content accessible to dedicated fans?

The MVP proves this by delivering a complete learning path from beginner to fluent, enabling both the language creator (Matt) and superfans (like Sam) to achieve native-level mastery. Success is measured not by feature count, but by **functional fluency achievement** - users can read all Premortal passages in The Vault of Kings without translation.

**MVP Philosophy:**
- Complete, not comprehensive: Full curriculum coverage with essential exercise types, not every possible learning feature
- Self-validating: Author becomes first student, proving the AI-generated curriculum works
- Story-integrated motivation: Narrative payoff drives completion, not gamification gimmicks
- Technical simplicity: Client-side only, no backend complexity, embeddable immediately

**Resource Requirements:**
- Development: 1 developer (Matt) with Blazor/C# experience
- Content: AI (Claude) generates curriculum from "Remembering Premortal" documentation
- Timeline: 3-6 months (author mastery phase + polish for public launch)

### MVP Feature Set (Phase 1)

**Core User Journeys Supported:**
- **Matt's Journey:** Author achieves native-level fluency to demonstrate credibility at events
- **Sam's Journey:** Dedicated fan progresses from beginner to fluent, unlocking hidden book passages

**Must-Have Capabilities:**

**Curriculum & Learning:**
- Complete beginner-to-fluency lesson progression
- All ~200 Premortal vocabulary words covered
- Grammar rules, sentence structure, and cultural context taught
- Sequential lesson unlocking (users must complete in order)
- Lessons based on "Remembering Premortal" chapter structure

**Exercise Types:**
- Translation exercises (English ↔ Premortal)
- Writing practice with immediate feedback
- Sentence construction exercises
- Grammar application exercises

**Assessment & Certification:**
- Per-lesson quizzes gating progression
- Final vocabulary flashcard test (all ~200 words, random order)
- Final grammar test (sentence construction, particles, modifiers)
- Fluency certification upon completion

**Progress Management:**
- Automatic progress saving via LocalStorage
- Bookmark export/import for device portability
- Progress indicators showing lesson completion status
- Return-user experience (seamless pickup from last position)

**Technical Foundation:**
- Blazor WebAssembly SPA
- Desktop-first responsive design
- Modern browser support (Chrome, Firefox, Safari, Edge - last 2 versions)
- Iframe embeddable for Wix integration
- 1-2 second load times maximum
- No backend or database dependencies

**Content Generation:**
- AI (Claude) learns Premortal from documentation
- AI generates practice exercises with linguistic understanding
- Dynamic exercise content on retry (fresh examples, not repetition)
- Content bundled with app at build time

### Post-MVP Features

**Phase 2 - Growth Features:**

**Enhanced Engagement:**
- Leaderboards showing completion milestones
- Community features (forums, user profiles)
- Achievement badges beyond lesson completion
- Progress visualization and detailed statistics
- Social sharing of fluency certification

**Story Integration:**
- Link specific lessons to book chapters containing Premortal passages
- "Unlock this passage" feature showing which book sections are now readable
- Reading practice using actual book excerpts
- Chapter-by-chapter unlock notifications

**Advanced Learning:**
- Spaced repetition system for vocabulary retention
- Timed challenges and speed exercises
- Advanced conversation practice scenarios
- Difficulty adjustment based on user performance

**Technical Enhancements:**
- Multi-device sync (cloud-based progress storage)
- Offline mode with service workers
- Progressive Web App (PWA) capabilities
- Enhanced accessibility features (WCAG compliance)

**Phase 3 - Vision (Future Expansion):**

**Audio Features:**
- Pronunciation guides (if audio recordings become available)
- Listening comprehension exercises
- Speaking practice with recording feedback
- Voice recognition for pronunciation validation

**Community Expansion:**
- Multiplayer learning games
- User-generated content submission (fan-created exercises)
- Fan conversation practice matchmaking
- Live events integration (practice sessions with author)
- Integration with book reading apps or platforms

**Author Tools:**
- Analytics dashboard to track community engagement
- Content management system for adding lessons/vocabulary
- A/B testing framework for curriculum optimization
- Integration with broader fan community platform

**Platform Expansion:**
- Native mobile apps (iOS/Android)
- Integration with e-reader platforms
- Browser extension for in-book translation assistance
- API for third-party integrations

### Risk Mitigation Strategy

**Technical Risks:**

**Risk:** AI generates incorrect or confusing curriculum
- **Mitigation:** Author validation phase - Matt completes entire curriculum as first student, catching errors before public launch
- **Validation:** If AI can correct the language creator's mistakes and guide him to fluency, proves genuine linguistic understanding
- **Fallback:** Manual curriculum review and correction if AI-generated content has systematic issues

**Risk:** Blazor WASM performance issues on older devices
- **Mitigation:** Target modern browsers only (last 2 versions), no legacy support
- **Validation:** Performance testing during author mastery phase on multiple devices
- **Fallback:** Optimize bundle size via trimming and lazy loading if performance targets missed

**Risk:** LocalStorage data loss (browser cache clearing, device change)
- **Mitigation:** Bookmark export/import system for manual backup
- **Validation:** Test bookmark restoration across devices and browsers
- **Fallback:** Phase 2 adds cloud sync if LocalStorage proves insufficient

**Market Risks:**

**Risk:** Language too difficult, readers give up
- **Mitigation:** Premortal's minimalist design (~200 words, context-based grammar) ensures achievability
- **Validation:** Author's fluency achievement proves difficulty is appropriate
- **Fallback:** Add difficulty levels or optional hints if completion rates are low

**Risk:** Story-integration motivation insufficient, completion rates low
- **Mitigation:** Transparent messaging upfront - readers know what they're unlocking
- **Validation:** Track completion rates and user feedback after Phase 2 launch
- **Fallback:** Add traditional gamification (streaks, badges) if narrative payoff alone insufficient

**Risk:** Small target audience (only Vault of Kings readers)
- **Mitigation:** MVP intentionally focused on superfans, not mass market
- **Validation:** Success measured by dedicated fan engagement, not total user count
- **Fallback:** If successful, model can expand to other constructed languages or authors

**Resource Risks:**

**Risk:** Development takes longer than expected
- **Mitigation:** Solo developer (Matt) controls timeline, no external dependencies
- **Validation:** Author mastery phase provides buffer time for development iteration
- **Fallback:** Launch with fewer lessons initially, add advanced content post-MVP

**Risk:** AI curriculum generation requires extensive manual correction
- **Mitigation:** AI has already demonstrated Premortal understanding in this PRD process
- **Validation:** Test AI-generated exercises during early development
- **Fallback:** Blend AI generation with manual exercise creation if needed

**Risk:** Limited budget for hosting/infrastructure
- **Mitigation:** Client-side only architecture eliminates backend hosting costs
- **Validation:** Static site hosting (GitHub Pages, Netlify) supports Blazor WASM for free/minimal cost
- **Fallback:** Basic hosting sufficient for MVP; upgrade only if Phase 2 adds backend features

## Functional Requirements

### Learning & Curriculum

- **FR1:** Users can access a structured curriculum progressing from beginner to fluent in Premortal
- **FR2:** Users can view lesson content covering vocabulary, grammar rules, sentence structure, and cultural context
- **FR3:** Users can access all ~200 Premortal vocabulary words across the curriculum
- **FR4:** Users can only access lessons they have unlocked through sequential progression
- **FR5:** Users can view their current lesson position in the overall curriculum
- **FR6:** Users can navigate to the next lesson upon completing the current lesson's requirements
- **FR7:** System provides explanations of Premortal grammar particles (e', i, Vek)
- **FR8:** System provides explanations of Premortal sentence structure (SVO pattern)
- **FR9:** System provides cultural and mythological context for vocabulary words

### Exercises & Practice

- **FR10:** Users can complete translation exercises (English → Premortal)
- **FR11:** Users can complete translation exercises (Premortal → English)
- **FR12:** Users can complete writing practice exercises with text input
- **FR13:** Users can complete sentence construction exercises
- **FR14:** Users can complete grammar application exercises
- **FR15:** Users receive immediate feedback on exercise correctness
- **FR16:** Users receive explanations when answers are incorrect
- **FR17:** Users can retry exercises after receiving feedback
- **FR18:** System generates varied exercise content on retry attempts
- **FR19:** Users can input Premortal text using regular apostrophe (') for glottal stops

### Assessment & Certification

- **FR20:** Users must pass per-lesson quizzes to unlock subsequent lessons
- **FR21:** Users can take a final vocabulary flashcard test covering all ~200 words
- **FR22:** Users can take a final grammar test covering sentence construction, particles, and modifiers
- **FR23:** System presents vocabulary test words in random order
- **FR24:** System evaluates assessment responses for correctness
- **FR25:** Users receive fluency certification upon passing both final assessments
- **FR26:** Users can view their certification status

### Progress Management

- **FR27:** System automatically saves user progress to browser LocalStorage
- **FR28:** System persists progress across browser sessions
- **FR29:** System remembers user's exact lesson position when returning
- **FR30:** Users can export their progress as a bookmark code
- **FR31:** Users can import a bookmark code to restore progress
- **FR32:** System restores progress on a different device or browser when bookmark code is imported
- **FR33:** Users can view progress indicators showing lesson completion status
- **FR34:** Users can see which lessons are completed, current, and locked

### User Experience & Interface

- **FR35:** Users can start learning without signup or authentication
- **FR36:** Users can navigate between lessons with instant transitions (no page reloads)
- **FR37:** Users can access the application on desktop browsers (Chrome, Firefox, Safari, Edge)
- **FR38:** Users can access the application on tablet devices with responsive layout
- **FR39:** Users can access the application on mobile devices with responsive layout
- **FR40:** System loads lessons within 1-2 seconds
- **FR41:** System provides exercise feedback within 100ms of submission
- **FR42:** System saves progress operations within 50ms (imperceptible to user)

### Content Generation & Quality

- **FR43:** System provides exercise content generated by AI with linguistic understanding of Premortal
- **FR44:** System ensures exercise correctness aligns with "Remembering Premortal" documentation
- **FR45:** System provides accurate feedback that teaches correct Premortal usage
- **FR46:** System generates exercises covering all vocabulary, grammar, and usage patterns

### Deployment & Integration

- **FR47:** System operates entirely client-side without backend dependencies
- **FR48:** System can be embedded in a Wix website via iframe
- **FR49:** System functions correctly when embedded in an iframe without cross-origin issues

## Non-Functional Requirements

### Performance

**Load Performance:**
- **NFR-P1:** Initial app load (First Contentful Paint) completes within 2 seconds on broadband connections
- **NFR-P2:** App becomes interactive (Time to Interactive) within 3 seconds on broadband connections
- **NFR-P3:** Complete Blazor WASM bundle load completes within 5 seconds on broadband connections

**Runtime Performance:**
- **NFR-P4:** Lesson transitions complete within 200 milliseconds (perceived as instant)
- **NFR-P5:** Exercise submission feedback displays within 100 milliseconds
- **NFR-P6:** Progress save operations complete within 50 milliseconds (imperceptible to user)
- **NFR-P7:** Lesson content rendering completes within 500 milliseconds after transition

**Resource Usage:**
- **NFR-P8:** Total application memory usage remains below 150MB during typical learning session
- **NFR-P9:** Application maintains responsive UI (60fps animations) throughout lesson interactions

**Optimization:**
- **NFR-P10:** Blazor WASM bundle size minimized through trimming and compression
- **NFR-P11:** Lesson content lazy-loads (not all lessons loaded at initial startup)

### Integration

**Wix Iframe Embedding:**
- **NFR-I1:** Application functions correctly when embedded in Wix website iframe
- **NFR-I2:** No cross-origin security errors when embedded in iframe
- **NFR-I3:** Application adapts responsively to iframe dimensions
- **NFR-I4:** LocalStorage functions correctly within iframe context
- **NFR-I5:** Bookmark export/import works correctly when app is iframe-embedded

**Standalone Hosting:**
- **NFR-I6:** Application can be hosted on static site hosting (GitHub Pages, Netlify, etc.)
- **NFR-I7:** No server-side dependencies required for deployment
- **NFR-I8:** Application serves entirely from CDN or static host

### Security & Data Privacy

**Client-Side Security:**
- **NFR-S1:** Application uses HTTPS for all content delivery
- **NFR-S2:** No sensitive user data transmitted over network (all client-side)
- **NFR-S3:** LocalStorage data limited to progress state (no PII)
- **NFR-S4:** Bookmark codes contain only progress state, no user identification

**Code Integrity:**
- **NFR-S5:** Blazor WASM application integrity verifiable through standard browser mechanisms
- **NFR-S6:** No user-executable code injection vulnerabilities in exercise input handling

### Browser Compatibility

**Supported Environments:**
- **NFR-B1:** Application functions correctly in Chrome (last 2 versions)
- **NFR-B2:** Application functions correctly in Firefox (last 2 versions)
- **NFR-B3:** Application functions correctly in Safari (last 2 versions)
- **NFR-B4:** Application functions correctly in Edge (last 2 versions)

**Feature Requirements:**
- **NFR-B5:** Browser must support LocalStorage API
- **NFR-B6:** Browser must support WebAssembly
- **NFR-B7:** Browser must support ES6+ JavaScript
- **NFR-B8:** Browser must support CSS Grid and Flexbox

**Responsive Design:**
- **NFR-B9:** Application adapts correctly to desktop viewports (1024px+ width)
- **NFR-B10:** Application adapts correctly to tablet viewports (768px-1023px width)
- **NFR-B11:** Application adapts correctly to mobile viewports (320px-767px width)
- **NFR-B12:** Touch interactions function correctly on touch-enabled devices

### Reliability

**Data Persistence:**
- **NFR-R1:** LocalStorage progress persists across browser sessions unless manually cleared
- **NFR-R2:** Progress data survives browser restart
- **NFR-R3:** Bookmark export produces deterministic, importable code
- **NFR-R4:** Bookmark import correctly restores progress to expected state

**Error Handling:**
- **NFR-R5:** Application degrades gracefully if LocalStorage is unavailable
- **NFR-R6:** User receives clear error message if browser doesn't support required features
- **NFR-R7:** Exercise validation errors display helpful feedback to user
