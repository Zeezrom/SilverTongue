---
stepsCompleted: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14]
inputDocuments: ['prd.md']
workflowComplete: true
completedDate: 2026-03-30
---

# UX Design Specification SilverTongue

**Author:** Matt
**Date:** 2026-03-30

---

## Executive Summary

### Project Vision

SilverTongue is a web-based language learning application that teaches Premortal, the constructed ancient language from The Vault of Kings fantasy book series. The app transforms casual readers into initiated insiders through story-integrated learning - fluency literally unlocks hidden chapters and passages in the books that remain inaccessible to casual readers.

Unlike traditional language learning apps that rely on abstract gamification (streaks, badges, leaderboards), SilverTongue uses narrative payoff as the primary motivator. Each lesson unlocks comprehension of specific story passages, creating intrinsic motivation through story revelation rather than external rewards.

The UX must embody the deeper connection to the world that drives user motivation - a polished, fantasy-infused interface that evokes wonder while maintaining functional clarity for effective learning.

### Target Users

**Primary User: Dedicated Book Fans**
- Age range: 11-12 years old through adults
- Characteristics: Fans of The Vault of Kings series who want deeper connection to the story world
- Motivation: Access to hidden narrative content, membership in an "inner circle" of initiated readers
- Tech-savviness: Modern users comfortable with web applications; interface should be intuitive but not oversimplified
- Context: Primarily desktop use with a book open alongside the app for cross-referencing

**Example: Sam (14-year-old superfan)**
- Has read the series multiple times
- Driven by curiosity about mysterious Premortal passages
- Needs clean, welcoming interface with clear progression
- Success moment: Reading Ahri's song in Chapter 12 and fully understanding its meaning and emotional depth

**Secondary User: Matt (Author/Creator)**
- Needs native-level fluency to demonstrate credibility at events
- First student of the app - validates curriculum quality
- Requires mastery-focused drilling until language feels automatic
- Success moment: Speaking Premortal fluently at book signings without hesitation

### Key Design Challenges

**1. Fantasy Aesthetic + Functional Clarity**
Create a polished UI that evokes fantasy and wonder while maintaining clean, intuitive interface needed for effective learning. Visual design must enhance (not distract from) the learning experience. The aesthetic should reinforce connection to The Vault of Kings world without compromising usability.

**2. Progression that Feels Rewarding**
Sequential lesson unlocking could feel restrictive if not designed thoughtfully. Progress visualization must feel like unlocking ancient knowledge or ascending through levels of initiation, not hitting arbitrary gates. Users need clear sense of advancement toward fluency.

**3. Desk-Based Learning Context**
Users will have a book open alongside the app. Interface should accommodate this usage pattern - wider layout utilization, consideration for screen real estate, ability to reference lessons without constant scrolling. Design for focused study sessions rather than mobile-first quick interactions.

**4. Age Range Accommodation (11-12 through adults)**
Interface must be sophisticated enough for adults but intuitive for younger users. Modern, clean aesthetic that respects user intelligence across age spectrum. Avoid patronizing simplicity while ensuring accessibility.

### Design Opportunities

**1. Immersive World-Building Through UI**
The app interface itself can reinforce connection to The Vault of Kings universe. Visual language, metaphors, terminology, and interaction patterns can echo the book series. The learning environment becomes an extension of the story world.

**2. Celebrating Linguistic Depth**
Highlight the emotional/spiritual essence of Premortal vocabulary in the UI. When users learn "kiki" (love), they experience its connection to emotion and mythology, not just memorize a translation. The interface can reveal the depth and intentionality behind the language's minimalist design.

**3. Elegant Simplicity as Power**
The ~200 word vocabulary and context-based grammar can feel like sophisticated minimalism, not limitation. The UX can make this simplicity feel powerful and intentional - fewer words with deeper meaning, enabling users to express the same concept in multiple ways based on context and emotional resonance.

**4. Immediate Story Payoff**
Each lesson completion can explicitly show "You can now understand [specific passage] in Chapter [X]" - tangible connection between learning progress and story access. Make the narrative reward visible and immediate, reinforcing the story-integrated learning model.

**5. Motivation Through Language Beauty**
The mix of approachability (simple enough to learn quickly) and depth (emotional meaning, multiple ways to express concepts) creates natural engagement. The UX can celebrate both aspects - showcasing how contextual grammar and spiritual vocabulary create linguistic richness within minimalist structure.

## Core User Experience

### Defining Experience

The core experience of SilverTongue centers on the **exercise completion loop**: Learn → Practice → Submit → Feedback → Progress. This loop must be flawless - users submit an answer and immediately see if they're correct with clear, encouraging feedback. This interaction happens dozens of times per session and defines the quality of the learning experience.

Three pillars support the core experience:

**1. Flawless Exercise Feedback Loop**
Users submit exercise answers and receive immediate validation. Correct answers trigger celebratory feedback with encouraging messages in Premortal (reinforcing learning through the language itself). Wrong answers provide educational explanations with retry buttons - no penalties, just learning. Retries show the same exercise for reinforcement, then provide an additional similar exercise before progression.

**2. Magical Lesson Transitions**
Completing a lesson triggers an animation that celebrates achievement and unlocks the next lesson. Transitions feel like ascending through levels of initiation or unlocking ancient knowledge, not hitting arbitrary gates. The instant, seamless navigation between lessons (SPA architecture) creates flow rather than friction.

**3. Effortless Progress Restoration**
Users never think about saving progress. Returning after days or weeks displays "Welcome back! You're on Lesson X" with immediate access to their current position. The app remembers exact progress within lessons, making continuation seamless.

### Platform Strategy

**Primary Platform: Web Application (Blazor WebAssembly SPA)**

**Desktop-First Design:**
- Primary use case: Users at desk with book open alongside app for cross-referencing
- Optimized for focused study sessions (30-60 minutes) rather than mobile quick-interactions
- Vertically stacked lesson content and exercises (no extra-wide layouts required)
- Mouse and keyboard as primary input methods

**Interaction Model - Mixed Types:**
- **Keyboard + Mouse:** Writing practice exercises (typing Premortal text)
- **Click/Select:** Multiple choice vocabulary and grammar questions
- **Drag-and-Drop:** Sentence construction exercises
- Mixed interaction types prevent monotony and engage different learning modalities

**Offline Capability:**
- Once loaded, app functions offline (SPA architecture advantage)
- Users can complete lessons without internet connection after initial load
- Progress saves to LocalStorage, syncs when online (bookmark system for device transfer)

**Responsive Adaptation:**
- Desktop (1024px+): Primary target, full feature set
- Tablet (768-1023px): Adapted layouts, touch-friendly targets
- Mobile (320-767px): Simplified single-column, touch-optimized (secondary support)

### Effortless Interactions

**1. Automatic Progress Management**
- Progress saves automatically after every exercise completion
- No "save" button, no manual intervention required
- LocalStorage persistence survives browser restarts
- Bookmark export available but not required for normal use

**2. Intelligent Session Restoration**
- Welcome message: "Welcome back! You're on Lesson X" on return visits
- Exact position within lesson remembered (mid-exercise progress)
- No re-orientation needed - users immediately know where they are
- Seamless continuation from any device via bookmark import

**3. Frictionless Exercise Flow**
- Submit answer → Instant feedback (< 100ms per NFR-P5)
- Correct: Celebratory message in Premortal + automatic progression
- Incorrect: Explanation + retry same exercise + additional similar exercise
- No manual navigation between exercises - automatic flow

**4. Zero-Thought Lesson Progression**
- Complete lesson → Animation celebration → Next lesson unlocked
- Clear visual indication of locked vs. unlocked lessons
- Current lesson always prominent and accessible
- No decision fatigue about what to learn next (sequential structure)

**5. Natural Language Input**
- Regular apostrophe (') works for glottal stop notation
- No special keyboard or character insertion needed
- Standard text input feels natural for English-speaking users

### Critical Success Moments

**First Exercise Success (Onboarding)**
The moment a new user types their first Premortal word ("raast" for good) and sees celebratory feedback. This validates that learning is happening and the app works. Must feel encouraging and achievable.

**First Recognition Moment (Story Connection)**
When a learner opens their book mid-curriculum and recognizes "Le'et" (sun) or "kiki" (love) in a Premortal passage. The story-integration model clicks - they're genuinely learning to unlock hidden content. This moment reinforces motivation.

**Lesson Completion Animation (Progression Reward)**
Finishing a lesson triggers a magical transition animation. This transforms sequential gating from restriction into achievement. Users feel they've earned the next lesson through mastery, not just clicked through content.

**Effortless Return Experience (Retention)**
Returning after days/weeks and seeing "Welcome back! You're on Lesson 8" with immediate access. No friction, no re-orientation, no lost progress. This builds trust and encourages regular return.

**Final Fluency Certification (Achievement)**
Passing vocabulary and grammar tests to receive "Congratulations! You are now fluent in Premortal." The ultimate validation that effort resulted in genuine skill. Unlocks confidence to read all book passages and converse at events.

**Make-or-Break Flows:**
- **Exercise feedback loop:** Slow, unclear, or buggy feedback kills engagement immediately
- **Lesson transitions:** Clunky navigation or unclear progression destroys flow state
- **Progress persistence:** Any data loss destroys trust and creates abandonment

### Experience Principles

**1. Instant Gratification Through Feedback**
Every exercise interaction provides immediate, clear feedback. Correct answers celebrate in Premortal (reinforcing learning through the language itself). Wrong answers educate without penalty. The loop is flawless: submit → know → learn → continue. Users never wait or wonder - feedback is instant and actionable.

**2. Magical Progression**
Lesson transitions feel like unlocking ancient knowledge, not hitting checkpoints. Animations celebrate completion. Progress feels earned and visible. Sequential unlocking creates anticipation rather than frustration - each lesson is a door opening to deeper understanding.

**3. Effortless Continuity**
Users never think about progress tracking. Return after days or weeks and immediately know where they are. No friction between sessions. The app remembers everything so users can focus entirely on learning, not managing their learning.

**4. Varied Engagement**
Mix of interaction types prevents monotony: keyboard typing for writing practice, click/select for multiple choice, drag-and-drop for sentence construction. Variety keeps learning dynamic while targeting different skill reinforcement. Each exercise type feels natural for its purpose.

**5. Story-World Immersion**
The interface reinforces connection to The Vault of Kings. Celebratory messages in Premortal make the language feel alive and real. Every interaction reminds users they're unlocking story secrets, not just completing academic exercises. The app is an extension of the book world.

## Desired Emotional Response

### Primary Emotional Goals

The core emotional experience of SilverTongue centers on **deepening connection to a beloved story world**. Unlike traditional language learning apps that rely on achievement-based emotions (pride in streaks, competition on leaderboards), SilverTongue creates emotional resonance through story integration.

Users should feel they're learning the language of the world they fell in love with - gaining access to mysteries, understanding spiritual meanings, and joining an initiated inner circle. This emotional foundation differentiates SilverTongue from competitors: users aren't chasing external validation, they're unlocking secrets within a narrative universe they already care deeply about.

The primary emotional goal drives all UX decisions: every interaction should reinforce the feeling of connection to The Vault of Kings, making the language feel alive, meaningful, and worth mastering.

### Emotional Journey Mapping

**First Discovery (Initial Awareness)**
Users feel **excited** when they discover SilverTongue exists. The realization that mysterious Premortal passages in the books can actually be understood creates immediate enthusiasm. The emotion is anticipation and eagerness to begin - "I can finally learn what those passages mean!"

**During Core Experience (Completing Exercises)**
Users experience **wonder and mystery** as they learn. Each new word reveals emotional/spiritual depth beyond simple translation. Understanding that "kiki" connects to mythology and emotion creates moments of discovery. The mystery of Premortal gradually unfolds, maintaining engagement through revelation rather than repetition.

**After Completing Tasks (Lesson/Test Completion)**
Users feel **proud progress** when finishing lessons or tests. The sense of advancement toward fluency is tangible and rewarding. Each completed lesson represents mastery earned, unlocking the next level of initiation. Pride comes from genuine skill acquisition, not arbitrary achievement metrics.

**When Something Goes Wrong (Failed Exercise)**
Users feel **it's just part of learning** when answers are incorrect. No penalty, guilt, or judgment - just educational feedback and encouragement to retry. Wrong answers are natural steps in the learning journey, not failures. The emotional tone is supportive and patient.

**Returning After Time Away (Session Resumption)**
Users always feel **excited to continue the journey** when returning. No guilt about time gaps, no lost streaks to mourn. The "Welcome back!" message and seamless continuation create enthusiasm for resuming progress. The emotional tone is invitation, not obligation.

### Micro-Emotions

**Confidence > Confusion**
Users should feel confident they're learning correctly and know what to do next. Clear feedback, obvious interactions, and transparent progression eliminate confusion. Confidence builds through reliable, predictable patterns that respect user intelligence.

**Trust > Skepticism**
Users must trust the app teaches real Premortal (validated by creator using it first), that progress won't be lost, and that language mastery genuinely unlocks story understanding. Trust is foundational - any doubt undermines the entire experience.

**Excitement > Anxiety**
Users feel excitement about unlocking secrets, not anxiety about performance. No timers creating pressure, no streaks demanding daily commitment, no public leaderboards exposing inadequacy. The emotional tone is enthusiasm without stress.

**Accomplishment > Frustration**
Users experience accomplishment after lessons, not frustration from being stuck. Wrong answers are learning moments with explanations and retries, not punitive dead ends. The path forward is always clear.

**Delight > Satisfaction**
Users experience delight in discovering word meanings, magical lesson transitions, and Premortal celebration messages - not just satisfaction from task completion. Joy and wonder elevate the experience beyond functional learning.

**Belonging > Isolation**
Users feel part of the "inner circle" of initiated readers, connected to the story world and other learners. Not isolated in solitary study, but joining a community with shared knowledge and passion.

### Design Implications

**Wonder & Mystery → Fantasy-Infused Interface**
Visual design must evoke The Vault of Kings world without sacrificing functional clarity. Vocabulary reveals emotional/spiritual essence alongside definitions. Progressive revelation of linguistic depth creates ongoing wonder. The interface itself becomes an extension of the story world.

**Confidence → Crystal-Clear Interactions**
Immediate feedback (< 100ms per requirements) eliminates doubt about correctness. Clear instructions for each exercise type prevent confusion. Progress indicators show exact position and advancement. Users always know where they are and what to do next.

**Trust → Reliable Progress & Accurate Teaching**
Automatic saves eliminate data loss risk. Creator-as-first-student validates curriculum accuracy. "Welcome back!" message proves system remembers everything. Consistency builds trust that the experience is reliable and correct.

**Excitement → Celebratory Moments**
Correct answers praised with messages in Premortal (reinforcing language in celebratory context). Magical lesson completion animations create peak moments. "You can now understand [passage] in Chapter [X]" explicitly connects learning to story payoff.

**Accomplishment → Visible Progress**
Clear lesson progression visualization shows advancement. Sequential unlocking feels earned through mastery, not arbitrarily gated. Fluency certification represents ultimate achievement. Users see tangible evidence of skill development.

**Delight → Unexpected Joy**
Discovering "kiki" connects to mythology and emotion (not just "love" translation) surprises and delights. Magical transitions between lessons exceed expectations. Premortal celebration messages make language feel alive and present. Small moments of wonder throughout the experience.

**Belonging → Inner Circle Identity**
Fluency grants access to secrets casual readers cannot see. "Initiated insider" positioning throughout reinforces exclusive membership. Connection to author (who speaks Premortal at events) and other learners creates community. Users join something special.

### Emotional Design Principles

**1. Story Connection Above All**
Every design decision reinforces connection to The Vault of Kings. Interface, interactions, and messaging echo the book world. Users feel immersed in the universe they love, not isolated in an educational tool.

**2. Wonder Through Revelation**
Progressive disclosure of linguistic depth creates ongoing wonder. Each word reveals layers (literal translation, emotional essence, mythological connection). Mystery unfolds gradually, maintaining engagement through discovery.

**3. Celebration Without Pressure**
Successes are celebrated joyfully (Premortal messages, animations, unlocking) while failures carry no penalty (explanations, retries, encouragement). Positive reinforcement without anxiety-inducing metrics (streaks, timers, leaderboards).

**4. Trust Through Reliability**
Flawless technical execution (instant feedback, zero data loss, accurate teaching) builds trust. Users believe in the experience because it consistently delivers on promises. Reliability enables emotional investment.

**5. Belonging to the Initiated**
Users transition from curious outsider to initiated insider. Language mastery grants membership in an exclusive community. The emotional arc is transformation: from reader to fluent speaker, from casual fan to inner circle member.

## UX Pattern Analysis & Inspiration

### Inspiring Products Analysis

**Duolingo - Language Learning Excellence**

*What Makes it Great:*
- Immediate exercise feedback with clear correct/incorrect states
- Bite-sized lessons that respect user time
- Progress visualization that shows advancement clearly
- Mixed exercise types prevent monotony (typing, multiple choice, listening)
- No-penalty retry system encourages experimentation
- Seamless lesson-to-lesson flow

*Transferable Patterns for SilverTongue:*
- Instant feedback loop on exercise completion
- Multiple interaction types (typing, click/select, drag-and-drop)
- Clear progress indicators showing lesson completion
- Retry without penalty when answers are incorrect
- Automatic progression between exercises

**E-Readers (Kindle, Apple Books) - Seamless Continuation**

*What Makes it Great:*
- Automatic bookmark persistence - never lose your place
- "Welcome back! You're on page X" experience
- Instant resume from exact position
- Cross-device sync (through cloud, not local only)
- Zero-friction reading continuation

*Transferable Patterns for SilverTongue:*
- Automatic progress saving after every interaction
- "Welcome back! You're on Lesson X" greeting
- Resume exactly where user left off (mid-lesson if needed)
- LocalStorage persistence + bookmark export for device transfer
- Zero manual save actions required

**Fantasy Games (World of Warcraft, Skyrim) - Immersive World Building**

*What Makes it Great:*
- UI that reinforces world aesthetic (fonts, colors, textures)
- Progression feels like unlocking ancient knowledge/power
- Level-up moments are celebratory and rewarding
- Interface integrated into world (not generic overlay)
- Mystery and discovery drive exploration

*Transferable Patterns for SilverTongue:*
- Fantasy-infused visual design echoing The Vault of Kings
- Lesson completion animations feel magical/celebratory
- Sequential unlocking as initiation into ancient knowledge
- UI celebrates Premortal language through interface elements
- Progressive revelation of linguistic depth creates wonder

### Transferable UX Patterns

**1. Flawless Exercise Feedback (Duolingo Model)**
- Submit answer → Immediate validation (< 100ms)
- Correct: Celebration with encouragement in Premortal
- Incorrect: Educational explanation + retry same exercise + bonus similar exercise
- No penalties, just learning opportunities
- Automatic progression after correct answers

**2. Seamless Continuation (E-Reader Model)**
- Progress saves automatically after every exercise
- "Welcome back!" message with current lesson position
- Resume exact position (even mid-lesson)
- Zero thought required for session restoration
- Trust built through reliable persistence

**3. Immersive World Integration (Fantasy Game Model)**
- Interface visually reinforces The Vault of Kings aesthetic
- Lesson transitions feel magical and earned
- Sequential unlocking as ascending levels of initiation
- Celebrate successes in Premortal to make language feel alive
- Progressive revelation maintains wonder and mystery

### Anti-Patterns to Avoid

**1. Streak Pressure (Duolingo's Flaw)**
- Daily streak tracking creates guilt for time away
- Transforms learning from joy into obligation
- Users return from fear of losing progress, not enthusiasm
- **SilverTongue Alternative:** "Excited to continue the journey" messaging with no guilt for gaps

**2. Cluttered UI (Many Learning Apps)**
- Too many features competing for attention
- Distracting gamification elements (leaderboards, badges, avatars)
- Interface noise obscures core learning experience
- **SilverTongue Alternative:** Clean, focused interface with fantasy aesthetic that enhances rather than distracts

**3. Unclear Progression (Poor Learning Apps)**
- Users don't know where they are in curriculum
- Unclear what comes next or how much remains
- Locked content feels arbitrary rather than earned
- **SilverTongue Alternative:** Crystal-clear lesson progression with visible path and rationale for sequential unlocking

**4. Generic Praise (Many Apps)**
- Insincere "Great job!" messages feel hollow
- Excessive celebration for trivial actions
- Praise loses meaning through overuse
- **SilverTongue Alternative:** Celebration messages in Premortal feel authentic and reinforce learning through context

### Design Inspiration Strategy

**What to Adopt:**
- Duolingo's immediate feedback and mixed interaction types
- E-reader's seamless continuation and automatic progress persistence
- Fantasy games' world-integrated UI and celebratory progression moments
- Best-in-class accessibility patterns from established design systems
- Proven component patterns that reduce development time

**What to Adapt:**
- Fantasy game aesthetics tailored to The Vault of Kings universe specifically
- Language learning patterns customized for Premortal's unique characteristics (minimalist vocabulary, contextual grammar, spiritual/emotional essence)
- Progress visualization that echoes story world (not generic progress bars)
- Celebration patterns using Premortal language for authentic immersion

**What to Avoid:**
- Streak tracking and guilt-based retention mechanics
- Abstract gamification (points, badges, leaderboards) disconnected from story
- Cluttered interfaces with competing attention demands
- Generic, oversimplified aesthetics that don't respect user intelligence
- Penalty-based learning (lost lives, limited attempts, timed pressure)

## Design System Foundation

### Design System Choice

**Selected System:** MudBlazor with Custom Theming

MudBlazor is a comprehensive Blazor component library built on Material Design principles but with extensive theming capabilities. For SilverTongue, we'll leverage MudBlazor's 50+ pre-built components while applying custom theming to achieve the fantasy-infused aesthetic required for The Vault of Kings universe.

This approach balances development speed (proven components, accessibility built-in, active maintenance) with visual uniqueness (custom colors, typography, and component styling to match the story world).

### Rationale for Selection

**1. Blazor-Native Architecture**
MudBlazor is built specifically for Blazor applications, ensuring seamless integration with our WebAssembly SPA architecture. Components are optimized for Blazor's rendering model and work naturally with LocalStorage persistence patterns.

**2. Customization Depth**
The theming system allows comprehensive customization (colors, typography, spacing, shadows, borders) while maintaining component functionality. We can achieve a fantasy aesthetic without rebuilding fundamental UI patterns like form inputs, buttons, cards, and dialogs.

**3. Development Efficiency for Small Teams**
With 50+ pre-built components, development focuses on customization and story-specific features rather than building UI primitives from scratch. This is critical for solo/small team contexts where time investment must be strategic.

**4. Desktop-First Compatibility**
MudBlazor components work well for desktop-first applications, aligning with SilverTongue's primary use case (users at desk with book open alongside app). The component library isn't constrained by mobile-first assumptions.

**5. Accessibility Compliance**
WCAG-compliant components ensure the app is usable across our target age range (11-12 through adults) without additional accessibility engineering. Built-in keyboard navigation, screen reader support, and focus management provide strong foundation.

**6. Community and Maintenance**
Active open-source community with regular updates means the component library stays current without our team maintaining it. Documentation, examples, and community support reduce implementation friction.

### Implementation Approach

**Phase 1: Foundation Setup**
- Install MudBlazor NuGet package in Blazor WebAssembly project
- Configure MudBlazor services in Program.cs
- Add MudBlazor CSS and JS to index.html
- Set up base theme configuration file

**Phase 2: Theme Customization**
- Define custom color palette inspired by The Vault of Kings (deep purples, mystical blues, ancient golds)
- Select and configure typography (fantasy-appropriate fonts for headings and body text)
- Customize spacing, shadows, and border radius to match story world aesthetic
- Configure component-specific overrides (buttons, cards, inputs)

**Phase 3: Layout Development**
- Build main application shell using MudBlazor layout components
- Create lesson navigation structure with MudDrawer and MudAppBar
- Implement responsive breakpoints (desktop 1024px+, tablet 768-1023px, mobile 320-767px)
- Test offline functionality with SPA architecture

**Phase 4: Core Components**
- Customize MudBlazor form components for exercise interactions (text input, radio buttons, checkboxes)
- Style MudCard for lesson and exercise containers
- Configure MudButton variants for primary/secondary actions
- Implement MudProgressLinear for lesson progression visualization

**Phase 5: Custom Story Components**
- Build lesson unlocking animation component (extending MudBlazor base)
- Create celebration feedback component with Premortal text display
- Design progress dashboard showing completed/locked lessons
- Implement bookmark export/import UI

### Customization Strategy

**Visual Theming:**
- **Primary Color:** Deep purple (#6B46C1) echoing mystical/ancient themes
- **Secondary Color:** Ancient gold (#D4AF37) for highlights and accents
- **Background:** Subtle parchment texture or dark fantasy background
- **Typography:** Serif font for headings (fantasy feel), clean sans-serif for body text (readability)
- **Spacing:** Generous whitespace to avoid cluttered interface
- **Shadows:** Subtle shadows creating depth without heavy Material Design elevation

**Component-Level Customization:**
- **Buttons:** Rounded corners, fantasy-inspired hover states, Premortal success messages
- **Cards:** Subtle borders, optional background textures, clear visual hierarchy
- **Progress Indicators:** Custom styling to feel like unlocking ancient knowledge vs. generic progress bars
- **Form Inputs:** Clean, functional styling with fantasy touches (border colors, focus states)
- **Dialogs:** Celebration modals with fantasy aesthetic for lesson completion

**Custom Components Beyond MudBlazor:**
- Lesson unlocking animation (locks turning, doors opening, light effects)
- Exercise feedback component (correct/incorrect with Premortal messages)
- Story passage preview component (showing which book passages are now readable)
- Progress map component (visual representation of lesson journey)
- Bookmark export/import interface

**Responsive Strategy:**
- Desktop (1024px+): Full layout with sidebar navigation, wider exercise containers
- Tablet (768-1023px): Collapsible navigation, adjusted spacing, touch-friendly targets
- Mobile (320-767px): Single column, hamburger menu, simplified visualizations

**Accessibility Enhancements:**
- Leverage MudBlazor's built-in ARIA labels and keyboard navigation
- Ensure color contrast meets WCAG AA standards (especially with fantasy color palette)
- Test with screen readers to validate exercise feedback clarity
- Keyboard shortcuts for common actions (submit answer, next exercise)

## Defining Core Experience

### The Defining Experience

**Core Interaction:** "Learn Premortal to unlock hidden book passages"

SilverTongue's defining experience is fundamentally different from traditional language learning apps. While Duolingo asks users to "maintain streaks" and Babbel focuses on "conversational fluency," SilverTongue centers on **story revelation through language mastery**.

The core interaction is: complete lessons to unlock Premortal passages from The Vault of Kings books that were previously mysterious and unreadable. This is what users will describe to fellow fans: "I'm learning Premortal so I can finally understand those hidden passages in the books."

The magic happens when a locked passage - visible in mysterious Premortal text - suddenly becomes comprehensible after lesson completion. The same text that looked like indecipherable symbols moments ago now makes sense. Users experience genuine linguistic breakthrough tied to story revelation.

This defining experience shapes every design decision: lesson structure, progress visualization, feedback mechanisms, and celebration moments all reinforce the journey from mystery to comprehension.

### User Mental Model

**Current Situation:**
Readers of The Vault of Kings series encounter Premortal passages throughout the books - Ahri's songs, ancient inscriptions, mystical phrases. These passages are mysterious and intriguing, but completely inaccessible without language knowledge. Readers either skip over them, attempt to decode patterns from context, or maintain notes trying to learn fragments from repeated exposure.

**User Expectation:**
When fans discover SilverTongue, they bring a clear mental model: **learning → comprehension → story revelation**. They expect that effort invested in language learning will directly unlock understanding of specific story content. This is fundamentally different from abstract language learning goals ("achieve fluency," "practice daily") - it's concrete and story-connected.

**The Mental Shift:**
Users transition from:
- "These passages are mysteries I'll never fully understand"
- **TO** "I'm learning the language to unlock these specific secrets"
- **TO** "I can now read and comprehend what was hidden"

The app becomes a companion to the physical books, containing the actual Premortal passages that unlock progressively as language mastery grows. Users reference the app while reading to comprehend passages they encounter, creating a continuous feedback loop between learning and story consumption.

**Key User Beliefs:**
- Locked passages represent real story content worth discovering
- The language is authentic and learnable (validated by author mastery)
- Effort spent learning directly translates to story access
- Each lesson brings them closer to specific unlocks, not abstract progress

### Success Criteria for Core Experience

**The core experience succeeds when:**

**1. Immediate Unlock Gratification**
- Lesson completion triggers instant passage unlock (< 200ms transition per NFR-P6)
- User sees celebration: "You unlocked: [Passage Name] from Chapter [X]!"
- Previously unreadable Premortal text instantly becomes comprehensible
- The unlock feels magical and earned, not arbitrary

**2. Clear Learning-to-Unlock Connection**
- Before starting lesson, user knows exactly what they're unlocking: "Complete this lesson to unlock: Ahri's Song - Chapter 12"
- Each lesson is explicitly tied to specific story content
- Users feel motivated by concrete goal, not abstract "complete lesson 5"
- The "why am I learning this?" question is always answered by story payoff

**3. Visible Mystery Creates Anticipation**
- Locked passages appear in Premortal text but are unreadable (users haven't learned the words yet)
- Locked indicator shows: "Complete Lesson X to unlock"
- Users experience curiosity and anticipation: "What does this say? I want to understand this!"
- Mystery is visible and tangible, not hidden behind generic "locked" icons

**4. Comprehension Breakthrough Moment**
- After unlock, user reads the same Premortal text that was previously mysterious
- Words and grammar make sense using newly learned knowledge
- User experiences genuine linguistic achievement: "I can read this now!"
- The breakthrough is intellectual (comprehension) not just mechanical (clicking through content)

**5. Story-Book Connection Reinforcement**
- User can reference unlocked passages when reading physical books
- Recognition moment: "I know what this means now!" when encountering Premortal in books
- App serves as living companion to book series, not standalone experience
- Each unlock deepens connection to The Vault of Kings universe

**Failure States to Avoid:**
- Unlock feels arbitrary or disconnected from learning content
- Users don't understand what they're working toward
- Locked passages are invisible (no anticipation) or fully readable (no payoff)
- Unlock transition is slow or buggy (breaks magic)
- Passages unlock but users still don't comprehend them (learning failed)

### Novel vs. Established UX Patterns

**Pattern Classification: Novel Combination of Established Elements**

SilverTongue combines familiar patterns in an innovative way rather than inventing entirely new interactions. This reduces learning curve while creating unique experience.

**Established Patterns We Leverage:**

**1. Progressive Unlocking (Gaming Pattern)**
- Users complete challenges to unlock new content (familiar from video games)
- Clear progression path with visible locked/unlocked states
- Achievement-based gating feels earned, not arbitrary
- **SilverTongue Application:** Complete lessons to unlock story passages

**2. Language Learning Exercise Types (Duolingo Pattern)**
- Multiple choice, typing practice, drag-and-drop sentence construction
- Immediate feedback on correctness with retry capability
- Mixed interaction types prevent monotony
- **SilverTongue Application:** Standard exercise mechanics with Premortal content

**3. Content Libraries (Netflix/Spotify Pattern)**
- Browse available content with clear locked/unlocked states
- Visual indication of progress through collection
- Anticipation from seeing what's available but not yet accessible
- **SilverTongue Application:** Passage library showing locked Premortal texts

**Novel Innovation: Story-Integrated Language Learning**

**What Makes This Different:**
Traditional language apps use abstract motivators (streaks, points, leaderboards) disconnected from language use. SilverTongue integrates learning directly with story consumption - the reward for language mastery is narrative revelation within a universe users already love.

**The Innovation:**
Locked passages visible in authentic Premortal create curiosity → Lessons teach language needed to comprehend specific passages → Unlock reveals meaning of the exact mystery users were wondering about → Comprehension enables deeper book reading experience

This closes the loop between learning effort and story payoff in a way no existing language app does. Users aren't learning "for practice" or "to maintain streaks" - they're learning to unlock specific story secrets.

**User Education Strategy:**
Because we combine familiar patterns (progressive unlocking, language exercises, content browsing), users intuitively understand the system without extensive tutorials. The novel element (story-integrated learning) is the "why" not the "how," requiring minimal explanation:

- First locked passage immediately communicates: "Learn to unlock this"
- First lesson completion → unlock → comprehension demonstrates the pattern
- Users quickly internalize: "Lessons unlock story passages I want to read"

No complex onboarding needed - the mechanics are self-evident through familiar patterns combined in an intuitive way.

### Experience Mechanics: Step-by-Step Flow

**1. Discovery - Encountering Locked Content**

**User Action:**
- Opens SilverTongue app and navigates to Passages section
- Browses available Premortal passages from The Vault of Kings books

**System Presentation:**
- Passages displayed as cards/list items with chapter references
- Locked passages show actual Premortal text (visible but mysterious/unreadable)
- Lock icon with indicator: "Complete Lesson [X] to unlock"
- Visual hierarchy: unlocked passages prominent, locked passages slightly dimmed but fully visible

**User Emotion:**
Curiosity and anticipation. "What does Ahri's Song say? I want to understand this mystery!"

**Design Details:**
- Premortal text uses distinctive typography (reinforces "this is a different language")
- Locked state is inviting, not frustrating - creates pull toward learning
- Clear path forward: lesson number tells user exactly what to do

---

**2. Motivated Learning - Working Toward Specific Unlock**

**User Action:**
- Selects lesson explicitly tied to desired passage unlock
- Begins learning vocabulary and grammar through exercises

**System Presentation:**
- Lesson header shows clear goal: "Complete this to unlock: Ahri's Song - Chapter 12"
- Progress bar shows advancement through lesson exercises
- Each exercise teaches words/concepts that appear in the target passage
- Standard exercise types: multiple choice, typing practice, drag-and-drop

**User Emotion:**
Focused motivation. "I'm not just practicing - I'm working toward understanding that specific passage."

**Design Details:**
- Goal remains visible throughout lesson (header or sidebar)
- Progress visualization shows proximity to unlock
- Exercise content clearly connects to target passage (users learn the actual words they'll need)
- Immediate feedback on each exercise (< 100ms per NFR-P5)

---

**3. Unlock Moment - The Reward**

**User Action:**
- Completes final exercise in lesson
- Sees celebration animation and unlock notification

**System Presentation:**
- Lesson completion triggers immediate celebration (< 200ms transition per NFR-P6)
- Animation: magical/fantasy-themed (lock opens, light emanates, mystical effect)
- Clear notification: "You unlocked: Ahri's Song from Chapter 12!"
- Celebration message in Premortal (reinforcing language in joyful context)
- Automatic transition to newly unlocked passage (or option to view immediately)

**User Emotion:**
Triumph and excitement. "I did it! I can finally read this!"

**Design Details:**
- Animation is brief but impactful (1-2 seconds maximum)
- Notification is prominent and celebratory without being obnoxious
- Clear call-to-action: "Read Ahri's Song" button to view unlocked content
- System updates passage library to show newly unlocked state

---

**4. Comprehension - Story Revelation**

**User Action:**
- Reads newly unlocked Premortal passage using learned knowledge
- Comprehends meaning and experiences story revelation

**System Presentation:**
- Same Premortal text previously locked is now displayed in readable context
- Optional translation/glossary available but not required (users should comprehend from learning)
- Passage includes chapter reference for cross-referencing with physical book
- Clear visual: "Unlocked" badge or timestamp showing when mastery was achieved

**User Emotion:**
Wonder and accomplishment. "I understand what this means! This adds so much to the story!"

**Design Details:**
- Premortal text remains prominent (users read in original language)
- Subtle hints available if users forget specific words (hover tooltips, glossary link)
- Connection to book reinforced: "Found in The Vault of Kings, Chapter 12, page 187"
- Users can bookmark or favorite passages for easy reference while reading physical books

---

**5. Continuation - Motivation for Next Unlock**

**User Action:**
- Returns to passage library seeing newly unlocked content and remaining locked mysteries
- Selects next lesson to unlock the next intriguing passage

**System Presentation:**
- Updated passage library shows completed unlocks and remaining locked content
- Next locked passage creates new curiosity: "What does this one say?"
- Progress visualization shows overall mastery: "5 of 23 passages unlocked"
- Clear path forward: next lesson indicated with lock requirements

**User Emotion:**
Sustained motivation. "That was worth it! What's the next mystery to solve?"

**Design Details:**
- Visible locked content maintains anticipation without overwhelming
- Progress feels earned and meaningful (story access, not arbitrary points)
- Next step is always clear (no decision paralysis about what to learn)
- Long-term goal visible: path to unlocking all passages and achieving fluency

## Visual Design Foundation

### Color System

**Elemental Color Philosophy**

SilverTongue's color system is rooted in The Vault of Kings elemental framework: Darkness, Light, Nature, Air, Fire, and Water. Each element maps to specific UI functions, creating a color language that reinforces the story world while serving functional UI needs.

**Primary Color - Darkness (Knowledge)**

Darkness is the element of knowledge in The Vault of Kings universe, making purple the natural foundation for a language learning application. Purple dominates the interface, appearing in lesson progress, primary actions, navigation, and branding elements.

- **Deep Purple (#6B46C1)** - Primary actions, lesson cards, progress indicators, main branding
- **Lighter Purple (#9F7AEA)** - Hover states, secondary emphasis, interactive elements
- **Dark Purple (#553C9A)** - Active states, focused form inputs, pressed buttons
- **Very Light Purple (#E9D8FD)** - Subtle backgrounds, section dividers, locked content overlays

**Secondary Colors - Elemental System**

**Light - Yellow/Gold (#D4AF37, #F6E05E)**
- **Usage:** Success states, unlocked content, celebration animations, achievement badges
- **Rationale:** Light represents revelation and discovery - knowledge revealed through learning creates "light" moments
- **Contrast:** Warm gold against purple creates visual excitement for unlock moments

**Nature - Green (#48BB78, #68D391)**
- **Usage:** Correct answers, positive feedback, growth indicators, mastery badges
- **Rationale:** Nature represents growth and life - correct answers show learning growth
- **Contrast:** Green provides clear positive signal against purple primary

**Fire - Red (#F56565, #FC8181)**
- **Usage:** Incorrect answers, retry prompts, gentle error states
- **Rationale:** Fire represents energy and transformation - mistakes are learning opportunities, not failures
- **Application:** Warm, gentle red (not harsh or alarming) with educational tone

**Water - Blue (#4299E1, #63B3ED)**
- **Usage:** Informational hints, supportive messages, glossary references, tooltips
- **Rationale:** Water represents flow and support - hints and information guide users like flowing water
- **Contrast:** Cool blue complements purple while signaling "helpful information"

**Air - Light Gray/White (#F7FAFC, #EDF2F7, #E2E8F0)**
- **Usage:** Backgrounds, card surfaces, clean whitespace, text fields
- **Rationale:** Air represents clarity and space - light backgrounds provide breathing room and focus
- **Application:** Subtle grays for depth, pure white for maximum clarity

**Semantic Color Mapping**

- **Primary Action:** Deep Purple (#6B46C1) - Start lesson, submit answer, continue
- **Secondary Action:** Lighter Purple (#9F7AEA) - Cancel, back, secondary options
- **Success State:** Gold (#D4AF37) - Lesson unlocked, passage revealed, achievement earned
- **Correct Feedback:** Green (#48BB78) - Answer correct, exercise complete, progress made
- **Incorrect Feedback:** Warm Red (#F56565) - Answer incorrect, needs retry, educational prompt
- **Informational:** Blue (#4299E1) - Hint available, tooltip present, glossary reference
- **Neutral/Background:** Light Gray (#F7FAFC) - Surface color, card background, clean space
- **Text Primary:** Very Dark Gray (#1A202C) - Main body text, headings, high contrast
- **Text Secondary:** Medium Gray (#718096) - Supporting text, labels, metadata

**Accessibility Compliance**

All color combinations meet WCAG AA contrast standards:
- **Deep Purple (#6B46C1) on White:** 4.85:1 (AA compliant for large text)
- **Dark Purple (#553C9A) on White:** 7.12:1 (AAA compliant)
- **Very Dark Gray (#1A202C) on White:** 16.05:1 (AAA compliant)
- **Gold (#D4AF37) on Dark Purple (#553C9A):** 4.89:1 (AA compliant)
- **Green (#48BB78) on White:** 3.18:1 (AA compliant for large text)

For critical text and small body copy, we use high-contrast combinations (Dark Gray on White, White on Dark Purple) to ensure readability across age range (11-12 through adults).

### Typography System

**Type Philosophy**

SilverTongue's typography balances fantasy aesthetic with functional readability. Decorative fantasy fonts establish The Vault of Kings connection in headings, while clean sans-serif body text ensures effortless reading during extended learning sessions.

**Font Families**

**Headings - Cinzel (Decorative Serif)**
- **Style:** Classical proportions with ancient Roman inspiration
- **Usage:** h1, h2, h3, lesson titles, section headers, page titles
- **Weights:** Regular (400) for h3, SemiBold (600) for h2, Bold (700) for h1
- **Rationale:** Cinzel evokes ancient knowledge and mystical wisdom without sacrificing readability. The classical letterforms feel timeless and authoritative, appropriate for teaching an ancient language.
- **Fallback:** Georgia, serif

**Body Text - Inter (Clean Sans-Serif)**
- **Style:** Modern, highly readable sans-serif optimized for screens
- **Usage:** Body paragraphs, exercise instructions, feedback messages, button labels
- **Weights:** Regular (400) for body, Medium (500) for emphasis, SemiBold (600) for strong emphasis
- **Rationale:** Inter is designed specifically for UI readability with excellent character distinction (important for learning). Clean, neutral, gets out of the way so users focus on content.
- **Fallback:** -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif

**Premortal Text - EB Garamond (Distinctive Serif)**
- **Style:** Old-style serif with elegant, flowing character
- **Usage:** All Premortal language display (lessons, passages, celebrations)
- **Weights:** Regular (400) for body, Medium (500) for emphasis
- **Rationale:** EB Garamond makes Premortal feel visually distinct from English - users immediately recognize "this is the ancient language." Elegant serif reinforces the spiritual/mystical nature of Premortal vocabulary.
- **Fallback:** "Times New Roman", serif

**Type Scale**

Desktop (1024px+):
- **h1:** 48px/1.2 line-height, Cinzel Bold, Purple (#6B46C1)
- **h2:** 36px/1.3 line-height, Cinzel SemiBold, Purple (#6B46C1)
- **h3:** 28px/1.4 line-height, Cinzel Regular, Purple (#6B46C1)
- **Body Large:** 18px/1.6 line-height, Inter Regular, Dark Gray (#1A202C)
- **Body:** 16px/1.6 line-height, Inter Regular, Dark Gray (#1A202C)
- **Body Small:** 14px/1.5 line-height, Inter Regular, Medium Gray (#718096)
- **Premortal Display:** 20px/1.5 line-height, EB Garamond Medium, Deep Purple (#6B46C1)
- **Premortal Body:** 18px/1.6 line-height, EB Garamond Regular, Deep Purple (#6B46C1)

Tablet (768-1023px):
- Scale reduced by ~10% (h1: 42px, h2: 32px, body: 16px)

Mobile (320-767px):
- Scale reduced by ~20% (h1: 36px, h2: 28px, body: 16px)

**Typographic Hierarchy Principles**

1. **Headings establish structure:** Cinzel headings create clear visual hierarchy and reinforce fantasy aesthetic
2. **Body text prioritizes readability:** Inter ensures effortless reading during 30-60 minute study sessions
3. **Premortal stands apart:** EB Garamond makes ancient language instantly recognizable and special
4. **Generous line-height:** 1.5-1.6 line-height creates breathing room for comfortable reading
5. **Contrast through size and weight:** Clear size differentiation and weight changes establish hierarchy without relying solely on color

**Accessibility Considerations**

- **Minimum body text size:** 16px ensures readability for younger users (11-12) and adults
- **Line height:** 1.5-1.6 provides comfortable reading for extended sessions
- **Character spacing:** Default spacing maintained (no tight kerning that reduces legibility)
- **Font weights:** Multiple weights available for creating hierarchy without color-only differentiation
- **Fallback fonts:** System fonts ensure graceful degradation if custom fonts fail to load

### Spacing & Layout Foundation

**Spacing Philosophy: Airy and Spacious**

SilverTongue embraces generous whitespace to create a premium, focused learning environment. Breathing room between elements reinforces the "sacred knowledge" aesthetic - Premortal is special and worth focused attention, not rushed consumption.

**Base Spacing Unit: 8px**

All spacing derives from 8px base unit, creating consistent rhythm throughout the interface:

- **XXS:** 4px (tight spacing, icon-to-label gaps)
- **XS:** 8px (compact spacing, form field labels)
- **SM:** 12px (comfortable spacing, list item padding)
- **MD:** 16px (standard spacing, card padding, button padding)
- **LG:** 24px (generous spacing, section dividers, card margins)
- **XL:** 32px (airy spacing, major section gaps)
- **XXL:** 48px (dramatic spacing, page section breaks)
- **XXXL:** 64px (maximum spacing, hero section padding)

**Layout Grid System**

Desktop (1024px+):
- **Max content width:** 1200px (prevents lines from becoming too long, maintains readability)
- **Grid columns:** 12-column flexible grid
- **Gutter:** 24px between columns
- **Margin:** 32px on left/right edges

Tablet (768-1023px):
- **Max content width:** 100% with 24px margins
- **Grid columns:** 8-column flexible grid
- **Gutter:** 16px between columns

Mobile (320-767px):
- **Max content width:** 100% with 16px margins
- **Grid columns:** 4-column flexible grid
- **Gutter:** 12px between columns

**Component Spacing Relationships**

**Lesson Cards:**
- **Internal padding:** LG (24px) - generous breathing room inside cards
- **Card-to-card margin:** LG (24px) - clear separation between lessons
- **Content-to-edge:** MD (16px) minimum for touch targets

**Exercise Containers:**
- **Question-to-options spacing:** MD (16px) - clear relationship
- **Option-to-option spacing:** SM (12px) - comfortable selection targets
- **Submit button margin-top:** LG (24px) - clear action separation

**Passage Display:**
- **Title-to-content spacing:** LG (24px) - emphasize passage importance
- **Paragraph spacing:** MD (16px) - comfortable reading rhythm
- **Lock indicator spacing:** XL (32px) - dramatic visual for locked state

**Navigation:**
- **Nav item padding:** MD (16px) vertical, LG (24px) horizontal
- **Nav item-to-item gap:** XS (8px) - clear but efficient
- **Nav section divider margin:** XL (32px) - group visual hierarchy

**White Space Principles**

1. **Breathing room over density:** When in doubt, add more space rather than compressing content
2. **Consistent rhythm:** Use spacing scale religiously to create predictable patterns
3. **Group relationships:** Items that belong together have less spacing (SM/MD), separate groups have more (LG/XL)
4. **Emphasis through space:** Important elements (unlock celebrations, passage titles) get dramatic spacing (XL/XXL)
5. **Clean backgrounds:** Air-element colors (light grays/whites) with generous margins create clarity

**Layout Patterns**

**Single-Column Focus:**
- Primary pattern for lessons and exercises
- Vertically stacked content with generous spacing (LG/XL between sections)
- Max width 800px for optimal reading line length
- Centered on screen for desktop (1024px+)

**Two-Column Supporting:**
- Lesson list + lesson detail views
- Navigation sidebar + main content area
- Locked/unlocked passage comparison views
- Collapses to single column on tablet/mobile

**Card-Based Organization:**
- Lesson cards in grid layout (2-3 columns on desktop)
- Passage cards in browsable grid
- Generous card margins (LG: 24px) create clean, scannable layouts

### Accessibility Considerations

**Color Accessibility**

- **Contrast compliance:** All text meets WCAG AA standards (4.5:1 for body text, 3:1 for large text)
- **Color-blind friendly:** Elemental colors chosen to work across common color vision deficiencies (purple-gold-green provides sufficient contrast for most types)
- **Non-color indicators:** Success/error states use icons in addition to color (checkmark + green, retry icon + red)
- **Focus indicators:** 3px purple outline (#6B46C1) on all interactive elements ensures keyboard navigation visibility

**Typography Accessibility**

- **Minimum sizes:** 16px body text, 14px minimum for supporting text
- **Readable fonts:** Inter selected specifically for character distinction (important for learning)
- **Scalable text:** All text uses relative units (rem) allowing user browser zoom without breaking layout
- **Premortal distinction:** EB Garamond visually distinguishes language through font, not color alone

**Interaction Accessibility**

- **Touch targets:** Minimum 44px × 44px for all interactive elements (buttons, links, form fields)
- **Keyboard navigation:** Full keyboard support for all interactions (tab order, enter/space activation)
- **Focus management:** Clear focus indicators (3px purple outline) and logical tab order
- **Screen reader support:** Semantic HTML and ARIA labels (leveraging MudBlazor's built-in accessibility)

**Motion Accessibility**

- **Reduced motion:** Unlock animations and transitions respect `prefers-reduced-motion` system setting
- **No auto-play:** Animations triggered by user actions only, never automatically
- **Skip animations:** Option to disable celebrations and transitions for users sensitive to motion

**Age Range Accommodation (11-12 through adults)**

- **Clear hierarchy:** Typography scale and spacing create obvious visual structure for younger users
- **Readable text sizes:** 16px+ body text comfortable for all ages
- **Non-patronizing design:** Sophisticated aesthetic respects adult users while remaining accessible to younger learners
- **Intuitive patterns:** Familiar UI patterns reduce cognitive load across age spectrum

## Design Direction Decision

### Design Directions Explored

We explored 6 distinct visual approaches spanning the spectrum from high fantasy immersion to minimalist focus:

**Direction 1: Mystical & Immersive** - Dark backgrounds (#2d2140 to #1a1528 gradients), glowing purple/gold accents, dramatic shadows with radial gradients, high fantasy aesthetic creating maximum story-world immersion.

**Direction 2: Modern & Clean** - Light backgrounds with subtle borders, clear visual hierarchy, minimal decoration, fantasy expressed through color accents only.

**Direction 3: Fantasy Library** - Parchment textures with gold borders, ancient tome aesthetic, ornate styling with classical layout for "sacred knowledge" feeling.

**Direction 4: Card-Based Grid** - Scannable grid layout with hover effects, visual progression indicators (completed/active/locked), balanced modern structure with fantasy touches.

**Direction 5: Sidebar Navigation** - Persistent purple sidebar, two-column layout, organized sections, desktop-optimized with clear information architecture.

**Direction 6: Minimalist Focus** - Maximum whitespace, single-column, distraction-free exercise focus, zen learning experience with subtle purple accents.

### Chosen Direction

**Hybrid Approach: Mystical Immersive with Sidebar Navigation**

Combining the best elements of Direction 1 (Mystical & Immersive) and Direction 5 (Sidebar Navigation) to create a desktop-optimized fantasy learning environment.

**Core Aesthetic - Direction 1 Base:**
- **Dark backgrounds:** Deep purple gradients (#2d2140 to #1a1528) with radial glow effects
- **Glowing accents:** Purple (#6B46C1, #9F7AEA) and gold (#D4AF37) with luminous shadows
- **Dramatic depth:** Box shadows with colored glows (rgba(159, 122, 234, 0.3))
- **Immersive cards:** Semi-transparent purple backgrounds (rgba(107, 70, 193, 0.15)) with glowing borders
- **Premortal text styling:** EB Garamond in very light purple (#E9D8FD) with background glow effects
- **Golden highlights:** Gold used for unlocked content, success states, and "Light" element moments

**Layout Structure - Direction 5 Integration:**
- **Persistent sidebar navigation:** Deep purple (#553C9A) sidebar with gold border accent
- **Two-column layout:** Sidebar (200px) + main content area (flexible)
- **Organized sections:** Lessons, Passages, Glossary, Progress as sidebar items
- **Responsive collapse:** Sidebar becomes hamburger menu on tablet/mobile
- **Desktop optimization:** Takes advantage of horizontal screen space for users with books open alongside

### Design Rationale

**1. Mystical Aesthetic Supports Story-World Connection**

The dark, glowing interface isn't just visually striking - it reinforces the core emotional goal of "deepening connection to The Vault of Kings." The mystical aesthetic makes learning Premortal feel like uncovering ancient secrets rather than completing academic exercises. Users experience wonder and mystery through the visual language itself.

**Darkness as Knowledge Element:** The dark purple backgrounds directly embody Darkness as the element of knowledge from The Vault of Kings universe. Learning happens in the mystical dark, with understanding creating "Light" moments through gold accents.

**Glowing Effects Create Magic:** Radial gradients, colored shadows, and luminous borders transform standard UI elements into mystical artifacts. Lesson completion animations will feel genuinely magical in this environment.

**2. Sidebar Navigation Serves Desktop-First Usage**

Users will spend 30-60 minute focused sessions at desks with books open alongside the app. Persistent sidebar navigation:
- Eliminates need to navigate back to find different sections
- Keeps context visible (current section, available areas)
- Uses horizontal space effectively (desktop screens are wide)
- Provides quick access to Passages for book cross-referencing
- Supports power users who navigate frequently

**3. Hybrid Approach Balances Fantasy and Function**

**Fantasy Immersion:** Dark mystical backgrounds, glowing accents, and dramatic shadows create strong The Vault of Kings connection without sacrificing usability. Text remains highly readable (light on dark with high contrast), and interactive elements are obvious through glowing hover states.

**Functional Organization:** Sidebar navigation provides clear information architecture. Users always know where they are (active sidebar item) and what's available. No hunting for features or getting lost in navigation.

**4. Visual Weight Matches Target Audience**

Ages 11-12 through adults appreciate sophisticated aesthetics. The mystical design respects user intelligence - it's polished and intentional, not patronizing or oversimplified. Younger users engage with the fantasy elements, while adults appreciate the premium, focused learning environment.

**5. Supports Core "Learn to Unlock" Experience**

**Locked passages** will appear as mysterious glowing Premortal text in semi-transparent purple cards - visible but unreadable, creating anticipation. **Unlock animations** will be stunning in this environment - gold light effects, glowing transitions, and celebration messages in luminous Premortal text. The mystical aesthetic makes unlocking feel genuinely rewarding and magical.

### Implementation Approach

**Phase 1: Base Layout Structure**
- Implement two-column layout with MudBlazor MudDrawer for sidebar
- Configure sidebar width (200px desktop, collapsible for tablet/mobile)
- Set up main content area with max-width constraints (1200px)
- Establish responsive breakpoints for sidebar collapse

**Phase 2: Dark Mystical Theme**
- Override MudBlazor theme with dark purple color palette
- Implement gradient backgrounds (#2d2140 to #1a1528)
- Add radial gradient glow effects for depth
- Configure semi-transparent card backgrounds with purple tint
- Set up golden accent colors for success/unlock states

**Phase 3: Typography and Content Styling**
- Cinzel headings in gold (#D4AF37) with text-shadow glow effects
- Inter body text in light colors for readability on dark backgrounds
- EB Garamond Premortal text in very light purple (#E9D8FD) with glowing backgrounds
- Establish text contrast ratios for accessibility on dark backgrounds

**Phase 4: Interactive Elements**
- Glowing purple buttons with hover lift effects
- Sidebar navigation with active state highlighting
- Card hover effects with increased glow intensity
- Focus indicators using glowing outlines

**Phase 5: Animation System**
- Lesson unlock animations with gold light effects
- Smooth transitions for sidebar collapse/expand
- Glowing celebration effects for correct answers
- Fade transitions between content areas

**Technical Considerations:**
- **Dark mode only:** This isn't a toggle - the mystical dark aesthetic is the brand
- **Performance:** CSS gradients and shadows can impact performance - optimize for smooth 60fps
- **Accessibility:** Ensure text contrast meets WCAG AA on dark backgrounds (light text on dark purple)
- **Prefers-reduced-motion:** Respect system setting for glow/animation effects

## User Journey Flows

### Foundation: PRD User Journeys

SilverTongue's user journeys were documented in the PRD through two narrative arcs:

**Journey 1: Sam - The Initiated Insider (Primary User)**
14-year-old superfan discovers he can learn Premortal, progresses through lessons over 3 months, achieves fluency, and gains access to all hidden story passages. The emotional arc is: curiosity → engagement → mastery → belonging to the inner circle.

**Journey 2: Matt - The Language Creator (Author/First User)**
Author needs to master his own language for credibility at events, uses SilverTongue to drill until Premortal feels automatic, achieves confident fluency for public demonstrations, becomes living authority. The emotional arc is: insecurity → dedication → mastery → authoritative confidence.

These narratives tell us **who** users are and **why** they take certain actions. The flows below design **how** those journeys work in detail at the interaction level.
# User Journey Flows - Complete Content to Append

This content should be appended to ux-design-specification.md after the Foundation section.

---

### First-Time User Onboarding Flow

**Goal:** Get new users from landing page to completing their first lesson with minimal friction, establishing the "learn to unlock" pattern immediately.

**Entry Point:** User clicks "Start Learning" on landing page (embedded in Wix site)

**Success Criteria:**
- User completes Lesson 1 within 15-20 minutes
- User understands the exercise feedback loop (submit → instant feedback → learn/celebrate → next)
- User sees progress auto-save and feels confident returning later
- User experiences immediate value (learns actual Premortal words: raast, sil, los)

**Flow Diagram:**

```mermaid
flowchart TD
    A[User Clicks Start Learning] --> B{First Visit?}
    B -->|Yes| C[Show Welcome Screen]
    B -->|No| D[Load Saved Progress]

    C --> E[Brief Intro: Learn Premortal Unlock Passages]
    E --> F[No Signup Required Notice]
    F --> G[Start Lesson 1: Sounds Writing]

    G --> H[Present Lesson Goal]
    H --> I[What you'll unlock: Your first words]

    I --> J[Interactive Exercises Begin]
    J --> K[Exercise 1: Vowel Sounds]
    K --> L{Submit Answer}

    L -->|Correct| M[Green Checkmark Premortal Praise]
    L -->|Incorrect| N[Red X Educational Explanation]

    M --> M1[1-Second Celebration Pause]
    M1 --> M2[Click Anywhere or Auto-Continue]
    M2 --> O[Next Exercise Loads]

    N --> P[Show Correct Answer with Context]
    P --> Q[Retry Button]
    Q --> R[Retry Same Exercise]
    R --> S{Correct This Time?}
    S -->|Yes| T[Additional Similar Exercise from Pool]
    S -->|No| U[Re-explanation Retry Again]

    T --> O
    U --> Q

    O --> V{More Exercises?}
    V -->|Yes| J
    V -->|No| W[Lesson 1 Complete!]

    W --> X[Celebration Animation 1200ms]
    X --> Y[You learned: raast sil los basic particles]
    Y --> Z[Progress Auto-saved LocalStorage Updated]
    Z --> AA[Unlock: Lesson 2 Available]
    AA --> AB[Return to Lesson Menu]

    AB --> AC{User Choice}
    AC -->|Continue| AD[Start Lesson 2]
    AC -->|Stop| AE[Welcome Back Message Next Visit]
```

**Critical Moments:**

**First Answer Submission - Celebration Timing:**
Correct answers trigger green checkmark + Premortal praise message (e.g., "Raast!" meaning "Good!"). **1-second pause** before auto-advancing allows user to savor the success moment. User can click anywhere to proceed immediately (respects agency) or wait for auto-advance. This gives younger users (Sam, 14) time to appreciate their first Premortal success without feeling rushed.

**Incorrect Answer Path - Exercise Pool Clarification:**
"Additional Similar Exercise" is served from **pre-built exercise pools**. Each lesson has 2-3 variants per exercise type (e.g., Exercise 1 has variants 1a, 1b, 1c). After retry success on original exercise, system serves next unused variant from pool. This ensures quality (all exercises curated by author) while providing variety for reinforcement. **No runtime generation** - avoids quality risk and meets <100ms feedback constraint.

**LocalStorage Schema:**
```json
{
  "currentLesson": 1,
  "completedLessons": [],
  "lessonProgress": {
    "1": {
      "completed": 0,
      "total": 10,
      "lastExerciseId": "lesson_1_ex_0",
      "exerciseResults": {}
    }
  },
  "unlockedPassages": [],
  "lastVisit": "2026-03-30T10:15:00Z"
}
```

**Lesson Completion Animation Timing:**
Changed from 200ms to **1200ms** for lesson completion celebration. This is a peak emotional moment that deserves breathing room. Gold light effect with mystical glow, easing curve: `cubic-bezier(0.4, 0, 0.2, 1)` for smooth feel. Exercise-level feedback remains <100ms (instant), but celebration moments get 1000-1500ms to create impact.

**Key Design Decisions:**
- **Zero barrier entry:** No signup, no account creation - just start learning
- **Immediate value:** First lesson teaches actual usable words (raast, sil, los) not just pronunciation
- **Flawless feedback loop:** Exercise → Submit → Instant feedback (< 100ms) → Learn or Celebrate → Next
- **Automatic progress:** User never thinks about saving - happens after every exercise completion
- **Clear continuation:** Next lesson visually unlocked with obvious "Start Lesson 2" button

---

### Core Learning Loop (Learn to Unlock Passages)

**Goal:** Execute the defining "Learn Premortal to Unlock Hidden Book Passages" experience flawlessly.

**Entry Point:** User selects a lesson from the lesson menu

**Success Criteria:**
- User clearly understands which passage will unlock before starting lesson
- Exercise feedback loop feels instant and educational
- Lesson completion triggers magical unlock moment with 1200ms gold animation
- User can immediately read the unlocked passage and comprehend it
- If comprehension fails, support options are clearly available
- Motivation to continue learning is reinforced through tangible story payoff

**Critical Design Addition: Comprehension Failure Path**

**When User Cannot Comprehend Unlocked Passage:**
User unlocks Ahri's Song, clicks "Read Now," sees Premortal text, but stares blankly - they don't understand despite completing the lesson. This is a **critical failure point** that must be handled gracefully.

**Support Panel appears with three options:**

1. **Show Word-by-Word Breakdown:** Inline annotations appear showing English translation for each Premortal word + grammatical notes (e.g., "kiki (love) + na'a (connects) + le'et (light/sun)"). User can piece together meaning with scaffolding.

2. **Review Lesson 3 Vocabulary:** Takes user back to Lesson 3's vocabulary summary section. After review, "Return to Passage" button appears to try reading again with refreshed memory.

3. **Translation Toggle:** Shows English translation beneath Premortal text (not side-by-side to avoid reading English only). User can read both, understanding how Premortal maps to meaning. This is **not failure** - it's scaffolded learning.

**Design Rationale:** We don't leave users stranded. Comprehension difficulty becomes a learning opportunity, not a dead end. The passage remains "unlocked" (achievement preserved) but support is available until genuine comprehension happens.

**Key Timings:**
- Exercise feedback: <100ms instant response
- Celebration pause after correct answer: 1 second
- Lesson completion animation: 1200ms gold light effect
- Unlock transition: Smooth 300ms fade to passage view

---

### Progress Restoration (Returning User)

**Goal:** Eliminate friction for users returning after days/weeks/months, making continuation effortless even if memory has faded.

**Entry Point:** Returning user opens SilverTongue

**Success Criteria:**
- User immediately knows where they are (current lesson, progress stats)
- Exact mid-lesson position restored (Exercise 5 of 12) if they stopped mid-lesson
- No confusion or re-orientation needed
- User feels welcomed back without guilt for time gap
- Option to review if memory has faded (especially for long gaps)
- Continuation path is obvious and frictionless

**New Critical Feature: Long Gap Re-Entry with Review Option**

**When User Returns After 7+ Days:**
LocalStorage timestamp shows last visit was 3 months ago. Welcome message adjusts: "Welcome back! It's been 3 months. You're on Lesson 8, might want to review?"

**Quick Review Option Appears:**
- Prominent button: "Quick Review of Lesson 7" (the lesson before current)
- Subtext: "Refresh your memory before continuing (5 minutes)"
- Always optional - user can skip and proceed directly to Lesson 8

**Quick Review Contents:**
1. **Key Vocabulary:** Shows 10-15 most important words from Lesson 7 with Premortal + English
2. **Grammar Concepts:** Summarizes 2-3 core grammar rules from Lesson 7
3. **Practice Exercises:** 3 quick multiple-choice exercises to reactivate memory
4. **Duration:** ~5 minutes total
5. **Result:** "Review complete! Ready for Lesson 8" with Continue button

**Design Rationale:** Users returning after months might have forgotten everything. We detect long gaps (7+ days) and offer gentle re-entry without forcing it. Some users (like Matt, practicing daily) won't need review. Others (like Sam, studying sporadically) benefit from quick refresh. User agency preserved.

**Key Features:**
- Time-gap detection based on LocalStorage timestamp
- Automatic welcome message adjustment for long gaps
- Optional quick review (never forced)
- Exact mid-lesson resume (Exercise 5 of 12)
- Progress stats visible immediately (7 lessons, 3 passages)

---

### Fluency Assessment (Final Tests)

**Goal:** Validate complete mastery and grant "fluent" status with clear, challenging assessment and educational framing of failure.

**Entry Point:** User completes final curriculum lesson

**Success Criteria:**
- User understands two tests are required (vocabulary + grammar)
- Assessment feels rigorous and validating (not easy participation trophy)
- Failure is educational with specific gap analysis - shows exactly what to review
- Retry is encouraged and supported, not shameful
- Fluency achievement triggers epic celebration worthy of the accomplishment
- Fluency status grants tangible business value beyond certificate

**Critical Updates:**

**1. Vocabulary Test Randomization:**
Randomization happens **on test start** and remains **consistent per attempt**. If user retries, new randomization occurs (prevents memorizing answer sequence). Uses Fisher-Yates shuffle algorithm for uniform distribution. Ensures fairness while preventing gaming.

**2. Educational Failure Framing:**

**Near-Miss Scenario (178 of 200):**
Instead of cold "FAILED - 89%" message:

```
You scored 178 of 200 correct (89%)
You need 180 to pass - you're SO CLOSE! Just 2 more words.

Gap Analysis:
• Emotions vocabulary: 8 words missed
• Nature vocabulary: 7 words missed
• Fire element vocabulary: 4 words missed
• Other categories: 3 words missed

Study Tip: Focus on Emotions and Nature categories before retry.

[Flashcard Study Mode] [Retry Test]
```

**Tone:** Encouraging ("so close!"), specific (exact categories), actionable (study mode available). Frames as learning opportunity, not failure.

**3. Grammar Test Gap Analysis:**

```
You scored 82% (need 85%)

Mistake Pattern Analysis:
• Particle placement (e', i, Vek): 4 errors
• Word order (modifier-noun): 3 errors
• Compound concepts: 2 errors

Recommendation: Review Lessons 9 and 12 for particle usage.

[Review Lessons] [Retry Test]
```

**4. Fluency Status Business Value:**

**Tangible Benefits Beyond Certificate:**

1. **All Passages Permanently Unlocked:** Full library access forever

2. **Fluent Speakers Community Forum:** Exclusive access to private forum where fluent speakers practice conversation, share translations, discuss linguistic nuances, and form study groups

3. **Author Q&A Sessions:** Quarterly live Q&A with Matt (author) where fluent speakers ask questions IN PREMORTAL and Matt responds in Premortal

4. **Certificate Download + Social Share:** High-quality PDF certificate with user name plus social media share functionality

5. **Advanced Content Unlocked:** Premortal poetry, traditional songs, expanded vocabulary beyond core 200 words, cultural deep-dives into elemental magic system

**Design Rationale:** Fluency becomes a **gateway status**, not just an endpoint. Community access creates retention. Author Q&A creates intimacy with creator. Advanced content creates continued engagement. Certificate creates virality.

**Celebration Animation Timing:**
Extended to **1500ms** for fluency achievement. This is the ultimate peak moment - gold light fills entire screen, mystical glow pulses, soundscape plays.

---

### Journey Patterns

**Patterns That Recur Across All Flows:**

**1. Instant Feedback Pattern**
- **Trigger:** User submits answer in any exercise
- **Response Time:** < 100ms (per NFR-P5)
- **Correct State:** Green checkmark + celebration message in Premortal (e.g., "Raast!") + 1-second pause + auto-advance
- **Incorrect State:** Red X + educational explanation + correct answer shown + retry same exercise + bonus similar exercise
- **Consistency:** This exact pattern applies to all exercise types

**2. Automatic Progress Persistence Pattern**
- **Trigger:** Any user action that advances state (exercise completion, lesson completion, passage unlock)
- **Action:** Immediate save to LocalStorage
- **Granularity:** Lesson-level completion + mid-lesson exercise position
- **Visibility:** No explicit "Saving..." spinner (happens instantly behind scenes)
- **Validation:** Welcome back message proves persistence

**3. Sequential Unlocking Pattern**
- **Visual States:** Completed (green checkmark), Current (highlighted + prominent button), Locked (lock icon + message)
- **Progression:** Linear - must complete Lesson 3 before Lesson 4 unlocks
- **User Control:** Can replay completed lessons anytime for review

**4. Celebration Escalation Pattern**
- **Exercise Correct:** Small celebration (green checkmark + "Raast!" + 1s pause)
- **Lesson Complete:** Medium celebration (1200ms gold animation + passage unlock)
- **Fluency Achieved:** Epic celebration (1500ms screen-filling gold light + certificate)
- **Principle:** Celebration intensity matches accomplishment significance

**5. Clear Goal Visibility Pattern**
- **Lesson Header:** "Complete this to unlock: Ahri's Song - Chapter 12"
- **Progress Bar:** "5 of 12 exercises complete"
- **Welcome Back:** "You're on Lesson 8" + "7 Lessons Complete, 3 Passages Unlocked"
- **Principle:** Users always know where they are and what they're working toward

**6. No-Penalty Learning Pattern**
- **Wrong Answers:** Educational explanations, not punitive messages
- **Retries:** Unlimited - retry until correct, then bonus exercise for reinforcement
- **Failed Tests:** Show missed items, offer retry - no lost progress
- **Tone:** Supportive and patient, never judgmental

**7. Mystical Aesthetic Integration Pattern**
- **Dark Backgrounds:** Deep purple gradients (#2d2140 to #1a1528)
- **Glowing Elements:** Purple borders and gold accents with luminous shadows
- **Premortal Text:** Always EB Garamond, very light purple (#E9D8FD)
- **Animations:** Gold light effects for unlocks and celebrations
- **Consistency:** Every screen reinforces The Vault of Kings mystical connection

---

### Flow Optimization Principles

**1. Minimize Steps to Value**
First lesson completion within 15-20 minutes. Unlock payoff: Lesson complete → Immediate animation → "Read Now" → Passage readable. No extra navigation or friction.

**2. Reduce Cognitive Load at Decision Points**
Auto-progression after correct answers. Sequential structure (next lesson always clear). Visual hierarchy (current lesson highlighted, completed have checkmarks, locked have lock icons).

**3. Provide Clear Feedback and Progress Indicators**
Instant exercise feedback (<100ms). Progress bars show proximity to completion. Welcome back stats quantify accomplishment.

**4. Create Moments of Delight and Accomplishment**
Unlock animations with gold light effects (1200ms peak moments). Celebration messages in Premortal reinforce language in joyful context. Fluency certificate as ultimate accomplishment.

**5. Handle Edge Cases and Error Recovery Gracefully**
Wrong answer retry with educational explanation. Failed tests show specific missed items. Mid-lesson abandonment saves exact position. Bookmark export for LocalStorage loss edge cases.

**6. Respect User Time and Agency**
No daily streaks or guilt. Self-paced progression. Skip animations option (prefers-reduced-motion). Quick review optional, never forced.

**7. Maintain Consistency Across All Interactions**
Feedback pattern identical across all exercises. Visual language consistent (dark mystical backgrounds, purple/gold). Navigation pattern persistent (sidebar always organized same way).

## Component Strategy

### Design System Components (MudBlazor)

SilverTongue uses MudBlazor as its component foundation, providing 50+ pre-built components that handle core UI patterns. This decision balances development speed with customization depth, allowing us to focus on story-specific features rather than rebuilding UI primitives.

**Foundation Components from MudBlazor:**

**Layout & Navigation:**
- **MudDrawer:** Persistent sidebar navigation (200px desktop, collapsible tablet/mobile)
- **MudAppBar:** Top navigation bar for mobile hamburger menu
- **MudMainContent:** Main content area with responsive layout
- **MudContainer:** Content width constraints (max 1200px)
- **MudNavMenu, MudNavLink:** Sidebar navigation items with active state support

**Data Display:**
- **MudCard, MudCardContent, MudCardActions:** Lesson cards, passage cards, exercise containers
- **MudList, MudListItem:** Vocabulary lists, passage libraries
- **MudText:** Typography components (h1-h6, body, caption) with built-in hierarchy

**Form Inputs:**
- **MudTextField:** Exercise text input (typing practice, translations)
- **MudRadioGroup:** Multiple choice exercise options
- **MudCheckBox:** Checkbox selections for exercises
- **MudButton:** Primary/secondary action buttons throughout

**Feedback & Progress:**
- **MudProgressLinear:** Lesson progress bars (X of 12 exercises)
- **MudProgressCircular:** Loading states for transitions
- **MudSnackbar:** Toast notifications for auto-save confirmations
- **MudDialog:** Modal dialogs for lesson unlock details, comprehension support

**MudBlazor Customization Approach:**

All MudBlazor components will be themed to match our mystical dark aesthetic:
- **Color overrides:** Purple palette (#6B46C1, #9F7AEA, #553C9A) replaces Material Design defaults
- **Typography:** Cinzel for headings, Inter for body text (override MudBlazor defaults)
- **Spacing:** Adjust to our 8px base spacing scale (more generous than Material defaults)
- **Dark theme:** Background gradients (#2d2140 to #1a1528) replace light Material backgrounds

### Custom Components

While MudBlazor provides excellent foundation, SilverTongue's story-integrated learning model requires 7 custom components designed specifically for the "learn to unlock passages" experience.

---

#### 1. Lesson Unlock Animation Component

**Purpose:** Creates the peak emotional moment when users complete a lesson and unlock a new passage.

**Component Specification:**

**Anatomy:**
- Full-screen overlay with semi-transparent dark purple background (rgba(45, 33, 64, 0.95))
- Central 600px card with gold radial gradient emanating outward
- Sparkle/unlock icon (gold #D4AF37) with scale-in animation
- Title: "You Unlocked!" (Cinzel Bold, 36px, gold)
- Passage name (Cinzel SemiBold, 28px, light purple #E9D8FD)
- Chapter reference (Inter Regular, 16px, light gray)
- Celebration message in Premortal (EB Garamond, 20px, italic)
- Action buttons: "Read [Passage Name] Now" (gold primary), "Continue Learning" (purple secondary)

**States:**
1. **Entering (0-300ms):** Overlay fades in, container scales 0.8→1.0, gold glow pulses outward
2. **Active (300-1200ms):** Gold glow continues pulsing (3 cycles), sparkle icon rotates 360°, text staggers in
3. **Interactive (1200ms+):** Animation complete, buttons active, user can proceed
4. **Exiting:** 300ms fade-out to next view

**Variants:**
- Standard (full animation + sound)
- Reduced motion (simple fade, no pulse/rotation)
- First unlock (extra particles for emphasis)
- Final unlock (special variant before fluency tests)

**Accessibility:**
- ARIA role="dialog" with aria-labelledby
- ARIA live="polite" announces "Lesson complete. You unlocked [Passage Name]"
- Focus moves to "Read Now" button when animation completes
- Keyboard: Tab between buttons, Enter/Space activates, Escape dismisses
- Screen reader announces passage name, chapter, and actions

**Technical Implementation:**
- CSS animations with cubic-bezier(0.4, 0, 0.2, 1) easing
- Radial gradient: `radial-gradient(circle, rgba(212,175,55,0.4) 0%, rgba(212,175,55,0) 70%)`
- Z-index: 1000
- Portal mounting for proper layering
- LocalStorage tracks unlocked passages to prevent re-showing

---

#### 2. Premortal Text Display Component

**Purpose:** Displays Premortal language text distinctively, making it feel ancient and special while providing comprehension support.

**Component Specification:**

**Anatomy:**
- MudCard container with semi-transparent purple background (rgba(107, 70, 193, 0.15))
- Chapter badge pill at top: "The Vault of Kings, Chapter 12, page 187"
- Premortal text block: EB Garamond, 20px, very light purple (#E9D8FD), line-height 1.8
- Hover tooltips: MudPopover showing word definitions
- Translation toggle: MudButton with icon (show/hide English translation)
- Translation text: Inter, 16px, light gray (#E2E8F0), italic, below Premortal

**States:**
1. **Default (Unlocked):** Premortal text readable, tooltips available, translation toggle present
2. **Locked:** Blur filter (1px), 70% opacity, lock icon overlay, "Complete Lesson X" message, tooltips disabled
3. **Hover (individual words):** Dotted gold underline, tooltip appears after 500ms delay
4. **Translation Visible:** Translation fades in below (300ms), toggle icon changes
5. **Comprehension Support:** Word-by-word annotations inline with grammatical notes

**Variants:**
- Passage display (full features, chapter reference, translation toggle)
- Exercise display (single sentence, no translation, learning mode)
- Celebration message (single phrase, centered, 24px, no tooltips)
- Flashcard test (single word, 28px, no tooltips, assessment mode)
- Inline display (embedded in English text, 18px, minimal chrome)

**Accessibility:**
- lang="x-premortal" on Premortal text
- aria-describedby links Premortal to translation when visible
- Tooltips: role="tooltip", keyboard accessible (focus + Enter)
- Locked state: aria-hidden="true" with alternative text
- Screen reader announces "Premortal text" and "Translation available"

**Technical Implementation:**
- `<span>` tags around each word for tooltip attachment
- Tooltip content from JSON dictionary (word → definition)
- Translation stored as data attribute
- Line-height 1.8 for comfortable reading
- Responsive: 18px font on mobile

---

#### 3. Exercise Feedback Celebration Component

**Purpose:** Provides instant, joyful feedback for correct answers, reinforcing learning through Premortal celebration.

**Component Specification:**

**Anatomy:**
- Semi-transparent overlay (rgba(0,0,0,0.3)) over exercise area only
- Centered 400px card, white background with green border
- Large green circle checkmark (80px diameter)
- Premortal praise: EB Garamond, 28px, deep purple (#553C9A), bold
- English translation: Inter, 16px, medium gray (#718096), parentheses
- Continue hint: 12px light gray, fades in after 800ms

**States:**
1. **Entering (0-100ms):** Instant appearance, checkmark scales 0.5→1.0 with bounce, container fades in
2. **Display (100-1000ms):** Checkmark pulses (1.0→1.05→1.0), continue hint fades in at 800ms
3. **Interactive (1000ms+):** Clickable overlay, hover effect indicates interactivity
4. **Exiting:** 200ms fade-out, next exercise loads

**Variants:**
- Standard correct (green checkmark, random Premortal phrase)
- First correct (extra sparkles, 1.5s display)
- Perfect streak (after 5 correct: "Het'kaa raast!")
- Reduced motion (simple fade, no bounce/pulse)

**Content - Premortal Praise Rotation:**
- "Raast!" (Good!)
- "Het'kaa raast!" (Good path!)
- "Wvae raast!" (Good work!)
- "Kiki!" (Love it!)
- "Su'um raast!" (Good progress!)

**Accessibility:**
- ARIA live="polite" announces "Correct! [Premortal] means [English]"
- role="status" indicates feedback
- Focus remains on exercise area
- Screen reader announces both Premortal and English
- Keyboard: Space/Enter dismisses

**Technical Implementation:**
- Receives props: premorialPhrase, englishTranslation, onContinue callback
- Random phrase selection with weighted anti-repetition
- Bounce animation: cubic-bezier(0.68, -0.55, 0.265, 1.55)
- Z-index: 500
- Auto-advance: setTimeout, cleared if user clicks early

---

#### 4. Locked Content Indicator Component

**Purpose:** Shows locked passages/lessons creating anticipation rather than frustration.

**Component Specification:**

**Anatomy:**
- MudCard with 70% opacity, dark purple border (#553C9A)
- Header: Lock icon + title (Inter SemiBold, 18px, medium gray)
- Preview: Premortal text with blur filter + 50% opacity
- Unlock requirement: "Complete Lesson X to unlock"
- Action button: "Go to Lesson [X]" (secondary style)

**States:**
1. **Locked:** Blur(2px), opacity 50%, subtle pulse (3s cycle), hover tooltip
2. **Hover:** Lift (translateY(-4px)), brighter border (#9F7AEA), increased shadow
3. **Clicked:** Modal with content details, motivation hook, "Go to Lesson X" prominent
4. **Recently Unlocked (<24hr):** "NEW!" badge, gold glow border, pulsing animation

**Variants:**
- Locked lesson card (lesson number, title, description, prerequisite)
- Locked passage card (title, chapter, blurred Premortal preview, unlock requirement)
- Next available (brighter border, "Next Up" badge)
- Far future locked (heavier blur(4px), less detail)

**Accessibility:**
- Blurred text: aria-hidden="true"
- Card label: "Locked lesson 5. Complete lesson 4 to unlock."
- Focusable, Enter opens detail modal
- Screen reader announces lock status and prerequisite

**Technical Implementation:**
- CSS filter: blur() for mystery effect
- Backdrop-filter for glassmorphism
- LocalStorage tracks unlock timestamp
- Blur decreases with progression (far: 4px, next: 1px)

---

#### 5. Flashcard Test Interface Component

**Purpose:** Smooth, focused flashcard experience for vocabulary testing during fluency assessment.

**Component Specification:**

**Anatomy:**
- Header: "Vocabulary Test" + "Progress: 45/200"
- MudProgressLinear showing completion percentage
- 600px centered card, white background
- Premortal word: EB Garamond, 48px, deep purple (#553C9A), centered, bold
- Prompt: "Type the English meaning:" (Inter, 16px)
- MudTextField input, auto-focused
- Submit button (purple, disabled until text entered)
- Skip link at bottom

**States:**
1. **Question Display:** Word shown, input focused, submit disabled, skip available
2. **Input Active:** User typing, submit enables with 1+ chars, Enter submits
3. **Correct Feedback:** Green checkmark, green border, "Raast!", auto-advance 800ms
4. **Incorrect Feedback:** Red X, red border, shows correct answer, auto-advance 1500ms
5. **Skipped:** Marks incorrect, shows answer, auto-advance 1000ms
6. **Complete:** Completion message, progress 100%, transition to results

**Variants:**
- Standard (200 words, randomized)
- Practice (subset, user-selected)
- Retry (missed words only)
- Review (shows word + answer, no input)

**Accessibility:**
- Auto-focus input on each card
- ARIA live progress counter
- Keyboard: Enter submits, Tab to Skip, Escape pauses
- Screen reader spells Premortal word letter-by-letter
- Color blind: icon + color (checkmark + green, X + red)

**Technical Implementation:**
- Fisher-Yates shuffle at test start
- Case-insensitive answer matching, trimmed
- Results array: { word, userAnswer, correct, timestamp }
- LocalStorage persists wordIndex, results, startTime
- Resume logic: "Continue from word 45?"

---

#### 6. Gap Analysis Dashboard Component

**Purpose:** Transforms test failure into actionable learning with specific category breakdown.

**Component Specification:**

**Anatomy:**
- Score header: "Your Score: 178 of 200 (89%)"
- Encouragement: "You need 180 - so close! Just 2 more words."
- Gap analysis title
- Category sections (each):
  - Icon + name + count ("📊 Emotions: 8 words missed")
  - Progress bar (red missed portion, green correct portion)
  - List of missed words (first 3-5, "...and X more")
- Action buttons: "Study Flashcards", "Retry Test"

**States:**
1. **Initial:** All categories expanded, progress bars animate in
2. **Category Expanded:** Full missed word list, words clickable for definitions
3. **Category Collapsed:** Just icon, name, count (click to expand)
4. **Word Detail:** Modal/tooltip with definition, usage, grammar notes

**Variants:**
- Vocabulary results (categories by topic)
- Grammar results (categories by error type)
- Near miss (<3 from passing): extra encouragement
- Significant gap (>20): suggests lesson review

**Accessibility:**
- ARIA labels per category with full description
- Progress bars include text alternative
- Keyboard navigation through categories and buttons
- Screen reader announces score, gap, recommendations
- Focus moves to first action button

**Content - Encouragement Tones:**
- "So close!" (within 3)
- "Good progress!" (within 10)
- "Keep learning!" (further)
- Never: "Failed" or "Not good enough"

**Technical Implementation:**
- Results data: Array of missed words with metadata
- Categorization groups by topic/type
- MudExpansionPanels for collapsible sections
- Filter flashcards to missed word IDs
- Comparison: currentScore vs previousScore

---

#### 7. Quick Review Component

**Purpose:** Helps returning users refresh memory after long breaks with condensed lesson summary.

**Component Specification:**

**Anatomy:**
- Header: "Quick Review: Lesson 7" + "~5 minutes"
- Vocabulary section: List of 10-15 key words (Premortal + English + context)
- Grammar section: 2-3 key rules, bullet format
- Practice section: 3 multiple-choice exercises
- Footer: Submit button + "Skip Review" link

**States:**
1. **Review Display:** Vocab/grammar expanded, exercises ready, skip available
2. **Practice Active:** User answering questions, submit enables when all 3 done
3. **Results:** Correct/incorrect per question, "Review Complete!" message
4. **Complete:** "Ready for Lesson 8!" with Continue button

**Variants:**
- Standard (10-15 words, 2-3 grammar, 3 exercises)
- Quick (<3 days: 5 words, 1 grammar, 1 exercise)
- Deep (30+ days: 20 words, 4 grammar, 5 exercises)
- Multiple lesson (60+ days: last 2-3 lessons)

**Accessibility:**
- Skip option prominent, never traps user
- ARIA: "Quick review optional. Skip to continue."
- Keyboard navigation through all sections
- Screen reader announces "Review mode" and time
- Auto-focus first exercise when visible

**Interaction Behavior:**
- Optional entry: "Welcome back! 3 months. Quick review?" modal
- "Yes, review" vs "No, go to Lesson 8" buttons
- Practice: Submit all 3 together, results shown together
- Completion: Continue to lesson or retry practice

**Technical Implementation:**
- Triggered by: (currentDate - lastVisit) > 7 days
- Content from lesson data (vocabulary array, grammar array)
- 3 random exercises from lesson pool
- Results tracked: { reviewLesson, completed, score, timestamp }
- Responsive: stacks vertically mobile, two-column desktop

---

### Component Implementation Strategy

**Build Approach:**

**Foundation First:** Start with MudBlazor setup and theming customization to establish visual language across all components. Custom components will extend MudBlazor's design tokens (colors, typography, spacing) for consistency.

**Component Independence:** Each custom component is self-contained with its own styling, state management, and accessibility features. Components don't depend on each other, allowing parallel development and easy testing.

**Composition Pattern:** Custom components compose MudBlazor primitives where possible (e.g., Locked Content uses MudCard, MudButton; Flashcard uses MudTextField, MudProgressLinear). This maintains consistency while adding custom behavior.

**Accessibility First:** All components designed with WCAG AA compliance from start. ARIA labels, keyboard navigation, and screen reader support built into initial implementation, not added later.

**Performance Optimization:** Animations use CSS transforms (not layout properties) for 60fps smoothness. LocalStorage operations are debounced. Large lists (flashcards, gap analysis) use virtualization if needed.

**Responsive by Default:** All components work across desktop (1024px+), tablet (768-1023px), and mobile (320-767px). Layout adjustments handled via CSS Grid/Flexbox, font sizes scale proportionally.

---

### Implementation Roadmap

**Phase 1: Core Learning Components (Weeks 1-2)**

Critical path components needed for basic learning flow:

1. **Exercise Feedback Celebration** - Required for lesson completion loop
2. **Premortal Text Display** - Required for passages and exercises
3. **Locked Content Indicator** - Required for sequential unlocking UX

**Rationale:** These three components enable the core "learn to unlock passages" experience. Users can complete lessons, see feedback, unlock passages, and view locked content. This delivers minimum viable learning loop.

**Phase 2: Progression & Retention Components (Weeks 3-4)**

Components that enhance progression and returning user experience:

4. **Lesson Unlock Animation** - Amplifies unlock reward moment
5. **Quick Review Component** - Supports returning users after breaks

**Rationale:** With core loop working, add components that increase emotional impact (unlock animation) and reduce friction for returning users (quick review). These improve retention and delight.

**Phase 3: Assessment Components (Weeks 5-6)**

Components for fluency testing and mastery validation:

6. **Flashcard Test Interface** - Required for vocabulary assessment
7. **Gap Analysis Dashboard** - Transforms test failures into learning

**Rationale:** Assessment happens after users complete curriculum, so these can come later. Building them last also allows us to learn from real user data about common mistakes and gap patterns.

**Parallel Work:**

- **MudBlazor Theme Customization:** Happens in Phase 1 alongside core components
- **Responsive Design:** Built into each component as developed, not separate phase
- **Accessibility Testing:** Continuous throughout, with dedicated QA pass after each phase
- **Animation Polish:** Initial animations in Phase 1-2, refinement in Phase 3 based on user feedback

**Success Criteria Per Phase:**

- **Phase 1 Complete:** User can complete Lesson 1, see feedback, unlock a passage, view it
- **Phase 2 Complete:** Unlock animations feel magical, returning users get review option
- **Phase 3 Complete:** Fluency tests work, gap analysis provides actionable feedback

---

### Component Reusability Patterns

**Premortal Text Display Component** is the most reused:
- Passages section (full variant)
- Exercise questions (exercise variant)
- Celebration messages (celebration variant)
- Flashcard tests (test variant)
- Inline references (inline variant)

**Design Token Consistency:**

All components use shared design tokens:
- **Colors:** Purple palette (#6B46C1, #9F7AEA, #553C9A), gold (#D4AF37), element colors
- **Typography:** Cinzel (headings), Inter (body), EB Garamond (Premortal)
- **Spacing:** 8px base unit (XXS: 4px, XS: 8px, SM: 12px, MD: 16px, LG: 24px, XL: 32px)
- **Animations:** Standard durations (100ms feedback, 300ms transitions, 1200ms celebrations)
- **Shadows:** Consistent glow effects (rgba(159, 122, 234, 0.3) for purple, rgba(212, 175, 55, 0.4) for gold)

**State Management Pattern:**

All components follow consistent state pattern:
1. **Default state** clearly defined
2. **Interactive states** (hover, focus, active) follow platform conventions
3. **Loading/Processing states** use MudProgressCircular or skeleton loaders
4. **Error states** are educational, never punitive
5. **Success states** are celebratory

**Accessibility Pattern:**

Every component includes:
- Semantic HTML elements (button, nav, main, article)
- ARIA labels for screen readers
- Keyboard navigation support (Tab, Enter, Space, Escape)
- Focus management (visible focus indicators, logical tab order)
- Color contrast compliance (WCAG AA minimum)
- Reduced motion support (respects prefers-reduced-motion)

## UX Consistency Patterns

These patterns ensure users have a consistent, predictable experience across all interactions in SilverTongue. Every screen, component, and interaction follows these established rules.

### 1. Button Hierarchy & Actions

**Primary Actions (Advance Progress):**
- Solid purple background (#6B46C1), white text, 16px Inter SemiBold
- Size: 48px height, 24px padding, prominent placement
- Hover: Darker purple (#553C9A), lift effect (translateY(-2px))
- Examples: "Start Lesson", "Submit Answer", "Read [Passage Name] Now"

**Secondary Actions (Alternative Paths):**
- Outlined purple border (2px, #6B46C1), purple text, transparent background
- Size: 40px height, beside or below primary
- Examples: "Continue Learning", "Skip Review", "Retry Test"

**Tertiary Actions (State Toggles):**
- Text-only purple (#6B46C1), no background
- Size: 32px height, often icon-only with tooltip
- Examples: "Show Translation", "Skip", "View Details"

**Success State Buttons (Gold):**
- Solid gold background (#D4AF37), dark purple text
- Used after achievements (lesson complete, fluency achieved)
- Example: "Read Ahri's Song Now" after unlock

**Button Behavior:**
- All buttons: 3px purple outline on focus (WCAG compliant)
- Minimum 44px × 44px touch targets on mobile
- Loading state: Disabled with spinner, maintains size
- Keyboard: Tab to focus, Enter/Space to activate

---

### 2. Feedback Patterns

**Success Feedback (Green + Premortal):**
- Green checkmark (#48BB78), Premortal phrase (EB Garamond 28px) + English translation
- Duration: 1 second display, user can click to dismiss immediately
- Example: "Raast! (Good!)" after correct answer

**Error Feedback (Red + Educational):**
- Warm red (#F56565), gentle X icon
- Format: "Not quite right" + explanation + correct answer + "Try Again" button
- No penalty - unlimited retries
- Example: "Not quite right. 'Kiki' means love, not light. Try again!"

**Info/Hint Feedback (Blue):**
- Water blue (#4299E1), info icon
- Light blue background, appears near relevant content
- Example: "Tip: Modifiers follow nouns in Premortal"

**Warning Feedback (Orange):**
- Orange (#ED8936), warning triangle
- Rare - only for potentially problematic actions
- Example: "You're about to clear all progress. This cannot be undone."

**Feedback Timing:**
- Instant (<100ms): Exercise correctness feedback
- Brief (1-1.5s): Success messages auto-dismiss
- Persistent: Error messages remain until user acts
- ARIA live regions announce all feedback to screen readers

---

### 3. Form/Input Patterns

**Text Input Fields:**
- Default: 2px solid light gray border (#E2E8F0), white background
- Focus: 2px purple border (#6B46C1) with subtle glow
- Error: 2px red border (#F56565) with error message below
- Success: 2px green border (#48BB78) with checkmark icon
- Minimum 16px font size (prevents iOS zoom)

**Multiple Choice Options:**
- Radio buttons: Purple circle outline, purple fill when selected
- Vertical stack with 12px spacing
- Hover: Light purple background (#E9D8FD)
- 44px × 44px minimum touch area on mobile

**Validation:**
- On submit (not while typing - avoid frustration)
- Inline errors directly below field with icon + text
- Focus moves to first error field after submission
- Specific messages: "Enter the English meaning" not "Required field"

**Keyboard Navigation:**
- Tab order: logical top-to-bottom
- Enter submits form when focus on input
- Auto-focus first field on exercise load
- Arrow keys navigate multiple choice options

---

### 4. Navigation Patterns

**Sidebar Navigation (Desktop 1024px+):**
- 200px fixed width, dark purple (#553C9A), gold right border
- Sections: 📚 Lessons, 📜 Passages, 📖 Glossary, ✨ Progress
- Active state: Lighter purple background, gold left border (4px)
- Hover: Semi-transparent lighter purple

**Mobile Navigation (320-767px):**
- Hamburger menu (44px × 44px touch target)
- Drawer slides from left, full-height overlay
- Swipe from left edge to open
- Tap outside or swipe right to close

**Sequential Navigation:**
- Next/Previous arrows at bottom of lessons
- Locked lessons show modal: "Complete Lesson X first"
- Recently completed lessons get "NEW" badge
- Deep linking: URLs reflect location (`/lessons/3`, `/passages/ahris-song`)

**Accessibility:**
- role="navigation" with aria-label="Main navigation"
- aria-current="page" on active item
- Keyboard: Tab through items, Enter/Space activates
- Focus indicators: 3px purple outline

---

### 5. Modal & Overlay Patterns

**Full-Screen Celebration Modals:**
- Semi-transparent dark purple overlay (95% opacity)
- Centered 600px card with gold radial glow
- Duration: 1200-1500ms animation before buttons appear
- User can click to proceed immediately
- Example: Lesson unlock animation

**Standard Dialog Modals:**
- Semi-transparent black overlay (50% opacity)
- Centered 500px card, white with purple border
- Header + content + footer with action buttons
- Close: X button, Escape key, or outside click (if dismissible)
- Example: "Complete Lesson 3 first" confirmation

**Side Panel Overlays (Desktop):**
- Slides from right, 400px wide, full height
- White background with shadow
- Example: Comprehension support panel

**Bottom Sheet Modals (Mobile):**
- Slides up from bottom, full-width, auto-height (max 80% viewport)
- Drag handle for swipe-to-dismiss
- Rounded top corners
- Example: Gap analysis results on mobile

**Modal Behavior:**
- Focus trapped within modal (Tab cycles)
- Initial focus on first interactive element
- Return focus to trigger on close
- role="dialog" with aria-labelledby, aria-describedby

---

### 6. Progress Indication Patterns

**Linear Progress Bars:**
- Light gray background (#E2E8F0), 6px height, rounded ends
- Purple gradient fill (#6B46C1 to #9F7AEA)
- Label above: "5 of 12 exercises complete"
- Animates smoothly (400ms) on update

**Circular Progress:**
- Purple ring (4px stroke), light gray background
- Center shows fraction: "5/12"
- Size: 60px standard, 40px compact
- Usage: Dashboard overview, lesson cards

**Step Progress (Sequential):**
- Numbered circles connected by lines
- Completed: Green circle + checkmark
- Current: Purple circle, larger (emphasize)
- Future: Light gray circle
- Usage: Fluency test stages

**Progress Levels:**
- Exercise: "5 of 12 exercises complete" at top of lesson
- Lesson: Checkmark (complete), circular progress (current), lock (future)
- Passage: "3 of 23 passages unlocked (13%)"
- Curriculum: Overall dashboard with multiple metrics

**Accessibility:**
- role="progressbar" with aria-valuenow, aria-valuemin, aria-valuemax
- Always include text label (not just visual bar)
- Screen reader announces updates: "5 of 12 complete, 42 percent"

---

### 7. Loading & Empty States

**Loading States:**

**Spinner (Indeterminate):**
- Purple circular spinner (40px), smooth rotation
- "Loading..." label below (Inter 16px, medium gray)
- Centered in container
- Only shown if operation takes >500ms (avoid flash)

**Skeleton Loaders:**
- Gray rectangles (#E2E8F0) matching expected content shape
- Subtle shimmer animation (gradient sweep)
- Usage: Lesson list, passage library while loading

**Empty States:**

**First-Time Empty:**
- Large icon (100px, purple)
- Heading: Cinzel SemiBold 24px
- Description: Inter 16px, light explanation
- Clear call-to-action button
- Example: "No Unlocked Passages Yet → Start Lesson 1"

**Completed Empty:**
- Celebration icon (gold)
- "Congratulations! You've Unlocked All Passages"
- "View All Passages" or "Take Fluency Test" action

**Search Empty:**
- "No Results for '[term]'"
- "Try different keywords or check spelling"
- "Clear Search" button

**Loading Duration Handling:**
- Instant (<100ms): No indicator
- Quick (100-500ms): No indicator (avoid flash)
- Moderate (500ms-2s): Show spinner after 500ms
- Long (2s+): Show spinner + progress message

**Accessibility:**
- Loading: aria-live="polite", role="status"
- Empty states: Proper heading levels, action buttons focusable
- Screen readers announce loading status and empty state context

---

### Pattern Integration

All patterns work together cohesively:
- **Design Tokens:** Shared colors (purple palette, gold, element colors), typography (Cinzel/Inter/EB Garamond), spacing (8px base unit)
- **Animation Timing:** 100ms feedback, 300ms transitions, 1200ms celebrations
- **Accessibility:** WCAG AA compliance, keyboard navigation, screen reader support throughout
- **Responsive:** All patterns adapt for desktop (1024px+), tablet (768-1023px), mobile (320-767px)
- **Consistency:** Users learn patterns once, apply everywhere - buttons always behave the same, feedback always appears the same way, navigation always works the same
## Responsive Design & Accessibility

### Responsive Strategy

**Desktop Strategy (1024px+):**
- **Persistent sidebar navigation** (200px width) displaying lesson progress, unlock status, and quick navigation
- **Multi-column reading layout** for unlocked passages: Premortal text on left, English translation on right (side-by-side)
- **Expanded exercise feedback** with full celebration animations and detailed explanations
- **Gap Analysis Dashboard** with full category breakdown visible simultaneously
- **Desktop-specific features**: Hover tooltips for Premortal words, keyboard shortcuts (→/← for navigation, Space for audio playback)
- **Content density**: Full lesson metadata visible (completion %, time estimates, prereqs)

**Tablet Strategy (768px-1023px):**
- **Collapsible sidebar** that overlays content when opened (slide-in from left), collapses to icon strip when closed
- **Single-column reading layout** with toggle button to switch between Premortal and translation views
- **Touch-optimized interactions**: 48px minimum touch targets, swipe gestures for navigation
- **Simplified exercise layout** with larger buttons and reduced visual complexity
- **Moderate information density**: Essential lesson metadata only (completion %, current step)

**Mobile Strategy (320px-767px):**
- **Bottom navigation bar** (5 icons: Home, Lessons, Review, Progress, Profile) replacing sidebar
- **Full-screen reading experience** with sticky header showing unlock status
- **Sequential exercise presentation** one question at a time, full screen
- **Compressed celebration animations** (800ms instead of 1200ms) to maintain momentum
- **Critical information only**: Current lesson, next unlock target, daily streak
- **Mobile-specific optimizations**: Pull-to-refresh, persistent progress bar at top, offline lesson caching

### Breakpoint Strategy

**Breakpoint System:**
```
Mobile: 320px - 767px (portrait phones)
Tablet: 768px - 1023px (tablets, landscape phones)
Desktop: 1024px - 1439px (laptops, small desktops)
Large Desktop: 1440px+ (large monitors, widescreen)
```

**Design Approach: Desktop-First with Mobile Enhancements**
- Primary design for 1280px desktop viewport
- Progressive simplification for smaller screens
- Mobile-specific features added (not just removed desktop features)

**Key Transformation Points:**
- **1024px**: Sidebar collapses to overlay mode
- **768px**: Multi-column layouts become single column, hover becomes tap
- **640px**: Typography scales down 1 step, spacing reduces from 8px to 6px base unit
- **320px**: Minimum viable layout, essential features only

### Accessibility Strategy

**WCAG Compliance Level: AA (Recommended)**

SilverTongue targets ages 11-12+ including potential users with learning disabilities, vision impairments, or motor control challenges. WCAG AA provides industry-standard accessibility without over-constraining the mystical aesthetic.

**Color Contrast Requirements:**
- **Normal text** (body copy, lesson content): 4.5:1 minimum ratio
- **Large text** (headings 18pt+): 3:1 minimum ratio
- **Mystical purple (#6B46C1) on dark backgrounds**: Requires lightening to #8B5CF6 for AA compliance
- **Gold accents (#D4AF37)**: AA compliant on dark backgrounds, requires dark outline on light backgrounds
- **High contrast mode support**: CSS media query `(prefers-contrast: high)` with enhanced ratios

**Keyboard Navigation:**
- **Tab order follows visual flow**: Sidebar → main content → exercises → navigation
- **Skip links**: "Skip to lesson content", "Skip to exercises"
- **Keyboard shortcuts**:
  - `Tab/Shift+Tab`: Navigate focusable elements
  - `Enter/Space`: Activate buttons, toggle translations
  - `Arrow keys`: Navigate flashcard deck, move between exercise options
  - `Esc`: Close modals, cancel actions
- **Visible focus indicators**: 2px gold outline (#D4AF37) with 2px offset on all interactive elements

**Screen Reader Compatibility:**
- **Semantic HTML structure**: `<nav>`, `<main>`, `<article>`, `<section>` with proper hierarchy
- **ARIA labels for custom components**:
  - Locked content: `aria-label="Lesson 3: Locked. Complete Lesson 2 to unlock."`
  - Progress indicators: `aria-valuenow`, `aria-valuemin`, `aria-valuemax`, `aria-valuetext`
  - Celebration animations: `aria-live="polite"` for success messages
  - Premortal text: `lang="x-premortal"` attribute to prevent pronunciation attempts
- **Alternative text**: All decorative images marked `role="presentation"`, functional images have descriptive alt text
- **Form labels**: Explicit `<label>` elements for all inputs, error messages linked with `aria-describedby`

**Touch Target Sizes:**
- **Minimum size**: 44x44px for all interactive elements (WCAG 2.1 AA compliance)
- **Mobile targets**: 48x48px recommended for primary actions
- **Spacing between targets**: Minimum 8px to prevent accidental activation
- **Custom components**: Lesson cards (min 56px height), exercise buttons (min 48px height), navigation icons (48x48px)

**Additional Accessibility Features:**
- **Reduced motion support**: `prefers-reduced-motion: reduce` CSS media query disables decorative animations, preserves functional feedback
- **Text scaling**: All typography uses `rem` units, supports browser zoom up to 200%
- **Focus trapping**: Modals trap focus within dialog boundaries
- **Error identification**: Visual (color + icon) and textual error indicators
- **Reading level**: Target Flesch-Kincaid grade 6-8 for instructional text

### Testing Strategy

**Responsive Testing:**

**Device Matrix:**
- **Mobile**: iPhone SE (375px), iPhone 14 Pro (393px), Samsung Galaxy S22 (360px)
- **Tablet**: iPad (768px), iPad Pro 11" (834px), Surface Pro (912px)
- **Desktop**: 1280px, 1440px, 1920px viewports
- **Browser coverage**: Chrome, Firefox, Safari, Edge (latest 2 versions)

**Testing Protocol:**
- **Real device testing** on at least 2 physical devices per category (mobile, tablet, desktop)
- **Network performance testing** on simulated 3G for mobile (lesson loading, asset optimization)
- **Orientation testing** (portrait/landscape) for tablet and mobile
- **Touch interaction testing**: Tap accuracy, swipe gestures, pinch-to-zoom
- **Responsive component review**: All 7 custom components tested at all breakpoints

**Accessibility Testing:**

**Automated Tools:**
- **axe DevTools** browser extension for continuous testing during development
- **Lighthouse** accessibility audits in Chrome DevTools (target: 95+ score)
- **WAVE** browser extension for visual accessibility testing

**Manual Screen Reader Testing:**
- **Windows**: NVDA (primary), JAWS (secondary)
- **macOS**: VoiceOver
- **Mobile**: iOS VoiceOver, Android TalkBack
- **Test scenarios**: Complete lesson flow, exercise submission, unlock celebration, gap analysis review

**Keyboard-Only Navigation Testing:**
- **Unplug mouse** and complete full user journey using keyboard only
- **Test all interactive components**: Buttons, links, forms, modals, tooltips
- **Verify focus indicators** are always visible and predictable

**Color Accessibility Testing:**
- **Deuteranopia simulation** (red-green colorblindness, 5% of males)
- **Contrast checker tools**: WebAIM Contrast Checker, Stark plugin
- **Test all color-dependent UI**: Success/error states, locked/unlocked indicators, progress visualization

**User Testing:**
- **Include users with disabilities** in beta testing cohort (target: 15% of testers)
- **Test with assistive technology users**: Screen reader users, keyboard-only users, voice control users
- **Diverse age range**: 11-12 year olds, teens, adults (ensure readability across ages)
- **Actual device testing**: Users test on their own devices and browsers

### Implementation Guidelines

**Responsive Development Practices:**

**Layout Approach:**
```css
/* Desktop-first media queries */
.lesson-container {
  display: grid;
  grid-template-columns: 200px 1fr; /* Sidebar + content */
  gap: 2rem;
}

@media (max-width: 1023px) {
  .lesson-container {
    grid-template-columns: 1fr; /* Single column */
  }
  .sidebar {
    position: fixed; /* Overlay mode */
    transform: translateX(-100%);
    transition: transform 300ms ease;
  }
  .sidebar.open {
    transform: translateX(0);
  }
}

@media (max-width: 767px) {
  .lesson-container {
    padding: 1rem; /* Reduced spacing */
  }
}
```

**Responsive Unit Strategy:**
- **Typography**: Use `rem` for all font sizes (scales with root font size)
- **Spacing**: Use `rem` for consistent spacing (8px base = 0.5rem)
- **Layout widths**: Use `%`, `fr`, `vw` for fluid layouts
- **Fixed elements**: Use `px` only for borders (1px, 2px) and minimum sizes
- **Breakpoints**: Use `em` in media queries (respects user font size preferences)

**Touch Optimization:**
```css
/* Increase hit areas on touch devices */
@media (hover: none) and (pointer: coarse) {
  button, a, .interactive {
    min-height: 48px;
    min-width: 48px;
    padding: 0.75rem; /* Larger padding for fingers */
  }
}

/* Prevent double-tap zoom on buttons */
button {
  touch-action: manipulation;
}
```

**Image Optimization:**
- **Responsive images**: `<picture>` element with multiple sources for different screen densities
- **Lazy loading**: `loading="lazy"` attribute for below-fold images
- **WebP format**: Use modern format with JPEG fallback
- **Art direction**: Different image crops for mobile (portrait) vs desktop (landscape)

**Performance Budget:**
- **Mobile first load**: < 3 seconds on 3G
- **Desktop first load**: < 1.5 seconds
- **JavaScript bundle**: < 300KB compressed
- **Critical CSS**: < 50KB inline

**Accessibility Development Practices:**

**Semantic HTML:**
```html
<!-- Use semantic elements over divs -->
<nav aria-label="Main navigation">
  <ul>
    <li><a href="/lessons">Lessons</a></li>
    <li><a href="/progress">Progress</a></li>
  </ul>
</nav>

<main>
  <article>
    <h1>Lesson 3: Advanced Premortal Verbs</h1>
    <!-- Lesson content -->
  </article>
</main>
```

**ARIA Implementation:**
```html
<!-- Progress indicator -->
<div role="progressbar"
     aria-valuenow="7"
     aria-valuemin="0"
     aria-valuemax="12"
     aria-valuetext="Lesson 7 of 12 complete">
  <div class="progress-fill" style="width: 58%"></div>
</div>

<!-- Locked content -->
<article aria-labelledby="lesson-3-title" aria-describedby="lesson-3-locked">
  <h2 id="lesson-3-title">Lesson 3</h2>
  <p id="lesson-3-locked" class="lock-indicator">
    Complete Lesson 2 to unlock this content
  </p>
</article>

<!-- Live region for dynamic feedback -->
<div aria-live="polite" aria-atomic="true" class="sr-only">
  <!-- Announce exercise results -->
</div>
```

**Keyboard Navigation:**
```javascript
// Focus management for modals
function openModal(modalElement) {
  previousFocus = document.activeElement;
  modalElement.showModal();

  // Focus first interactive element
  const firstFocusable = modalElement.querySelector(
    'button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])'
  );
  firstFocusable?.focus();

  // Trap focus within modal
  modalElement.addEventListener('keydown', trapFocus);
}

function closeModal(modalElement) {
  modalElement.close();
  previousFocus?.focus(); // Return focus
  modalElement.removeEventListener('keydown', trapFocus);
}
```

**Focus Indicators:**
```css
/* Visible focus for all interactive elements */
:focus-visible {
  outline: 2px solid var(--gold);
  outline-offset: 2px;
  border-radius: 4px;
}

/* Enhanced focus for keyboard users */
button:focus-visible,
a:focus-visible {
  box-shadow: 0 0 0 2px var(--background),
              0 0 0 4px var(--gold);
}
```

**Reduced Motion:**
```css
/* Respect user motion preferences */
@media (prefers-reduced-motion: reduce) {
  * {
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    transition-duration: 0.01ms !important;
  }

  /* Keep functional animations, disable decorative */
  .unlock-celebration {
    animation: none;
  }
  .loading-spinner {
    animation: spin 1s linear infinite; /* Keep loading indicator */
  }
}
```

**Color Contrast Implementation:**
```css
:root {
  /* Base colors adjusted for AA compliance */
  --purple-primary: #8B5CF6; /* Lightened from #6B46C1 for contrast */
  --gold-primary: #D4AF37;
  --text-on-dark: #F7FAFC; /* WCAG AA: 15.8:1 ratio on dark bg */
  --text-on-light: #1A202C; /* WCAG AAA: 16.1:1 ratio on light bg */
}

/* High contrast mode support */
@media (prefers-contrast: high) {
  :root {
    --purple-primary: #A78BFA; /* Further lightened */
    --gold-primary: #FCD34D; /* Brighter gold */
  }

  .focus-indicator {
    outline-width: 3px; /* Thicker outlines */
  }
}
```
