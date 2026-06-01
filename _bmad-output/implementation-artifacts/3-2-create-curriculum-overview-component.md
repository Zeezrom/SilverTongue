# Story 3.2: Create Curriculum Overview Component

**Epic:** Epic 3 - Lesson Content & Navigation
**Status:** review
**Story Points:** 5
**Created:** 2026-03-31
**Completed:** 2026-03-31

## Story Description

Create a CurriculumOverview component that displays all lessons in sequential order with visual indicators showing which lessons are completed, current, or locked. This provides users with a clear view of their progress through the Premortal language curriculum and allows them to navigate to available lessons.

## Prerequisites

- Story 1.4 (Core Data Models) complete - Lesson model and LessonData available
- Story 1.9 (Cascading Parameters) complete - ProgressData available
- Story 2.1 (MudBlazor) complete - MudCard components available
- Story 2.2-2.4 (Design System) complete - Colors, typography, design tokens
- Story 2.5 (MainLayout) complete - Navigation foundation
- Story 3.1 (Lesson Display) complete - LessonDetail route target

## User Story

**As a** SilverTongue learner
**I want** to see the overall curriculum structure and my current position
**So that** I understand my progress through the course and can navigate to available lessons

## Acceptance Criteria

- [x] CurriculumOverview.razor component created in Pages/ folder or Lessons route
- [x] Component accessible via route `/lessons` (replaces placeholder)
- [x] Component displays all lessons from LessonData in sequential order (OrderIndex)
- [x] Component receives ProgressData via CascadingParameter
- [x] Component shows completed lessons with checkmark icon (green)
- [x] Component shows current lesson with play/highlight icon (gold)
- [x] Component shows locked lessons with lock icon (grayed out)
- [x] Component displays lesson number and title for each lesson
- [x] Component uses MudCard components for each lesson
- [x] Completed and current lessons are clickable and navigate to LessonDetail
- [x] Locked lessons are not clickable and show "Complete previous lesson" message
- [x] Component styled with mystical dark theme (purple/gold colors)
- [x] Build succeeds with 0 errors and 0 warnings
- [ ] Visual verification: Component renders with proper status indicators (User to verify)

## Implementation Tasks

### Task 1: Update/Replace Lessons.razor with CurriculumOverview
- [x] Navigate to `Pages/Lessons.razor` (existing placeholder)
- [x] Keep the `@page "/lessons"` route directive
- [x] Update component to display curriculum overview instead of placeholder
- [x] Add `@using SilverTongue.Models` and `@using SilverTongue.Data`

### Task 2: Load Lessons and Progress Data
- [x] Add `[CascadingParameter]` to receive ProgressData:
  ```csharp
  [CascadingParameter]
  public ProgressData Progress { get; set; } = new();
  ```
- [x] Add private field: `private List<Lesson> _lessons = new();`
- [x] Override `OnInitialized()` method
- [x] In `OnInitialized()`, call `LessonData.GetAllLessons()` to load lessons
- [x] Store result in `_lessons` field (already ordered by OrderIndex)

### Task 3: Implement Page Title
- [x] Use `MudContainer MaxWidth="MaxWidth.Large"` as root wrapper
- [x] Display page title "Curriculum Overview" using `MudText Typo="Typo.h3"`
- [x] Apply gold color: `Style="color: var(--gold-500);"`
- [x] Add spacing class: `Class="mb-4"`

### Task 4: Implement Lesson Status Logic
- [x] For each lesson, determine its status:
  ```csharp
  bool isCompleted = Progress.CompletedLessons.Contains(lesson.Id);
  bool isCurrent = Progress.CurrentLesson == lesson.Id;
  bool isLocked = lesson.Id > Progress.CurrentLesson;
  ```
- [x] Use these booleans for conditional rendering of icons and actions

### Task 5: Create Lesson Cards with MudCard
- [x] Use `@foreach (var lesson in _lessons)` to iterate through lessons
- [x] For each lesson, render a `MudCard` component
- [x] Apply dark theme styling to MudCard:
  ```razor
  Style="background: rgba(45, 33, 64, 0.8);
         color: var(--text-on-dark);
         border: 1px solid rgba(236, 201, 75, 0.2);"
  ```
- [x] Add spacing class: `Class="mb-4"`

### Task 6: Implement Lesson Card Header with Status Icons
- [x] Use `MudCardHeader` with `CardHeaderContent`
- [x] Display lesson number and title
- [x] Add status icon based on lesson state:
  - **Completed:** `@Icons.Material.Filled.CheckCircle` with `Color="Color.Success"` (green)
  - **Current:** `@Icons.Material.Filled.PlayArrow` with gold color `Style="color: var(--gold-500);"`
  - **Locked:** `@Icons.Material.Filled.Lock` with gray color
- [x] Use flexbox layout for icon and title alignment:
  ```html
  <div style="display: flex; align-items: center; gap: 8px;">
  ```

### Task 7: Implement Card Actions/Navigation
- [x] Use `MudCardActions` component
- [x] For completed and current lessons (not locked):
  - Add `MudButton` with `Href="@($"/lessons/{lesson.Id}")"`
  - Set button text: "View Lesson" or "Continue Lesson"
  - Use `Color="Color.Primary"` for styling
- [x] For locked lessons:
  - Display message: "Complete previous lesson to unlock"
  - Use `MudText Typo="Typo.body2"` with secondary text color

### Task 8: Apply Visual Differentiation
- [x] Add CSS class or inline style to highlight current lesson
- [x] Consider adding subtle glow effect to current lesson card
- [x] Ensure locked lessons appear visually muted/grayed
- [x] Apply hover effects to unlocked lesson cards

### Task 9: Create Component CSS (Optional Enhancements)
- [x] Create file: `Pages/Lessons.razor.css` (if custom styles needed)
- [x] Add hover effects for unlocked lesson cards
- [x] Add transition animations for smooth interactions
- [x] Ensure icons have proper spacing and alignment

### Task 10: Build and Visual Verification
- [x] Run `dotnet build` - verify 0 errors, 0 warnings
- [ ] Launch application with `dotnet run` (User to verify)
- [ ] Navigate to `/lessons` to view curriculum overview (User to verify)
- [ ] Verify all 3 lessons display in correct order (User to verify)
- [ ] Verify status icons display correctly (based on current ProgressData state) (User to verify)
- [ ] Click on unlocked lesson - verify navigation to LessonDetail (User to verify)
- [ ] Verify locked lessons cannot be clicked (User to verify)
- [ ] Verify mystical dark theme applied (purple cards, gold text) (User to verify)
- [ ] Test responsive layout on different screen sizes (User to verify)

## Files to Modify/Create

1. **Pages/Lessons.razor** (modify existing placeholder)
   - Route: `/lessons`
   - Displays curriculum overview with all lessons
   - Shows lesson status indicators
   - Provides navigation to LessonDetail
   - Uses MudCard components
   - Applies mystical dark theme

2. **Pages/Lessons.razor.css** (optional)
   - Component-specific styles
   - Hover effects for cards
   - Visual differentiation for lesson states

## Definition of Done

- [x] Story file created with comprehensive specifications
- [ ] Lessons.razor updated with curriculum overview (replaces placeholder)
- [ ] Component loads all lessons from LessonData in sequential order
- [ ] Component receives ProgressData via CascadingParameter
- [ ] Completed lessons display with green checkmark icon
- [ ] Current lesson displays with gold play icon
- [ ] Locked lessons display with gray lock icon
- [ ] Lesson cards display lesson number and title
- [ ] MudCard components used for each lesson
- [ ] Unlocked lessons clickable and navigate to LessonDetail
- [ ] Locked lessons not clickable with helper message
- [ ] Mystical dark theme applied (purple/gold colors)
- [ ] Build succeeds with 0 errors and 0 warnings
- [ ] Visual verification complete: All status indicators work correctly
- [ ] All acceptance criteria met
- [ ] Story status updated to "review" in sprint-status.yaml

## Dev Notes - Context from Previous Stories

### ProgressData Model (from Story 1.9)

**File Location:** `SilverTongue/Models/ProgressData.cs`

**ProgressData Structure:**
```csharp
public class ProgressData
{
    public int Version { get; set; } = 1;
    public int CurrentLesson { get; set; }                    // ID of current lesson (int)
    public List<int> CompletedLessons { get; set; } = new();  // List of completed lesson IDs
    public Dictionary<int, QuizResult> QuizResults { get; set; } = new();
    public Dictionary<string, Assessment> Assessments { get; set; } = new();
    public bool Fluent { get; set; }
    public DateTime LastUpdated { get; set; }
}
```

**Receiving ProgressData via Cascading Parameter:**

```csharp
[CascadingParameter]
public ProgressData Progress { get; set; } = new();
```

**ProgressData is provided from App.razor:**
- Outer `CascadingValue` provides ProgressData (read-only access)
- Inner `CascadingValue` provides EventCallback for updates (write access)

**Determining Lesson Status:**

```csharp
// For a given lesson:
int lessonId = lesson.Id;

// Is it completed?
bool isCompleted = Progress.CompletedLessons.Contains(lessonId);

// Is it the current lesson?
bool isCurrent = Progress.CurrentLesson == lessonId;

// Is it locked?
bool isLocked = lessonId > Progress.CurrentLesson;
```

**Logic:**
- Lessons with ID <= CurrentLesson are unlocked (accessible)
- Lessons with ID > CurrentLesson are locked (not accessible)
- CurrentLesson is the lesson user is currently on
- CompletedLessons contains IDs of fully completed lessons

### LessonData Service (from Story 1.4)

**File Location:** `SilverTongue/Data/LessonData.cs`

**Method to Get All Lessons:**
```csharp
public static List<Lesson> GetAllLessons()
{
    return _lessons.Values.OrderBy(l => l.OrderIndex).ToList();
}
```

**Returns:** List of Lesson objects already ordered by OrderIndex property (sequential).

**Current Lessons:**
- Lesson 1: "Introduction to the Premortal Tongue" (OrderIndex: 1)
- Lesson 2: "Basic Sentence Construction" (OrderIndex: 2)
- Lesson 3: "Verb Conjugations and Tenses" (OrderIndex: 3)

**Lesson Model Properties:**
```csharp
public class Lesson
{
    public int Id { get; set; }                          // Unique lesson ID
    public string Title { get; set; } = string.Empty;    // Lesson title
    public string Content { get; set; } = string.Empty;
    public List<string> VocabularyWords { get; set; } = new();
    public List<string> GrammarRules { get; set; } = new();
    public string? CulturalContext { get; set; }
    public bool IsLocked { get; set; }                   // For unlocking logic
    public int OrderIndex { get; set; }                  // Curriculum sequence
    public bool RequiredForCompletion { get; set; }
}
```

### Dark Theme Patterns (from Story 3.1)

**Successful Inline Style Patterns:**

```razor
<!-- Gold heading -->
<MudText Typo="Typo.h3" Class="mb-4" Style="color: var(--gold-500);">
    Page Title
</MudText>

<!-- Dark purple card with gold border -->
<MudCard Class="mb-4"
         Style="background: rgba(45, 33, 64, 0.8);
                color: var(--text-on-dark);
                border: 1px solid rgba(236, 201, 75, 0.2);">
    <!-- Card content -->
</MudCard>
```

**Colors Used:**
- **Gold headings:** `var(--gold-500)` = `#ECC94B`
- **Gold accent (lighter):** `var(--gold-300)` = `#F6E05E`
- **Dark purple background:** `rgba(45, 33, 64, 0.8)` (80% opacity)
- **Text on dark:** `var(--text-on-dark)` = `#EDF2F7`
- **Gold border:** `rgba(236, 201, 75, 0.2)` (20% opacity for subtle effect)

**Hover Effects (from LessonDetail.razor.css):**

```css
::deep .mud-paper:hover {
    background: rgba(45, 33, 64, 0.8);
    border-color: rgba(236, 201, 75, 0.4);
    box-shadow: var(--shadow-glow-purple);
    transition: all var(--transition-normal) var(--ease-smooth);
}
```

### MudBlazor Component Patterns

**MudCard Structure:**

```razor
<MudCard Class="mb-4" Style="background: rgba(45, 33, 64, 0.8); border: 1px solid rgba(236, 201, 75, 0.2);">
    <MudCardHeader>
        <CardHeaderContent>
            <div style="display: flex; align-items: center; gap: 8px;">
                <MudIcon Icon="@Icons.Material.Filled.CheckCircle" Color="Color.Success" />
                <MudText Typo="Typo.h6" Style="color: var(--text-on-dark);">
                    Lesson Title
                </MudText>
            </div>
        </CardHeaderContent>
    </MudCardHeader>
    <MudCardActions>
        <MudButton Href="/lessons/1" Color="Color.Primary">
            View Lesson
        </MudButton>
    </MudCardActions>
</MudCard>
```

**Material Icons for Status:**
- **Completed:** `@Icons.Material.Filled.CheckCircle` with `Color="Color.Success"` (green checkmark)
- **Current:** `@Icons.Material.Filled.PlayArrow` with gold color
- **Locked:** `@Icons.Material.Filled.Lock` with default/gray color

**Navigation with MudButton:**

```razor
<MudButton Href="@($"/lessons/{lesson.Id}")"
           Color="Color.Primary"
           Variant="Variant.Filled">
    View Lesson
</MudButton>
```

**Route pattern for lessons:** `/lessons/{id}` where `{id}` is the lesson ID (from LessonDetail.razor).

### Critical MudBlazor Learning

**From Story 2.5 and 3.1:** If you use `MudList`, you MUST add `T="string"` type parameter:

```razor
<!-- This FAILS: -->
<MudList>
    <MudListItem>Item</MudListItem>
</MudList>

<!-- This SUCCEEDS: -->
<MudList T="string">
    <MudListItem T="string">Item</MudListItem>
</MudList>
```

**For Story 3.2:** Use `MudCard` instead of `MudList` for better visual hierarchy and card-based layout. No type parameter needed for MudCard.

## Architecture Compliance

**Blazor WebAssembly Requirements:**
- Component-based architecture (.razor files)
- Client-side routing with @page directive
- Cascading parameters for cross-component state
- OnInitialized lifecycle method for data loading

**Data Access Pattern:**
- Use static LessonData service for lesson retrieval
- Use cascading ProgressData for user progress state
- All data in memory - no database calls

**Component Placement:**
- Page components go in `Pages/` folder
- Story 3.2 modifies existing page: `Pages/Lessons.razor`

**Performance Considerations:**
- Lesson transitions should be instant (<200ms per NFR-P4)
- Use Blazor SPA routing (no page reload)
- Minimal re-renders with efficient conditional logic

## Testing Requirements

**Manual Testing (for Story 3.2):**
1. Navigate to `/lessons` - verify curriculum overview displays
2. Verify all 3 lessons display in sequential order (1, 2, 3)
3. Verify lesson status icons based on ProgressData state:
   - If CurrentLesson = 1, CompletedLessons = []: Lesson 1 has play icon, Lessons 2-3 locked
   - If CurrentLesson = 2, CompletedLessons = [1]: Lesson 1 has checkmark, Lesson 2 has play icon, Lesson 3 locked
4. Click on unlocked lesson - verify navigation to LessonDetail
5. Verify locked lessons are not clickable
6. Verify mystical dark theme (purple cards, gold text, borders)
7. Verify responsive layout on mobile, tablet, desktop
8. Verify hover effects on unlocked lesson cards

**Build Validation:**
- Run `dotnet build` - must succeed with 0 errors and 0 warnings

## Implementation Strategy

1. **Start with existing Lessons.razor placeholder** - modify in place
2. **Load data first** - Get lessons and wire up ProgressData
3. **Build card structure** - Create basic MudCard loop
4. **Add status logic** - Implement completed/current/locked detection
5. **Add icons** - Apply Material Icons based on status
6. **Add navigation** - Wire up buttons to LessonDetail route
7. **Apply styling** - Dark theme colors, borders, hover effects
8. **Test thoroughly** - Verify all status combinations work

**Development Order:**
1. Component structure and routing (keep existing route)
2. Data loading (lessons and progress)
3. Page title
4. Lesson status logic (isCompleted, isCurrent, isLocked)
5. MudCard loop structure
6. Card header with icons
7. Card actions with navigation buttons
8. Dark theme styling (inline and CSS)
9. Visual verification and polish

## Known Considerations

1. **Progress State:** Story 3.2 displays progress but does not modify it. Progress updates will come in later stories.

2. **Lesson Unlocking:** Story 3.2 shows locked lessons but does not enforce unlocking. Story 3.3 will add enforcement to prevent direct URL navigation to locked lessons.

3. **Default Progress State:** If ProgressData is not initialized (CurrentLesson = 0, CompletedLessons empty), all lessons will appear locked. Consider defaulting CurrentLesson = 1 for new users.

4. **Card Clickability:** For locked lessons, the entire card should appear muted/grayed and not be clickable. Use conditional rendering for MudButton.

5. **Visual Hierarchy:** Current lesson should be visually distinct from completed lessons. Consider adding subtle glow or highlight effect.

## Dependencies

**Depends On:**
- Story 1.4: Create Core Data Models (Lesson model, LessonData service)
- Story 1.9: Implement Cascading Parameters (ProgressData)
- Story 2.1-2.5: Epic 2 Design System (MudBlazor, colors, typography, tokens)
- Story 3.1: Create Lesson Display Component (LessonDetail route target)

**Blocks:**
- Story 3.3: Implement Sequential Lesson Unlocking Logic (will enhance CurriculumOverview)
- Story 3.5: Implement Lesson Navigation Controls (may add to CurriculumOverview)
- Story 3.6: Create Progress Visualization Component (may integrate with CurriculumOverview)

## Resources

- [MudBlazor Card Documentation](https://mudblazor.com/components/card)
- [MudBlazor Icons Documentation](https://mudblazor.com/features/icons)
- [MudBlazor Button Documentation](https://mudblazor.com/components/button)
- [Blazor Cascading Parameters Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/cascading-values-and-parameters)

---

**Created by:** BMad Method - bmad-create-story workflow
**Implementation workflow:** bmad-dev-story
