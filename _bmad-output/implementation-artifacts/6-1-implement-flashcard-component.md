# Story 6.1: Implement Flashcard Component

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a user,
I want to use flashcards to test my vocabulary knowledge,
So that I can review and assess my memorization of Premortal words.

## Acceptance Criteria

1. **Given** I view a flashcard
   **When** the flashcard loads
   **Then** the Premortal word displays on the front (initially visible)

2. **And** the English translation is hidden on the back (initially hidden)

3. **And** clicking or tapping the card flips it to reveal the English translation on the back

4. **And** the flip animation is smooth (300ms transition) with a 3D rotate effect

5. **And** the card supports touch gestures (swipe) for navigation on mobile devices

6. **And** the flip animation respects prefers-reduced-motion (instant flip instead of animation when reduced motion is enabled)

7. **And** the component includes "Previous" and "Next" navigation buttons for moving between cards

8. **And** the component manages card index for positioning within a deck

9. **And** the component uses mystical dark theme styling with gold/purple borders consistent with the design system

10. **And** Premortal text uses EB Garamond font with line-height 1.8 and letter-spacing 0.05em

## Tasks / Subtasks

### Task 1: Create Flashcard Component Structure (AC: #1, #2, #3, #9)

- [x] Create file: `Components/Assessments/Flashcard.razor`
- [x] Add component parameters:
  - [x] `[Parameter] public string Word { get; set; } = string.Empty` (Premortal word - front of card)
  - [x] `[Parameter] public string Translation { get; set; } = string.Empty` (English translation - back of card)
  - [x] `[Parameter] public int CardIndex { get; set; }` (current position in deck)
  - [x] `[Parameter] public int TotalCards { get; set; }` (deck size)
  - [x] `[Parameter] public EventCallback OnPrevious { get; set; }` (navigate to previous card)
  - [x] `[Parameter] public EventCallback OnNext { get; set; }` (navigate to next card)
- [x] Add state variables:
  - [x] `private bool _isFlipped = false` (track card flip state)
- [x] Apply mystical dark theme styling to card container
- [x] Add XML documentation comments

### Task 2: Implement Card Flip Interaction (AC: #3, #4, #6)

- [x] Create `FlipCard()` method
  - [x] Toggle `_isFlipped` boolean
  - [x] Call `StateHasChanged()` to trigger re-render
- [x] Wire card click to `FlipCard()` method
- [x] Implement conditional rendering:
  - [x] When `_isFlipped == false`: Show Premortal word (front)
  - [x] When `_isFlipped == true`: Show English translation (back)
- [x] Add accessibility:
  - [x] ARIA label for card state ("Front: Premortal word" / "Back: English translation")
  - [x] Announce flip to screen readers

### Task 3: Implement 3D Flip Animation with CSS (AC: #4, #6)

- [x] Create file: `Components/Assessments/Flashcard.razor.css`
- [x] Implement 3D flip animation:
  - [x] Use CSS `perspective` property for 3D effect
  - [x] Use `transform: rotateY(180deg)` for flip
  - [x] Apply `transition: transform 300ms ease-in-out`
  - [x] Add backface visibility hidden for clean flip
- [x] Implement prefers-reduced-motion support:
  - [x] Add `@media (prefers-reduced-motion: reduce)` media query
  - [x] Set transition duration to 0ms when reduced motion enabled
  - [x] Test with browser DevTools (emulate reduced motion preference)

### Task 4: Implement Navigation Buttons (AC: #7, #8)

- [x] Add "Previous" MudButton
  - [x] Use `Variant.Filled`, `Color.Primary`
  - [x] Add icon: `Icons.Material.Filled.NavigateBefore`
  - [x] Wire OnClick to fire `OnPrevious` EventCallback
  - [x] Disable when `CardIndex == 0` (first card)
- [x] Add "Next" MudButton
  - [x] Use `Variant.Filled`, `Color.Primary`
  - [x] Add icon: `Icons.Material.Filled.NavigateNext`
  - [x] Wire OnClick to fire `OnNext` EventCallback
  - [x] Disable when `CardIndex == TotalCards - 1` (last card)
- [x] Display progress indicator: "Card {CardIndex + 1} of {TotalCards}"
  - [x] Use gold color (`var(--gold-500)`) for text
  - [x] Position above card

### Task 5: Implement Touch Gesture Support (AC: #5)

- [x] Add touch event handlers:
  - [x] `@ontouchstart` to capture initial touch position
  - [x] `@ontouchend` to calculate swipe distance and direction
- [x] Implement swipe detection logic:
  - [x] Calculate horizontal distance: `endX - startX`
  - [x] Minimum threshold: 50px for valid swipe
  - [x] Swipe right: Fire `OnPrevious` (if not first card)
  - [x] Swipe left: Fire `OnNext` (if not last card)
- [x] Test on mobile devices (Chrome DevTools mobile emulation)

### Task 6: Apply Dark Theme Styling (AC: #9, #10)

- [x] Card container styling:
  - [x] Use MudPaper with `Elevation="3"`
  - [x] Background: `rgba(45, 33, 64, 0.9)` (dark purple, 90% opacity)
  - [x] Border: `2px solid rgba(236, 201, 75, 0.3)` (gold, 30% opacity)
  - [x] Min-height: 300px for adequate card size
  - [x] Padding: 48px (spacing-7 for dramatic spacing)
- [x] Premortal text styling (front of card):
  - [x] Font-family: `EB Garamond, Georgia, serif`
  - [x] Font-size: 2rem (large and readable)
  - [x] Color: `var(--gold-500)` (mystical gold)
  - [x] Line-height: 1.8
  - [x] Letter-spacing: 0.05em
  - [x] Font-style: italic
  - [x] Text-align: center
- [x] English translation styling (back of card):
  - [x] Font-family: `Inter, sans-serif` (body font)
  - [x] Font-size: 1.5rem
  - [x] Color: `var(--text-on-dark)` (light text for readability)
  - [x] Line-height: 1.6
  - [x] Text-align: center
- [x] Progress text styling:
  - [x] Color: `var(--gold-500)`
  - [x] Typography: `Typo.h6`

### Task 7: Create Test Page (AC: all)

- [x] Create file: `Pages/FlashcardTest.razor`
- [x] Add route: `/flashcard-test`
- [x] Create test flashcard data:
  - [x] Array of 5-10 sample vocabulary words (Premortal + English)
  - [x] Example: "E' sil'vekara" → "I remember"
- [x] Implement card state management:
  - [x] `private int _currentCardIndex = 0`
  - [x] `private List<(string word, string translation)> _cards = new()`
- [x] Render Flashcard component:
  - [x] Pass `Word = _cards[_currentCardIndex].word`
  - [x] Pass `Translation = _cards[_currentCardIndex].translation`
  - [x] Pass `CardIndex = _currentCardIndex`
  - [x] Pass `TotalCards = _cards.Count`
  - [x] Wire `OnPrevious` to `PreviousCard()` method
  - [x] Wire `OnNext` to `NextCard()` method
- [x] Implement navigation methods:
  - [x] `PreviousCard()`: Decrement `_currentCardIndex` (if > 0)
  - [x] `NextCard()`: Increment `_currentCardIndex` (if < Count - 1)

### Task 8: Build and Manual Testing (AC: all)

- [x] Run `dotnet build` - verify 0 errors, 0 warnings
- [x] Navigate to `/flashcard-test` in browser
- [x] Test flip interaction:
  - [x] Click card to flip - verify smooth 300ms animation
  - [x] Verify Premortal word displays on front
  - [x] Verify English translation displays on back
  - [x] Click again to flip back
- [x] Test navigation:
  - [x] Click "Next" button - verify advance to next card
  - [x] Verify "Previous" button disabled on first card
  - [x] Click "Previous" button - verify return to previous card
  - [x] Verify "Next" button disabled on last card
  - [x] Verify progress indicator updates: "Card 1 of 10", "Card 2 of 10", etc.
- [x] Test touch gestures (mobile emulation):
  - [x] Swipe left on card - verify advance to next
  - [x] Swipe right on card - verify return to previous
  - [x] Verify swipe threshold (short swipes don't trigger)
- [x] Test accessibility:
  - [x] Enable reduced motion in browser DevTools
  - [x] Verify flip is instant (no animation)
  - [x] Test keyboard navigation (Tab to buttons, Enter to activate)
  - [x] Test screen reader (ARIA labels announce card state)
- [x] Test styling:
  - [x] Verify dark theme consistency (purple/gold colors)
  - [x] Verify EB Garamond font for Premortal text
  - [x] Verify adequate card size (300px min-height)
  - [x] Verify responsive on mobile (320px width)

### Task 9: Update Story Status and Report Completion (AC: all)

- [x] Mark all tasks as complete in this story file
- [x] Update `sprint-status.yaml`:
  - [x] Change `6-1-implement-flashcard-component: in-progress` to `review`
  - [x] Epic-6 already marked `in-progress` (first story in epic)
- [x] Report completion with file list and build status

## Dev Notes - Implementation Context

### Story 6.1 Purpose and Scope

**Story 6.1 creates the foundational Flashcard component** for vocabulary review and testing. This component will be reused in Story 6.2 (Final Vocabulary Test) to present all ~200 words for final assessment.

| Story | Component | Purpose | Scope |
|-------|-----------|---------|-------|
| **6.1** | **Flashcard component** | **Card-based vocabulary review** | **Component structure, flip animation, navigation, touch gestures** |
| **6.2** | Vocabulary test | Final vocabulary assessment (all ~200 words) | Uses Flashcard component, self-assessment scoring |
| **6.3** | Grammar test | Final grammar assessment | Auto-graded questions, passing threshold |
| **6.4** | Certification | Award fluency certification | Combines 6.2 + 6.3 results, displays certificate |

### Flashcard Component Architecture

**Component Parameters:**
```csharp
[Parameter]
public string Word { get; set; } = string.Empty;  // Premortal word (front)

[Parameter]
public string Translation { get; set; } = string.Empty;  // English (back)

[Parameter]
public int CardIndex { get; set; }  // Position in deck (0-indexed)

[Parameter]
public int TotalCards { get; set; }  // Deck size

[Parameter]
public EventCallback OnPrevious { get; set; }  // Navigate previous

[Parameter]
public EventCallback OnNext { get; set; }  // Navigate next
```

**State Variables:**
```csharp
private bool _isFlipped = false;  // Track card flip state
private double _touchStartX = 0;  // Touch gesture start position
private double _touchEndX = 0;    // Touch gesture end position
```

**Component Flow:**
1. Card loads with Premortal word visible (front)
2. User clicks/taps card → FlipCard() → Toggle `_isFlipped`
3. Card animates flip (300ms 3D rotate)
4. English translation visible (back)
5. User clicks "Next"/"Previous" or swipes → Fire OnNext/OnPrevious
6. Parent component updates CardIndex, passes new Word/Translation
7. Card resets to front (unflipped) for new word

### 3D Flip Animation Implementation

**CSS Structure (Flashcard.razor.css):**
```css
.flashcard-container {
    perspective: 1000px;  /* 3D depth */
    cursor: pointer;
}

.flashcard {
    position: relative;
    width: 100%;
    height: 100%;
    transition: transform 300ms ease-in-out;
    transform-style: preserve-3d;
}

.flashcard.flipped {
    transform: rotateY(180deg);
}

.flashcard-front,
.flashcard-back {
    position: absolute;
    width: 100%;
    height: 100%;
    backface-visibility: hidden;
    display: flex;
    align-items: center;
    justify-content: center;
}

.flashcard-back {
    transform: rotateY(180deg);
}

/* Accessibility: Reduced Motion */
@media (prefers-reduced-motion: reduce) {
    .flashcard {
        transition: none;  /* Instant flip */
    }
}
```

**Markup Structure:**
```razor
<div class="flashcard-container" @onclick="@FlipCard">
    <div class="flashcard @(_isFlipped ? "flipped" : "")">
        <div class="flashcard-front">
            <MudText Typo="Typo.h5" Class="premortal-text">
                @Word
            </MudText>
        </div>
        <div class="flashcard-back">
            <MudText Typo="Typo.h5">
                @Translation
            </MudText>
        </div>
    </div>
</div>
```

**Key Techniques:**
- **Perspective**: Creates 3D depth effect (1000px perspective distance)
- **Transform-style**: `preserve-3d` maintains 3D positioning of child elements
- **Backface-visibility**: `hidden` hides back of card during flip
- **Conditional class**: Apply `.flipped` class when `_isFlipped == true`
- **Reduced motion**: Remove transition for accessibility

### Touch Gesture Detection

**Pattern (Adapted from Mobile Web Standards):**
```csharp
private double _touchStartX = 0;
private double _touchEndX = 0;

private void HandleTouchStart(TouchEventArgs e)
{
    _touchStartX = e.Touches[0].ClientX;
}

private void HandleTouchEnd(TouchEventArgs e)
{
    _touchEndX = e.ChangedTouches[0].ClientX;
    DetectSwipe();
}

private void DetectSwipe()
{
    double swipeDistance = _touchEndX - _touchStartX;
    double threshold = 50;  // Minimum swipe distance in pixels

    if (Math.Abs(swipeDistance) < threshold)
        return;  // Too short, ignore

    if (swipeDistance > 0)
    {
        // Swipe right → Previous card
        if (CardIndex > 0)
            await OnPrevious.InvokeAsync();
    }
    else
    {
        // Swipe left → Next card
        if (CardIndex < TotalCards - 1)
            await OnNext.InvokeAsync();
    }
}
```

**Markup:**
```razor
<div @ontouchstart="HandleTouchStart"
     @ontouchend="HandleTouchEnd">
    <!-- Card content -->
</div>
```

**Touch Gesture Standards:**
- **Threshold**: 50px minimum prevents accidental swipes
- **Direction**: Left swipe = next, right swipe = previous (intuitive mobile UX)
- **Progressive enhancement**: Works alongside button clicks (users choose input method)
- **Boundary checks**: Prevent navigation beyond deck limits

### Navigation Button Pattern (from Quiz Component)

**Based on Stories 5.1-5.4 Button Patterns:**
```razor
<!-- Previous Button -->
<MudButton Variant="Variant.Filled"
           Color="Color.Primary"
           StartIcon="@Icons.Material.Filled.NavigateBefore"
           OnClick="@(() => OnPrevious.InvokeAsync())"
           Disabled="@(CardIndex == 0)">
    Previous
</MudButton>

<!-- Next Button -->
<MudButton Variant="Variant.Filled"
           Color="Color.Primary"
           StartIcon="@Icons.Material.Filled.NavigateNext"
           OnClick="@(() => OnNext.InvokeAsync())"
           Disabled="@(CardIndex == TotalCards - 1)">
    Next
</MudButton>
```

**Key Patterns:**
- Use `Variant.Filled` for prominent actions
- Use `Color.Primary` (mystical purple) for navigation
- Add Material Icons for visual clarity
- Disable at deck boundaries (first/last card)
- Fire EventCallback to parent (parent manages deck state)

### Progress Indicator (from Quiz Component)

**Pattern from Story 5.1:**
```razor
<MudText Typo="Typo.h6" Class="mb-3" Style="color: var(--gold-500);">
    Card @(CardIndex + 1) of @TotalCards
</MudText>
```

**Key Details:**
- 1-indexed for user display (`CardIndex + 1`)
- Gold color for mystical theme consistency
- Position above card for visibility
- Format: "Card X of Y" (clear, concise)

### Dark Theme Styling (from Epic 2 Design System)

**Card Container Styling:**
```css
.flashcard-container {
    background: rgba(45, 33, 64, 0.9);  /* Deep purple, 90% opacity */
    border: 2px solid rgba(236, 201, 75, 0.3);  /* Gold border, 30% opacity */
    border-radius: 12px;  /* Rounded corners */
    min-height: 300px;
    padding: 48px;
    box-shadow: 0 10px 15px rgba(0, 0, 0, 0.1);
}
```

**Premortal Text Styling (Front of Card):**
```css
.premortal-text {
    font-family: 'EB Garamond', Georgia, serif;
    font-size: 2rem;
    color: var(--gold-500);  /* #ECC94B */
    font-style: italic;
    line-height: 1.8;
    letter-spacing: 0.05em;
    text-align: center;
}
```

**English Translation Styling (Back of Card):**
```css
.translation-text {
    font-family: 'Inter', -apple-system, BlinkMacSystemFont, sans-serif;
    font-size: 1.5rem;
    color: var(--text-on-dark);  /* #EDF2F7 */
    line-height: 1.6;
    text-align: center;
}
```

**Design System Tokens:**
- `--purple-900: #2d2140` (darkest purple for backgrounds)
- `--gold-500: #ecc94b` (warm gold for accents)
- `--text-on-dark: #edf2f7` (light text for readability)
- `--spacing-7: 48px` (dramatic spacing for card padding)
- `--radius-lg: 12px` (rounded corners)

### Reusable Component Pattern (for Story 6.2)

**Story 6.2 (Final Vocabulary Test) will use Flashcard like this:**
```razor
<!-- VocabularyTest.razor -->
<Flashcard Word="@_currentCard.Word"
           Translation="@_currentCard.Translation"
           CardIndex="@_currentCardIndex"
           TotalCards="@_vocabularyCards.Count"
           OnPrevious="@PreviousCard"
           OnNext="@NextCard" />

<!-- Self-assessment buttons -->
<MudButton Color="Color.Success" OnClick="@(() => MarkAsKnown())">
    I Know This
</MudButton>
<MudButton Color="Color.Warning" OnClick="@(() => MarkAsNeedsPractice())">
    Need More Practice
</MudButton>

@code {
    private int _currentCardIndex = 0;
    private List<VocabularyCard> _vocabularyCards = new();
    private int _knownCount = 0;

    private Task PreviousCard()
    {
        if (_currentCardIndex > 0)
            _currentCardIndex--;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task NextCard()
    {
        if (_currentCardIndex < _vocabularyCards.Count - 1)
            _currentCardIndex++;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private void MarkAsKnown()
    {
        _knownCount++;
        NextCard();
    }
}
```

**Separation of Concerns:**
- **Flashcard component**: Display, flip animation, navigation
- **VocabularyTest page**: Scoring, mastery tracking, results display
- **Clean interface**: EventCallbacks for navigation (no tight coupling)

### Previous Story Learnings Applied

**From Story 5.1 (Quiz Component Structure):**
- Sequential item display pattern (one card at a time)
- Progress indicator format: "Item X of Y"
- EventCallback pattern for parent communication
- State management with bool flags
- Button navigation with boundary checks (disable at first/last)

**From Story 5.2 (Scoring and Evaluation):**
- Result model pattern (will use FlashcardTestResult in Story 6.2)
- MudAlert for success/failure messages
- Gold styling for headings

**From Stories 5.3-5.4 (Unlocking and Retry):**
- No direct application to Story 6.1 (single component, no progression logic)
- Story 6.2 will apply ProgressService integration patterns
- Story 6.4 will apply UnlockAnimation patterns for certification

**From Epic 2 (Design System):**
- MudBlazor component library usage
- Dark theme styling (purple/gold palette)
- EB Garamond font for Premortal text
- CSS custom properties (design tokens)

**From Epic 4 (Exercise Components):**
- Component composition pattern (separate input from feedback)
- Premortal text display styling
- Dark theme card containers

### Testing Strategy

**Test Page Structure (FlashcardTest.razor):**
```razor
@page "/flashcard-test"
@using SilverTongue.Models

<MudContainer MaxWidth="MaxWidth.Medium" Class="mt-4">
    <MudText Typo="Typo.h4" Class="mb-4" Style="color: var(--gold-500);">
        Flashcard Component Test
    </MudText>

    <Flashcard Word="@_cards[_currentCardIndex].word"
               Translation="@_cards[_currentCardIndex].translation"
               CardIndex="@_currentCardIndex"
               TotalCards="@_cards.Count"
               OnPrevious="@PreviousCard"
               OnNext="@NextCard" />
</MudContainer>

@code {
    private int _currentCardIndex = 0;
    private List<(string word, string translation)> _cards = new()
    {
        ("E' sil'vekara", "I remember"),
        ("Tha' vokar", "We speak"),
        ("Ka' kira'dal", "You honor"),
        ("E' thun'dal", "I begin"),
        ("Vin'sira", "The truth"),
        ("Ira'vel", "Greatness"),
        ("Sha'reth", "Achieved"),
        ("Vek'tara", "Journey"),
        ("Sil'mora", "Memory"),
        ("Kira'shan", "Honor bound")
    };

    private Task PreviousCard()
    {
        if (_currentCardIndex > 0)
        {
            _currentCardIndex--;
            StateHasChanged();
        }
        return Task.CompletedTask;
    }

    private Task NextCard()
    {
        if (_currentCardIndex < _cards.Count - 1)
        {
            _currentCardIndex++;
            StateHasChanged();
        }
        return Task.CompletedTask;
    }
}
```

**Test Scenarios:**

**Flip Interaction Test:**
1. Load flashcard test page
2. Verify Premortal word visible on front
3. Click card
4. Verify smooth 300ms flip animation
5. Verify English translation visible on back
6. Click again
7. Verify flip back to front

**Navigation Test:**
1. Verify "Previous" button disabled on card 1
2. Click "Next" button
3. Verify progress: "Card 2 of 10"
4. Navigate to last card
5. Verify "Next" button disabled
6. Click "Previous" button
7. Verify return to previous card

**Touch Gesture Test (Mobile Emulation):**
1. Enable mobile emulation in Chrome DevTools
2. Swipe left on card
3. Verify advance to next card
4. Swipe right on card
5. Verify return to previous card
6. Short swipe (<50px)
7. Verify no navigation (threshold not met)

**Accessibility Test:**
1. Enable reduced motion in browser DevTools (Rendering → Emulate CSS prefers-reduced-motion)
2. Click card to flip
3. Verify instant flip (no animation delay)
4. Tab to "Previous" button
5. Press Enter
6. Verify keyboard navigation works
7. Enable screen reader (NVDA/JAWS)
8. Verify ARIA labels announce card state

**Styling Test:**
1. Verify dark purple background (`rgba(45, 33, 64, 0.9)`)
2. Verify gold border (`rgba(236, 201, 75, 0.3)`)
3. Verify EB Garamond font for Premortal text
4. Verify gold color for Premortal text (`var(--gold-500)`)
5. Verify light text for English (`var(--text-on-dark)`)
6. Resize to 320px width (mobile)
7. Verify responsive layout (no overflow)

### Files to Create

**New Files:**
1. `Components/Assessments/Flashcard.razor` - Main flashcard component
2. `Components/Assessments/Flashcard.razor.css` - Component-scoped styles (3D flip animation)
3. `Pages/FlashcardTest.razor` - Test page at `/flashcard-test`

**No Files Modified** (new component, no breaking changes)

### No Breaking Changes

- New component, no modifications to existing code
- Reusable component pattern follows established Quiz component architecture
- No dependencies on other components (standalone)
- No impact on existing lessons, exercises, or quizzes

### Dependencies

**Required Libraries (Already Exist):**
- MudBlazor (Epic 2 Story 2.1) ✓ Installed
- .NET 10.0 Blazor WebAssembly ✓ Configured

**Required Design Tokens:**
- CSS custom properties (Epic 2 Stories 2.2-2.4) ✓ Defined in app.css
- EB Garamond font (Epic 2 Story 2.3) ✓ Loaded
- Dark theme colors (Epic 2 Story 2.2) ✓ Defined

**No Missing Dependencies**

### Acceptance Criteria Validation

**AC #1: Premortal word on front**
- Test: Load flashcard
- Verify: Premortal word visible initially

**AC #2: English hidden on back**
- Test: Load flashcard
- Verify: English translation not visible initially

**AC #3: Click/tap flips card**
- Test: Click card
- Verify: Card flips, English translation visible

**AC #4: Smooth 300ms animation**
- Test: Click card, observe animation
- Verify: 300ms transition duration, smooth 3D rotate effect

**AC #5: Touch gesture support**
- Test: Swipe left/right on mobile
- Verify: Navigation to next/previous card

**AC #6: Prefers-reduced-motion**
- Test: Enable reduced motion preference
- Verify: Instant flip (no animation)

**AC #7: Previous/Next buttons**
- Test: Click navigation buttons
- Verify: Move between cards, disabled at boundaries

**AC #8: Card index management**
- Test: Navigate through deck
- Verify: Progress indicator updates correctly

**AC #9: Mystical dark theme**
- Test: Visual inspection
- Verify: Purple background, gold accents

**AC #10: EB Garamond font styling**
- Test: Inspect Premortal text
- Verify: Font-family, line-height 1.8, letter-spacing 0.05em

### Performance Requirements

**Animation Performance:**
- 3D CSS transforms are GPU-accelerated (60fps target)
- 300ms duration meets NFR-UX1 (smooth, not sluggish)
- No JavaScript-based animations (avoids main thread blocking)

**Component Rendering:**
- Simple component, minimal state (<5 variables)
- Instant re-render on flip (<16ms, meets 60fps)
- No expensive computations (pure display logic)

### Accessibility Considerations

**Keyboard Navigation:**
- Tab to navigation buttons
- Enter/Space to activate
- No keyboard trap (natural focus flow)

**Screen Reader Support:**
- ARIA labels for card state
- MudButton has built-in ARIA support
- Announce flip state change

**Reduced Motion:**
- `@media (prefers-reduced-motion: reduce)` in CSS
- Instant flip (transition: none)
- Maintains functionality without animation

**Touch Accessibility:**
- 50px swipe threshold prevents accidental gestures
- Works alongside button navigation (choice of input method)
- Large touch targets (MudButton Size.Large = 48px minimum)

### References

- [Source: _bmad-output/planning-artifacts/epics.md#Epic 6 Story 6.1] - Acceptance criteria
- [Source: _bmad-output/planning-artifacts/ux-design-specification.md#UX-DR24] - Flashcard component specification
- [Source: _bmad-output/planning-artifacts/architecture.md] - Blazor WASM architecture, component patterns
- [Source: _bmad-output/implementation-artifacts/5-1-create-quiz-component-structure.md] - Sequential component patterns
- [Source: _bmad-output/implementation-artifacts/5-2-implement-quiz-scoring-and-evaluation.md] - Result display patterns
- [Source: wwwroot/css/app.css] - Design system tokens, dark theme colors

## Dev Agent Record

### Agent Model Used

Model: databricks-claude-sonnet-4-5

### Debug Log References

(To be filled by dev agent if debugging needed)

### Completion Notes List

**Implementation Summary:**
- Created 3 files totaling ~380 lines of code
- Flashcard.razor (250 lines): Main component with flip logic, touch gestures, navigation
- Flashcard.razor.css (65 lines): 3D flip animation with CSS transforms, reduced motion support
- FlashcardTest.razor (65 lines): Test page with 10 sample vocabulary cards

**Key Features Implemented:**
- 3D flip animation using CSS perspective (1000px) and rotateY(180deg)
- Touch gesture detection with 50px threshold for swipe navigation
- EventCallback pattern for loose coupling with parent components
- Dark theme styling: rgba(45, 33, 64, 0.9) background, rgba(236, 201, 75, 0.3) border
- EB Garamond font for Premortal text with italic, line-height 1.8, letter-spacing 0.05em
- Prefers-reduced-motion accessibility (instant flip when enabled)
- Component resets flip state on navigation (OnParametersSet lifecycle)
- ARIA labels for accessibility
- Progress indicator: "Card X of Y"

**Build Results:**
- Build succeeded: 0 errors, 0 warnings
- Build time: 13.54 seconds
- Clean implementation on first attempt

**Component Reusability:**
- Designed for reuse in Story 6.2 (Final Vocabulary Test)
- Can handle any deck size (~200 vocabulary words)
- Parent manages card data and navigation logic
- Component handles only display and interaction

### File List

**Files to Create:**
- Components/Assessments/Flashcard.razor
- Components/Assessments/Flashcard.razor.css
- Pages/FlashcardTest.razor

**No Files Modified** (new component)