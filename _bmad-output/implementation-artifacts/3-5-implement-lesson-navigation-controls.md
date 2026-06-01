# Story 3.5: Implement Lesson Navigation Controls

**Epic:** Epic 3 - Lesson Content & Navigation
**Status:** ready-for-dev
**Story Points:** 3
**Created:** 2026-03-31

## Story Description

Add Previous and Next lesson navigation buttons to the LessonDetail.razor page, allowing users to navigate smoothly through the curriculum. The Next button should be disabled with a tooltip when the next lesson is locked, and the Previous button should only show if there's a previous lesson.

## Prerequisites

- Story 1.4 (Core Data Models) complete - Lesson model available
- Story 1.6 (Progress Service) complete - IsLessonUnlocked() method available
- Story 1.9 (Cascading Parameters) complete - ProgressData available
- Story 2.1 (MudBlazor) complete - MudButton, MudTooltip components available
- Story 2.2-2.4 (Design System) complete - Colors, typography, design tokens
- Story 3.1 (Lesson Display) complete - LessonDetail.razor exists
- Story 3.3 (Sequential Unlocking Logic) complete - Access control implemented

## User Story

**As a** SilverTongue learner
**I want** to navigate to the next lesson upon completing the current lesson's requirements
**So that** I can progress smoothly through the curriculum without returning to the overview

## Acceptance Criteria

- [ ] Navigation buttons section added to bottom of LessonDetail.razor page
- [ ] "Next Lesson" button appears when next lesson exists (current ID < total lesson count)
- [ ] Next button navigates to `/lessons/{nextId}` when clicked
- [ ] Next button is disabled with tooltip "Complete quiz to unlock" when next lesson is locked
- [ ] Next button is enabled when next lesson is unlocked
- [ ] "Previous Lesson" button appears when previous lesson exists (current ID > 1)
- [ ] Previous button navigates to `/lessons/{previousId}` when clicked
- [ ] Navigation buttons use MudBlazor components (MudButton, MudTooltip)
- [ ] Buttons styled with mystical dark theme (purple/gold colors)
- [ ] Navigation is instant (Blazor SPA routing, no page reload)
- [ ] Buttons placed at bottom of page with proper spacing
- [ ] Build succeeds with 0 errors and 0 warnings
- [ ] Visual verification: Navigation buttons work correctly

## Implementation Tasks

### Task 1: Add Navigation Buttons Section to LessonDetail.razor

- [x] Open `Pages/LessonDetail.razor`
- [x] Locate the closing `</MudContainer>` tag (currently line 80)
- [x] Add navigation section before closing container (after cultural context section):
  ```razor
  <!-- Navigation Controls -->
  @if (_lesson != null)
  {
      <div class="lesson-navigation mt-6 mb-4">
          <!-- Buttons will be added in next tasks -->
      </div>
  }
  ```
- [x] Ensure navigation only shows when lesson loaded successfully (_lesson != null)

### Task 2: Implement Previous Lesson Button

- [x] Add Previous button logic inside navigation div:
  ```razor
  @if (LessonId > 1)
  {
      <MudButton Href="@($"/lessons/{LessonId - 1}")"
                 Color="Color.Secondary"
                 Variant="Variant.Outlined"
                 Class="mr-2"
                 StartIcon="@Icons.Material.Filled.ArrowBack">
          Previous Lesson
      </MudButton>
  }
  ```
- [x] Button only shows if LessonId > 1 (not first lesson)
- [x] Uses secondary color (gold) to distinguish from primary action
- [x] Outlined variant for secondary action styling
- [x] Includes left arrow icon for visual clarity

### Task 3: Implement Next Lesson Button Logic

- [x] Add Next button with unlock checking:
  ```razor
  @if (LessonId < LessonData.GetLessonCount())
  {
      var nextIsUnlocked = ProgressService.IsLessonUnlocked(LessonId + 1, Progress);

      @if (nextIsUnlocked)
      {
          <MudButton Href="@($"/lessons/{LessonId + 1}")"
                     Color="Color.Primary"
                     Variant="Variant.Filled"
                     EndIcon="@Icons.Material.Filled.ArrowForward">
              Next Lesson
          </MudButton>
      }
      else
      {
          <MudTooltip Text="Complete quiz to unlock">
              <MudButton Disabled="true"
                         Color="Color.Primary"
                         Variant="Variant.Filled"
                         EndIcon="@Icons.Material.Filled.Lock">
                  Next Lesson
              </MudButton>
          </MudTooltip>
      }
  }
  ```
- [x] Button only shows if next lesson exists (LessonId < total count)
- [x] Checks if next lesson is unlocked using ProgressService
- [x] Enabled button navigates to next lesson
- [x] Disabled button shows lock icon and tooltip
- [x] Uses primary color (purple) for main forward action

### Task 4: Add CSS Styling for Navigation Section (Optional)

**Note:** MudBlazor buttons already have good default styling. This task adds polish if needed.

- [ ] If custom styling desired, add to `LessonDetail.razor.css`:
  ```css
  .lesson-navigation {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: var(--spacing-4);
      padding: var(--spacing-4);
      border-top: 1px solid rgba(236, 201, 75, 0.2);
  }

  @media (max-width: 768px) {
      .lesson-navigation {
          flex-direction: column;
          gap: var(--spacing-2);
      }
  }
  ```
- [ ] Optional: Add hover effects if MudButton defaults aren't sufficient

### Task 5: Verify Navigation Functionality

- [x] Build project: `dotnet build` - verify 0 errors, 0 warnings
- [ ] Manual testing scenarios (User to verify):
  1. **Lesson 1 (first lesson):**
     - Previous button should NOT appear
     - Next button should appear and be enabled (lesson 2 is unlocked if CurrentLesson >= 2)

  2. **Lesson 2 (middle lesson):**
     - Previous button should appear (navigates to lesson 1)
     - Next button should appear:
       - Enabled if CurrentLesson >= 3
       - Disabled with tooltip if CurrentLesson = 2

  3. **Lesson 3 (last lesson):**
     - Previous button should appear (navigates to lesson 2)
     - Next button should NOT appear (no lesson 4)

  4. **Navigation functionality:**
     - Click Previous → Navigate to previous lesson instantly
     - Click Next → Navigate to next lesson instantly
     - Hover over disabled Next → Tooltip shows "Complete quiz to unlock"

### Task 6: Optional - Add Keyboard Navigation

**Note:** This task is optional per story requirements ("optionally support navigation").

If implementing keyboard shortcuts:
- [ ] Add keyboard event handler in @code block:
  ```csharp
  private void HandleKeyPress(KeyboardEventArgs e)
  {
      if (_lesson == null) return;

      // Arrow keys or J/K navigation
      if ((e.Key == "ArrowRight" || e.Key.ToLower() == "j") && LessonId < LessonData.GetLessonCount())
      {
          bool nextIsUnlocked = ProgressService.IsLessonUnlocked(LessonId + 1, Progress);
          if (nextIsUnlocked)
          {
              NavigationManager.NavigateTo($"/lessons/{LessonId + 1}");
          }
      }
      else if ((e.Key == "ArrowLeft" || e.Key.ToLower() == "k") && LessonId > 1)
      {
          NavigationManager.NavigateTo($"/lessons/{LessonId - 1}");
      }
  }
  ```
- [ ] Add `@onkeydown="HandleKeyPress"` to MudContainer element

### Task 7: Update Story Status

- [x] Mark all implementation tasks complete
- [x] Update story status to "review" in sprint-status.yaml
- [x] Verify build succeeds with 0 errors and 0 warnings
- [x] Document any deviations from original plan in story file

**Deviation Notes:**
- Changed `@{ bool nextIsUnlocked = ... }` to `var nextIsUnlocked = ...` to fix Razor syntax error RZ1010 (no need for @{ } inside @if blocks)

## Files to Modify

1. **Pages/LessonDetail.razor** (PRIMARY - Main implementation)
   - Add navigation buttons section before closing MudContainer
   - Previous button (conditional: LessonId > 1)
   - Next button (conditional: LessonId < total count, unlock check)
   - MudTooltip for locked next lessons
   - Uses existing injected services (NavigationManager, ProgressService, Progress)

2. **Pages/LessonDetail.razor.css** (OPTIONAL - Only if custom styling needed)
   - .lesson-navigation class for button layout
   - Responsive styling for mobile viewports
   - Optional hover effects

## Definition of Done

- [x] Navigation buttons section added to LessonDetail.razor
- [x] Next button shows when next lesson exists
- [x] Next button navigates to next lesson when unlocked
- [x] Next button disabled with tooltip when next lesson locked
- [x] Previous button shows when previous lesson exists
- [x] Previous button navigates to previous lesson
- [x] Buttons use MudButton and MudTooltip components
- [x] Buttons styled with mystical dark theme
- [x] Navigation is instant (SPA routing)
- [x] Buttons placed at bottom with proper spacing
- [x] Build succeeds with 0 errors and 0 warnings
- [ ] Visual verification: Navigation works correctly (User to verify)
- [x] Story status updated to "review" in sprint-status.yaml

## Dev Notes - Context from Research

### Current LessonDetail.razor Structure (from Story 3.1)

**File Location:** `SilverTongue/Pages/LessonDetail.razor`

**Current Sections (in order):**
1. Lesson title (MudText, Typo.h3, gold color)
2. Main lesson content (MudPaper)
3. Vocabulary section (MudPaper with MudList)
4. Grammar rules section (MudPaper with MudList)
5. Cultural context section (MudPaper, optional)
6. **NEW:** Navigation buttons (to be added at bottom)

**Current Injected Services (from Story 3.3):**
```csharp
[Inject]
public NavigationManager NavigationManager { get; set; } = default!;

[Inject]
public ProgressService ProgressService { get; set; } = default!;

[CascadingParameter]
public ProgressData Progress { get; set; } = new();
```

**All Required Services Already Injected** - No additional injections needed!

### LessonData Methods (from Story 1.4)

**File Location:** `SilverTongue/Data/LessonData.cs`

**Available Methods:**
```csharp
public static Lesson? GetLesson(int id)
    // Returns lesson by ID or null

public static List<Lesson> GetAllLessons()
    // Returns all lessons ordered by OrderIndex

public static int GetLessonCount()
    // Returns total lesson count (currently 3)
```

**Current Data:** 3 lessons (IDs: 1, 2, 3)

**Navigation Logic:**
- First lesson: ID = 1, no previous button
- Last lesson: ID = 3, no next button
- Middle lessons: Both buttons show

### ProgressService Integration (from Story 1.6)

**File Location:** `SilverTongue/Services/ProgressService.cs`

**IsLessonUnlocked Method:**
```csharp
public bool IsLessonUnlocked(int lessonId, ProgressData progress)
{
    return lessonId <= progress.CurrentLesson;
}
```

**How It Works:**
- `Progress.CurrentLesson` = highest accessible lesson ID
- Lesson N is unlocked if: `N <= Progress.CurrentLesson`
- Example: CurrentLesson = 2 → lessons 1-2 unlocked, lesson 3 locked

**For Next Button:**
```csharp
bool nextIsUnlocked = ProgressService.IsLessonUnlocked(LessonId + 1, Progress);
```

### MudBlazor Button Patterns (from Story 3.2)

**From Lessons.razor:**
```razor
<MudButton Href="@($"/lessons/{lesson.Id}")"
           Color="Color.Primary"
           Variant="Variant.Filled">
    View Lesson
</MudButton>
```

**MudButton Properties:**
- `Href` - Navigation URL (alternative to OnClick)
- `Color` - Primary (purple), Secondary (gold)
- `Variant` - Filled (solid), Outlined (border only), Text (plain)
- `Disabled` - Boolean to disable button
- `StartIcon` / `EndIcon` - Material icons before/after text
- `Class` - CSS classes for spacing/layout

**MudTooltip Usage:**
```razor
<MudTooltip Text="Tooltip message">
    <MudButton>Button</MudButton>
</MudTooltip>
```

### Design System Colors (from Stories 2.2-2.4)

**From app.css:**
```css
--color-primary: var(--purple-500);     /* #9F7AEA - Primary purple */
--color-secondary: var(--gold-500);     /* #ECC94B - Warm gold */
--neutral-gray: #718096;                 /* Disabled state */

--shadow-glow-gold: 0 0 20px rgba(236, 201, 75, 0.3);
--transition-normal: 200ms;
--ease-smooth: cubic-bezier(0.4, 0, 0.2, 1);
```

**Button Styling Pattern (from Lessons.razor.css):**
```css
::deep .mud-button {
    transition: all var(--transition-fast) var(--ease-smooth);
}

::deep .mud-button:hover {
    box-shadow: var(--shadow-glow-gold);
    transform: scale(1.05);
}
```

**Existing button hover effects already applied** - No additional CSS needed unless customizing layout.

### Material Icons Available

**Arrow Icons:**
- `Icons.Material.Filled.ArrowForward` - Right arrow (for Next button)
- `Icons.Material.Filled.ArrowBack` - Left arrow (for Previous button)
- `Icons.Material.Filled.Lock` - Lock icon (for disabled Next button)

**Pattern:**
```razor
<MudButton StartIcon="@Icons.Material.Filled.ArrowBack">Previous</MudButton>
<MudButton EndIcon="@Icons.Material.Filled.ArrowForward">Next</MudButton>
```

### Edge Cases Handling

**Case 1: First Lesson (ID = 1)**
- Previous button: Don't show (`@if (LessonId > 1)`)
- Next button: Show if total count > 1

**Case 2: Last Lesson (ID = 3, count = 3)**
- Previous button: Show (`LessonId > 1` is true)
- Next button: Don't show (`@if (LessonId < LessonData.GetLessonCount())`)

**Case 3: Next Lesson Locked**
- Show disabled button with tooltip
- Tooltip text: "Complete quiz to unlock"
- Icon changes from ArrowForward to Lock

**Case 4: Invalid Lesson ID**
- Navigation section wrapped in `@if (_lesson != null)`
- Only shows when valid lesson loaded

### Navigation Performance

**Blazor SPA Routing:**
- Route changes handled client-side
- No page reload required
- Meets NFR-P4: Lesson transitions < 200ms
- Uses existing OnParametersSetAsync in LessonDetail

**Route Pattern:**
- Current: `/lessons/{LessonId:int}`
- Previous: `/lessons/{LessonId - 1}`
- Next: `/lessons/{LessonId + 1}`

### Responsive Design Considerations

**Desktop (default):**
- Buttons in horizontal row
- Previous on left, Next on right
- Space between buttons

**Mobile (optional CSS):**
- Stack buttons vertically
- Full width for better tap targets
- Maintain spacing between buttons

### Accessibility

**MudButton Accessibility:**
- MudBlazor provides built-in ARIA attributes
- Disabled state properly announced
- Keyboard navigation supported (Tab, Enter)

**MudTooltip Accessibility:**
- Tooltip content announced by screen readers
- Shows on hover and focus
- Dismisses on blur or mouse leave

### Testing Strategy

**Manual Testing Scenarios:**

1. **New User (CurrentLesson = 1):**
   - Lesson 1: No Previous, Next enabled
   - Lesson 2: Previous enabled, Next disabled (locked)
   - Lesson 3: Cannot access (redirected by Story 3.3)

2. **Progress User (CurrentLesson = 2):**
   - Lesson 1: No Previous, Next enabled
   - Lesson 2: Previous enabled, Next disabled (locked)
   - Lesson 3: Cannot access (redirected)

3. **Advanced User (CurrentLesson = 3):**
   - Lesson 1: No Previous, Next enabled
   - Lesson 2: Previous enabled, Next enabled
   - Lesson 3: Previous enabled, No Next (last lesson)

4. **Navigation Functionality:**
   - Click Previous → Instantly navigate to previous lesson
   - Click Next → Instantly navigate to next lesson
   - Hover disabled Next → Tooltip appears
   - URL updates correctly

**Build Validation:**
- Run `dotnet build` - must succeed with 0 errors, 0 warnings

## Architecture Compliance

**Blazor WebAssembly Requirements:**
- Component-based architecture (.razor files)
- Client-side routing with NavigationManager
- SPA navigation (no page reloads)
- Cascading parameters for shared state

**MudBlazor Integration:**
- Uses MudButton component for consistent styling
- Uses MudTooltip for contextual help
- Follows MudBlazor parameter conventions
- Inherits theme and styling

**Design System Compliance:**
- Uses primary color (purple) for main action (Next)
- Uses secondary color (gold) for secondary action (Previous)
- Applies spacing tokens (mt-6, mb-4, mr-2)
- Uses Material icons for visual clarity

**State Management:**
- Read-only access to ProgressData (no mutations)
- Uses ProgressService for unlock checks
- Services already injected (no new injections)

## Known Considerations

1. **Quiz Integration Not Yet Implemented:** Story 3.5 shows disabled button with "Complete quiz to unlock" tooltip, but actual quiz functionality will be added in Epic 5 (Stories 5.1-5.4). For now, lessons unlock based on ProgressData.CurrentLesson value.

2. **Keyboard Navigation Optional:** Story requirements state keyboard shortcuts are optional. Implementing arrow key or J/K navigation is a nice-to-have enhancement but not required for MVP.

3. **Button Layout:** Buttons placed at bottom of page after all content. This follows standard content → navigation pattern for learning applications.

4. **Last Lesson Behavior:** When viewing the last lesson, only Previous button shows. Future stories may add a "Return to Overview" or "View Certificate" button for completion flow.

5. **Mobile Responsiveness:** MudButton has good default mobile styling. Optional CSS task adds explicit mobile layout if custom styling needed.

## Dependencies

**Depends On:**
- Story 1.4: Create Core Data Models (Lesson model, LessonData)
- Story 1.6: Implement Progress Service Business Logic (IsLessonUnlocked)
- Story 1.9: Implement Cascading Parameters (ProgressData)
- Story 2.1: Install MudBlazor (MudButton, MudTooltip)
- Story 3.1: Create Lesson Display Component (LessonDetail.razor exists)
- Story 3.3: Implement Sequential Lesson Unlocking Logic (services injected)

**Blocks:**
- Story 5.3: Integrate Quiz with Lesson Unlocking (will enable Next button unlocking)
- Future story: Add "Complete" button to mark lesson finished (may replace/supplement Next)

## Resources

- [Blazor NavigationManager Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/routing#uri-and-navigation-state-helpers)
- [MudBlazor Button Documentation](https://mudblazor.com/components/button)
- [MudBlazor Tooltip Documentation](https://mudblazor.com/components/tooltip)
- [MudBlazor Icons Documentation](https://mudblazor.com/features/icons)
- [Blazor Keyboard Events](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/event-handling)

---

**Created by:** BMad Method - bmad-create-story workflow
**Implementation workflow:** bmad-dev-story
