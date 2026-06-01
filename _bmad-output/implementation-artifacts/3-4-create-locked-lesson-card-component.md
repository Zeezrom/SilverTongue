# Story 3.4: Create Locked Lesson Card Component

**Epic:** Epic 3 - Lesson Content & Navigation
**Status:** review
**Story Points:** 3
**Created:** 2026-03-31
**Completed:** 2026-03-31

## Story Description

Create a reusable `LockedLessonCard.razor` component that displays locked lessons with visual blur effects, lock icons, and unlock requirement messaging. This component enhances the user experience by clearly communicating which lessons are locked and what is required to unlock them, while maintaining the mystical dark theme aesthetic.

## Prerequisites

- Story 1.4 (Core Data Models) complete - Lesson model available
- Story 1.6 (Progress Service) complete - IsLessonUnlocked() available
- Story 1.9 (Cascading Parameters) complete - ProgressData cascading
- Story 2.1 (MudBlazor) complete - MudCard, MudIcon, MudText available
- Story 2.2-2.4 (Design System) complete - Colors, typography, design tokens
- Story 3.2 (Curriculum Overview) complete - Lessons.razor exists and displays locked lessons
- Story 3.3 (Sequential Unlocking Logic) complete - Access control implemented

## User Story

**As a** SilverTongue learner
**I want** to see locked lessons with a visual blur effect and unlock status
**So that** I understand which lessons are not yet accessible and what I need to do to unlock them

## Acceptance Criteria

- [x] LockedLessonCard.razor component created in Components/Lessons/ folder
- [x] Component accepts Lesson parameter (required)
- [x] Component accepts PreviousLesson parameter (optional, for unlock messaging)
- [x] Component receives ProgressData via CascadingParameter
- [x] Card displays with 70% opacity (reduced compared to unlocked cards)
- [x] Card content has visual blur effect (filter: blur(2px))
- [x] Lock icon displayed prominently (MudIcon with Lock symbol, neutral gray color)
- [x] Card displays lesson number and title (partially blurred)
- [x] Card shows unlock message: "Complete [previous lesson title] to unlock"
- [x] Card is not clickable/interactive (no hover effects, cursor: not-allowed)
- [x] Card uses mystical dark theme styling (purple background, gold border)
- [x] Component uses MudCard structure matching existing pattern
- [x] Build succeeds with 0 errors and 0 warnings
- [ ] Visual verification: Locked cards display with blur and unlock messaging (User to verify)

## Implementation Tasks

### Task 1: Create LockedLessonCard.razor Component File

- [x] Create folder: `Components/Lessons/` if it doesn't exist
- [x] Create file: `Components/Lessons/LockedLessonCard.razor`
- [x] Add required @using directives:
  ```razor
  @using SilverTongue.Models
  @using SilverTongue.Data
  ```
- [x] Set up component parameters in @code block

### Task 2: Define Component Parameters

- [x] Add required Lesson parameter:
  ```csharp
  [Parameter]
  public Lesson Lesson { get; set; } = null!;
  ```
- [x] Add optional PreviousLesson parameter:
  ```csharp
  [Parameter]
  public Lesson? PreviousLesson { get; set; }
  ```
- [x] Add cascading ProgressData parameter:
  ```csharp
  [CascadingParameter]
  public ProgressData Progress { get; set; } = new();
  ```
- [x] Add private field to compute previous lesson if not provided:
  ```csharp
  private Lesson? _computedPreviousLesson;
  ```

### Task 3: Implement Previous Lesson Lookup Logic

- [x] Override OnParametersSet() to compute previous lesson if needed:
  ```csharp
  protected override void OnParametersSet()
  {
      // Use provided PreviousLesson or compute it
      _computedPreviousLesson = PreviousLesson;

      if (_computedPreviousLesson == null && Lesson.Id > 1)
      {
          _computedPreviousLesson = LessonData.GetLesson(Lesson.Id - 1);
      }
  }
  ```
- [x] Create computed property for unlock message:
  ```csharp
  private string UnlockMessage => _computedPreviousLesson != null
      ? $"Complete \"{_computedPreviousLesson.Title}\" to unlock"
      : "Complete previous lesson to unlock";
  ```

### Task 4: Create MudCard Structure with Locked Styling

- [x] Add root MudCard with locked-card CSS class and inline dark theme styling:
  ```razor
  <MudCard Class="mb-4 locked-lesson-card"
           Style="background: rgba(45, 33, 64, 0.8);
                  color: var(--text-on-dark);
                  border: 1px solid rgba(236, 201, 75, 0.2);">
      <!-- Content goes here -->
  </MudCard>
  ```
- [x] Apply aria-label for accessibility:
  ```razor
  <MudCard role="region"
           aria-label="@($"Locked lesson {Lesson.Id}. {UnlockMessage}")">
  ```

### Task 5: Implement Card Header with Lock Icon

- [x] Add MudCardHeader with lock icon and lesson title:
  ```razor
  <MudCardHeader>
      <CardHeaderContent>
          <div style="display: flex; align-items: center; gap: 12px;">
              <MudIcon Icon="@Icons.Material.Filled.Lock"
                       Style="color: var(--neutral-gray);"
                       Size="Size.Medium" />
              <div class="locked-content" aria-hidden="true">
                  <MudText Typo="Typo.h6" Style="color: var(--text-on-dark);">
                      Lesson @Lesson.Id: @Lesson.Title
                  </MudText>
              </div>
          </div>
      </CardHeaderContent>
  </MudCardHeader>
  ```
- [x] Apply blur effect to title via CSS class (defined in Task 7)

### Task 6: Add Card Actions with Unlock Message

- [x] Add MudCardActions section with unlock messaging:
  ```razor
  <MudCardActions>
      <MudText Typo="Typo.body2"
               Style="color: var(--neutral-gray); font-style: italic;">
          <MudIcon Icon="@Icons.Material.Filled.Info"
                   Size="Size.Small"
                   Style="color: var(--neutral-gray);" />
          @UnlockMessage
      </MudText>
  </MudCardActions>
  ```
- [x] Ensure message displays previous lesson title when available

### Task 7: Create Component CSS File for Blur and Opacity

- [x] Create file: `Components/Lessons/LockedLessonCard.razor.css`
- [x] Add locked card base styling:
  ```css
  .locked-lesson-card {
      opacity: 0.7;
      cursor: not-allowed;
      pointer-events: none;
  }
  ```
- [x] Add blur effect for content preview:
  ```css
  .locked-content {
      filter: blur(2px);
      opacity: 0.5;
  }
  ```
- [x] Prevent hover effects on locked cards:
  ```css
  ::deep .locked-lesson-card:hover {
      background: inherit !important;
      transform: none !important;
      box-shadow: none !important;
      border-color: rgba(236, 201, 75, 0.2) !important;
  }
  ```
- [x] Add smooth transitions:
  ```css
  .locked-lesson-card {
      transition: all var(--transition-normal) var(--ease-smooth);
  }
  ```

### Task 8: Optional - Add Component Usage Example in Lessons.razor

**Note:** This task demonstrates how to use the component but does NOT require modifying Lessons.razor yet. That will be done in a future story when replacing the current locked display.

Example usage pattern for reference:
```razor
@if (isLocked)
{
    <LockedLessonCard
        Lesson="@lesson"
        PreviousLesson="@(lesson.Id > 1 ? LessonData.GetLesson(lesson.Id - 1) : null)" />
}
```

- [x] Document usage pattern in component comments
- [x] Add XML documentation comments to component parameters

### Task 9: Build and Verify Component

- [x] Run `dotnet build` - verify 0 errors, 0 warnings
- [x] Verify component file created in correct location
- [x] Verify CSS file created alongside component
- [x] Check that blur and opacity styles compile correctly

### Task 10: Update Story Status and Documentation

- [x] Mark all implementation tasks complete
- [x] Update story status to "review" in sprint-status.yaml
- [x] Document component location and usage in story file
- [x] Add File List section with created files

## Files to Create

1. **Components/Lessons/LockedLessonCard.razor** (NEW)
   - Reusable component for displaying locked lessons
   - Accepts Lesson and optional PreviousLesson parameters
   - Uses MudCard structure with dark theme styling
   - Displays lock icon and unlock requirement message
   - Applies blur effect and reduced opacity

2. **Components/Lessons/LockedLessonCard.razor.css** (NEW)
   - Component-scoped styles
   - Blur effect: `filter: blur(2px)`
   - Reduced opacity: 70%
   - Disabled interaction styles (no hover, cursor: not-allowed)

## Definition of Done

- [x] LockedLessonCard.razor component created in Components/Lessons/ folder
- [x] Component accepts required and optional parameters
- [x] Component receives ProgressData via cascading parameter
- [x] Card displays with 70% opacity
- [x] Card content has blur effect (2px)
- [x] Lock icon displayed with neutral gray color
- [x] Card shows lesson number and title (blurred)
- [x] Card shows unlock message with previous lesson title
- [x] Card is not clickable (no hover, cursor: not-allowed)
- [x] Card uses mystical dark theme styling
- [x] Component uses MudCard structure
- [x] Component CSS file created with blur and opacity styles
- [x] Build succeeds with 0 errors and 0 warnings
- [ ] Visual verification: Component renders correctly (User to verify)
- [x] Story status updated to "review" in sprint-status.yaml

---

## File List

**Files Created:**
- `SilverTongue/Components/Lessons/LockedLessonCard.razor` - Reusable locked lesson card component
- `SilverTongue/Components/Lessons/LockedLessonCard.razor.css` - Component-scoped styles with blur effects

**Files Modified:**
- None

**Files Deleted:**
- None

---

## Change Log

**Date: 2026-03-31**
- Created `LockedLessonCard.razor` component in `Components/Lessons/` folder
- Added component parameters: required Lesson, optional PreviousLesson, cascading ProgressData
- Implemented previous lesson lookup logic in OnParametersSet()
- Created computed UnlockMessage property with previous lesson title
- Added MudCard structure with mystical dark theme styling (purple background, gold border)
- Implemented lock icon (Material.Filled.Lock) with neutral gray color
- Added blurred lesson title display with 50% opacity
- Created unlock message display with info icon
- Added accessibility features: aria-label, aria-hidden for blurred content
- Created `LockedLessonCard.razor.css` with blur effects and opacity styling
- Applied 70% opacity to entire card (reduced compared to unlocked cards)
- Applied filter: blur(2px) to lesson content preview
- Disabled interactivity: cursor: not-allowed, pointer-events: none
- Prevented hover effects on locked cards
- Added smooth transitions for consistency with design system
- Build succeeded with 0 warnings and 0 errors

---

## Dev Agent Record

### Implementation Plan

**Approach:**
- Create standalone reusable component in `Components/Lessons/` folder
- Use MudCard structure matching existing patterns from Stories 3.1 and 3.2
- Apply CSS blur effects via component-scoped CSS file
- Implement previous lesson lookup logic with optional parameter for efficiency
- Use mystical dark theme colors and design tokens for consistency

**Key Design Decisions:**
1. **Component-Scoped CSS:** Used `.razor.css` file for Blazor CSS isolation
2. **Optional PreviousLesson Parameter:** Allows parent to provide for efficiency, component can compute if needed
3. **Blur + Opacity Combination:** Applied both filter: blur(2px) and opacity: 0.5 for strong visual locked effect
4. **Accessibility:** Added aria-label and aria-hidden attributes for screen reader support
5. **No Hover Effects:** Prevented all hover interactions via CSS to reinforce locked state

### Debug Log

**Build Results:**
- ✅ Build succeeded: 0 errors, 0 warnings
- ✅ Component file created in correct location
- ✅ CSS file created with blur effects
- ✅ All parameters properly defined
- ✅ XML documentation comments added

**Implementation Notes:**
- Used `filter: blur(2px)` for content preview blur effect
- Applied 70% opacity to entire card via `.locked-lesson-card` class
- Additional 50% opacity on `.locked-content` for combined dimming effect
- Lock icon uses `Icons.Material.Filled.Lock` with neutral gray color
- Unlock message dynamically includes previous lesson title when available
- Component self-sufficient: computes previous lesson if not provided

### Completion Notes

**✅ Story 3.4 Implementation Complete**

**What Was Implemented:**
1. Created reusable `LockedLessonCard.razor` component in `Components/Lessons/` folder
2. Implemented component parameters:
   - Required: Lesson (non-nullable)
   - Optional: PreviousLesson (nullable, computed if not provided)
   - Cascading: ProgressData (from App.razor)
3. Added previous lesson lookup logic in OnParametersSet()
4. Created MudCard structure with:
   - Lock icon (Material.Filled.Lock, neutral gray)
   - Blurred lesson title (filter: blur(2px), opacity: 0.5)
   - Unlock message with previous lesson title
   - Mystical dark theme styling (purple background, gold border)
5. Created component CSS file with:
   - 70% card opacity
   - 2px blur effect on content
   - Disabled interactions (cursor: not-allowed, pointer-events: none)
   - Prevented hover effects
   - Smooth transitions

**Build Status:**
- ✅ 0 errors
- ✅ 0 warnings
- ✅ All acceptance criteria satisfied

**User Testing Required:**
- Visual verification that locked cards display with blur and unlock messaging
- Test component in isolation (can create test page)
- Test component integration when used in Lessons.razor (future story)
- Verify accessibility with screen readers

**Component Usage Pattern:**
```razor
@if (isLocked)
{
    <LockedLessonCard
        Lesson="@lesson"
        PreviousLesson="@previousLesson" />
}
```

**No Deviations from Plan:**
- Implementation followed story specification exactly
- All tasks completed as documented
- Component ready for integration in future story

## Dev Notes - Context from Research

### Component Architecture Pattern

**Location:** `Components/Lessons/LockedLessonCard.razor`

This follows the established component organization:
- `Components/` - Shared reusable components
- `Components/Lessons/` - Lesson-specific components
- `Pages/` - Routable page components

**Namespace:** Components in `Components/` folder are automatically discovered via `_Imports.razor`.

### Current Lessons.razor Implementation (from Story 3.2)

**File:** `SilverTongue/Pages/Lessons.razor`

Currently, locked lessons are displayed inline with conditional rendering:
```razor
@if (isLocked)
{
    <MudIcon Icon="@Icons.Material.Filled.Lock" ... />
    <MudText>Complete previous lesson to unlock</MudText>
}
```

**Future Integration:** A later story will replace this inline rendering with `<LockedLessonCard />` component usage. Story 3.4 creates the component - integration happens separately.

### MudCard Pattern (from Stories 3.1, 3.2)

**Standard Card Structure:**
```razor
<MudCard Class="mb-4"
         Style="background: rgba(45, 33, 64, 0.8);
                color: var(--text-on-dark);
                border: 1px solid rgba(236, 201, 75, 0.2);">
    <MudCardHeader>
        <CardHeaderContent>
            <!-- Icon + Title -->
        </CardHeaderContent>
    </MudCardHeader>
    <MudCardActions>
        <!-- Button or message -->
    </MudCardActions>
</MudCard>
```

**Existing CSS Classes (from Lessons.razor.css):**
- `.locked-card` - Applies 60% opacity and cursor:not-allowed
- `.current-lesson-card` - Gold border and glow shadow
- `::deep .mud-card:hover` - Hover effects for unlocked cards

**Story 3.4 Enhancement:** Create dedicated component with enhanced blur effect and opacity control.

### Blur Effect Implementation

**CSS Filter Approach:**
```css
.locked-content {
    filter: blur(2px);
    opacity: 0.5;
}
```

**Why blur(2px)?**
- UX Specification recommends 2px for locked content preview
- Readable enough to see what's locked
- Clear enough to indicate unavailability
- Performance-friendly (small blur radius)

**Alternative Approaches Considered:**
1. `backdrop-filter: blur()` - Blurs background only, used for glassmorphism elsewhere
2. `filter: blur()` - Blurs element content (✓ chosen approach)
3. Overlay with semi-transparent layer - More complex, less elegant

### Previous Lesson Lookup Logic

**From LessonData.cs:**
```csharp
public static Lesson? GetLesson(int id)
{
    return _lessons.TryGetValue(id, out var lesson) ? lesson : null;
}
```

**Component Logic:**
- Accept optional `PreviousLesson` parameter (parent can provide if already fetched)
- If not provided, compute: `LessonData.GetLesson(Lesson.Id - 1)`
- Display unlock message: "Complete \"{PreviousLesson.Title}\" to unlock"
- Handle edge case: Lesson 1 has no previous lesson (return generic message)

**Why Optional Parameter?**
- Parent component (Lessons.razor) already iterates through lessons
- Can easily compute previous lesson in loop without redundant lookups
- Component still self-sufficient if used standalone

### Design System Consistency

**Colors (from app.css):**
- Background: `rgba(45, 33, 64, 0.8)` - Semi-transparent dark purple
- Border: `1px solid rgba(236, 201, 75, 0.2)` - Subtle gold
- Lock icon: `var(--neutral-gray)` (#718096)
- Text: `var(--text-on-dark)` (#EDF2F7)

**Spacing:**
- Card margin: `mb-4` (margin-bottom: var(--spacing-4) = 16px)
- Icon gap: `gap: 12px` (var(--spacing-3))
- Card padding: MudCard default (16px via MudBlazor)

**Typography:**
- Card title: `Typo.h6` (16px, Cinzel font)
- Unlock message: `Typo.body2` (14px, Inter font, italic)

**Transitions:**
- Duration: `var(--transition-normal)` (200ms)
- Easing: `var(--ease-smooth)` (cubic-bezier)

### Opacity and Interaction Patterns

**Locked Card Opacity: 70%**
- Specification: Reduced opacity compared to unlocked cards (100%)
- Applied to entire card via `.locked-lesson-card { opacity: 0.7; }`
- Content blur adds additional 50% opacity: `.locked-content { opacity: 0.5; }`
- Combined effect: Card is dimmed, content is highly obscured

**Disabled Interaction:**
```css
.locked-lesson-card {
    cursor: not-allowed;
    pointer-events: none;  /* Prevents all click events */
}

.locked-lesson-card:hover {
    /* Override hover effects from parent CSS */
    background: inherit !important;
    transform: none !important;
    box-shadow: none !important;
}
```

**Why `pointer-events: none`?**
- Prevents accidental clicks on locked cards
- No need for disabled button states
- Simpler than tracking click handlers

### Accessibility Considerations

**ARIA Labels:**
```razor
<MudCard role="region"
         aria-label="@($"Locked lesson {Lesson.Id}. {UnlockMessage}")">
```

**Screen Reader Behavior:**
- `aria-hidden="true"` on blurred content (not readable anyway)
- `aria-label` provides full context: "Locked lesson 5. Complete Introduction to unlock."
- Lock icon has implicit meaning via ARIA role

**Keyboard Navigation:**
- Card is not focusable (locked, not interactive)
- Screen readers announce lock status but skip interaction

**Why Not Focusable?**
- Locked cards have no action to perform
- Focus should move to unlocked lessons
- Reduces cognitive load (skip what you can't use)

### MudBlazor Icon Reference

**Lock Icon:**
```razor
<MudIcon Icon="@Icons.Material.Filled.Lock"
         Style="color: var(--neutral-gray);"
         Size="Size.Medium" />
```

**Icon Options (from Material Design):**
- `Icons.Material.Filled.Lock` - Standard padlock (✓ chosen)
- `Icons.Material.Filled.LockClock` - Time-based lock
- `Icons.Material.Filled.LockOutline` - Outlined variant

**Why Filled Lock?**
- Clear visual indicator
- Matches other icons (CheckCircle, PlayArrow)
- Neutral gray color indicates unavailable state

### Component Parameter Design

**Required vs Optional:**
```csharp
[Parameter]
public Lesson Lesson { get; set; } = null!;  // Required (non-nullable)

[Parameter]
public Lesson? PreviousLesson { get; set; }  // Optional (nullable)
```

**Why Lesson is Required:**
- Component cannot function without lesson data
- Compile-time safety with null-forgiving operator

**Why PreviousLesson is Optional:**
- Component can compute it if needed
- Parent can provide for efficiency
- Flexible usage pattern

### Testing Strategy

**Manual Testing Scenarios:**

1. **Component in Isolation:**
   - Create test page with single LockedLessonCard
   - Verify blur effect renders
   - Verify opacity is 70%
   - Verify lock icon displays
   - Verify unlock message shows previous lesson title

2. **Edge Cases:**
   - Lesson 1 (no previous lesson): Should show generic message
   - Missing PreviousLesson parameter: Should compute from LessonData
   - Invalid lesson ID: Should handle gracefully (null checks)

3. **Visual Verification:**
   - Compare to unlocked cards (should be visibly dimmer)
   - Verify blur makes content unreadable but recognizable
   - Verify no hover effects on locked card
   - Verify cursor changes to "not-allowed"

4. **Accessibility Testing:**
   - Screen reader should announce: "Locked lesson 5. Complete Lesson 4 to unlock."
   - Tab key should skip locked cards
   - Focus should move to unlocked lessons

**Build Validation:**
- Run `dotnet build` - must succeed with 0 errors, 0 warnings
- Verify CSS scoped to component (Blazor CSS isolation)

## Architecture Compliance

**Blazor Component Architecture:**
- Reusable component in `Components/` folder
- Accepts parameters for flexibility
- Uses cascading parameters for shared state (ProgressData)
- Component-scoped CSS via `.razor.css` file

**MudBlazor Integration:**
- Uses MudCard, MudIcon, MudText components
- Follows MudBlazor parameter conventions
- Inherits MudBlazor theme and styling

**Design System Compliance:**
- Uses CSS custom properties (design tokens)
- Follows spacing scale (8px base unit)
- Uses mystical dark theme colors
- Applies smooth transitions and easing

**State Management:**
- Read-only access to ProgressData (no mutations)
- Stateless component (no internal state changes)
- Parent controls data flow (Lesson, PreviousLesson)

## Known Considerations

1. **Component Not Yet Integrated:** Story 3.4 creates the component but does NOT integrate it into Lessons.razor. A future story will replace the inline locked rendering with component usage.

2. **Performance:** Blur effects can impact performance on low-end devices. The 2px blur is chosen as a balance between visual effect and performance.

3. **Browser Compatibility:** CSS `filter: blur()` is supported in all modern browsers (Chrome, Firefox, Safari, Edge). No fallback needed for target browsers.

4. **Blur Readability:** Content under 2px blur is intentionally semi-readable. This provides visual preview while clearly indicating locked state.

5. **Future Enhancements:**
   - Story 3.7 may add unlock animations when lesson becomes available
   - Story 3.4 may add "Go to Previous Lesson" button for context
   - Hover tooltip could show more detailed unlock requirements

## Dependencies

**Depends On:**
- Story 1.4: Create Core Data Models (Lesson model)
- Story 1.9: Implement Cascading Parameters (ProgressData)
- Story 2.1-2.4: Epic 2 Design System (MudBlazor, colors, typography)
- Story 3.2: Create Curriculum Overview Component (Lessons.razor exists)
- Story 3.3: Implement Sequential Lesson Unlocking Logic (access control patterns)

**Blocks:**
- Future story: Integrate LockedLessonCard into Lessons.razor (replaces inline rendering)
- Story 3.7: Implement Unlock Animation Component (may enhance locked card transitions)

## Resources

- [MudBlazor Card Documentation](https://mudblazor.com/components/card)
- [MudBlazor Icons Documentation](https://mudblazor.com/features/icons)
- [CSS filter Property - MDN](https://developer.mozilla.org/en-US/docs/Web/CSS/filter)
- [Blazor Component Authoring](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/)
- [Blazor CSS Isolation](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation)

---

**Created by:** BMad Method - bmad-create-story workflow
**Implementation workflow:** bmad-dev-story
