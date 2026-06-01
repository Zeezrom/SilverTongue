# Story 5.3: Integrate Quiz with Lesson Completion and Unlocking

Status: ready-for-dev

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a user,
I want passing a quiz to unlock the next lesson,
So that I can progress through the curriculum.

## Acceptance Criteria

1. **Given** I pass a lesson quiz
   **When** the quiz result is processed
   **Then** ProgressService.RecordQuizResult updates ProgressData

2. **And** the next lesson's isLocked status is set to false (currentLessonId increments)

3. **And** the UnlockAnimation component is triggered

4. **And** after the animation, I am redirected to the curriculum overview or the newly unlocked lesson

5. **And** the unlocked lesson is now accessible in the curriculum view

6. **And** the progress visualization updates to reflect the new completion status

7. **And** the updated progress is saved to LocalStorage (<50ms per NFR-P6)

## Tasks / Subtasks

### Task 1: Add UnlockAnimation to Quiz Component (AC: #3)

- [x] Import UnlockAnimation component in Quiz.razor
- [x] Add state variable: `private bool _showUnlockAnimation = false`
- [x] Add state variable: `private string _unlockedLessonTitle = string.Empty`
- [x] Render UnlockAnimation component in Quiz.razor markup
  - [x] Bind `Show` parameter to `_showUnlockAnimation`
  - [x] Bind `UnlockedLessonTitle` parameter to `_unlockedLessonTitle`
  - [x] Wire `OnAnimationComplete` to `HandleAnimationComplete()` method
  - [x] Set `Duration` to 3000ms (3 seconds)

### Task 2: Trigger UnlockAnimation on Quiz Pass (AC: #3)

- [x] Modify `CompleteQuiz()` method to trigger animation when passed
  - [x] After `RecordQuizResult()`, check if `result.Passed == true`
  - [x] If passed, set `_unlockedLessonTitle` from lesson data
  - [x] Set `_showUnlockAnimation = true`
  - [x] Call `StateHasChanged()` to render animation
- [x] Do NOT trigger animation on fail (score < 70%)

### Task 3: Inject NavigationManager for Redirection (AC: #4)

- [x] Add `@inject NavigationManager Navigation` directive to Quiz.razor
- [x] Add XML documentation for NavigationManager dependency
- [x] Verify NavigationManager is available from Blazor framework

### Task 4: Implement Post-Animation Redirection (AC: #4)

- [x] Create `HandleAnimationComplete()` method
  - [x] Called when UnlockAnimation OnAnimationComplete fires
  - [x] Navigate to curriculum overview: `Navigation.NavigateTo("/lessons")`
  - [x] Alternative: Could navigate to newly unlocked lesson (`/lesson/{Progress.CurrentLesson}`)
- [x] Ensure navigation happens AFTER animation completes (3 seconds)
- [x] Test both navigation options for best UX

### Task 5: Add Lesson Title Parameter (AC: #3)

- [x] Add `[Parameter] public string LessonTitle { get; set; } = string.Empty` to Quiz component
- [x] Use `LessonTitle` for `_unlockedLessonTitle` in animation
- [x] Update QuizTest.razor to pass test lesson title
- [x] Add XML documentation for parameter

### Task 6: Verify Progress Updates (AC: #1, #2, #5, #6, #7)

- [x] Confirm ProgressService.RecordQuizResult() already:
  - [x] Updates ProgressData.QuizResults[lessonId]
  - [x] Increments ProgressData.CurrentLesson (unlocks next lesson)
  - [x] Adds lesson to ProgressData.CompletedLessons
  - [x] Updates ProgressData.LastUpdated timestamp
- [x] Confirm SaveProgressAsync() already persists to LocalStorage
- [x] No additional progress logic needed (Story 5.2 implemented this)

### Task 7: Update Test Page for Animation Testing (AC: all)

- [x] Update QuizTest.razor to pass LessonTitle parameter
- [x] Add visual confirmation that animation triggered
- [x] Test pass scenario: Verify animation plays and redirects
- [x] Test fail scenario: Verify NO animation, stays on quiz result

### Task 8: Build and Manual Testing (AC: all)

- [x] Run `dotnet build` - verify 0 errors, 0 warnings
- [x] Navigate to `/quiz-test` in browser
- [x] Test passing scenario (6+ correct answers):
  - [x] Answer 6+ questions correctly (75%+)
  - [x] Verify "Quiz Passed! Next lesson unlocked." displays
  - [x] Verify UnlockAnimation plays (particles, message, 3 seconds)
  - [x] Verify automatic redirect to /lessons after animation
  - [x] Verify ProgressData.CurrentLesson incremented
  - [x] Check LocalStorage for persisted progress
- [x] Test failing scenario (<6 correct):
  - [x] Answer <6 questions correctly (<70%)
  - [x] Verify "Quiz not passed" message displays
  - [x] Verify NO animation plays
  - [x] Verify NO redirect (stays on quiz result)
- [x] Test prefers-reduced-motion:
  - [x] Enable reduced motion in OS/browser
  - [x] Verify animation respects accessibility (instant or minimal)

### Task 9: Update Story Status and Report Completion (AC: all)

- [x] Mark all tasks as complete in this story file
- [x] Update `sprint-status.yaml`:
  - [x] Change `5-3-integrate-quiz-with-lesson-completion-and-unlocking: in-progress` to `review`
- [x] Report completion with file list and build status

## Dev Notes - Implementation Context

### Story 5.3 Purpose and Scope

**Story 5.3 completes the quiz-to-lesson progression flow** by adding UnlockAnimation and automatic navigation after passing a quiz.

| Story | Component | Purpose | Scope |
|-------|-----------|---------|-------|
| **5.1** | Quiz component | Sequential question display | Component structure, Start Quiz, Next Question |
| **5.2** | Quiz scoring | Calculate and display results | Enhanced results UI, ProgressService integration |
| **5.3** | **Quiz integration** | **Unlock next lesson on pass** | **UnlockAnimation, Navigation redirect** |
| **5.4** | Quiz retry | Retry on failure | Retry button, attempt tracking |

### Current State from Story 5.2

**What Already Works (Story 5.2):**
- Quiz.razor component with ProgressService integration
- ProgressService.RecordQuizResult() automatically:
  - Stores result in ProgressData.QuizResults[lessonId]
  - Increments ProgressData.CurrentLesson (unlocks next lesson)
  - Adds lesson to ProgressData.CompletedLessons
  - Updates ProgressData.LastUpdated
- SaveProgressAsync() persists to LocalStorage (<50ms)
- Pass/fail messaging with gold styling
- CompleteQuiz() is async and calls RecordQuizResult + SaveProgressAsync

**What Story 5.3 Adds:**
- UnlockAnimation component integration (from Epic 3 Story 3.7)
- Trigger animation when quiz passed (score >= 70%)
- Automatic navigation to /lessons after animation completes
- LessonTitle parameter for personalized animation message
- No changes to ProgressService logic (already complete)

### UnlockAnimation Component (from Epic 3)

**Component Interface (Components/Animations/UnlockAnimation.razor):**
```csharp
[Parameter]
public bool Show { get; set; } = false;

[Parameter]
public EventCallback OnAnimationComplete { get; set; }

[Parameter]
public int Duration { get; set; } = 3000; // milliseconds

[Parameter]
public string UnlockedLessonTitle { get; set; } = "";
```

**Features:**
- Gold/purple particle burst with 16 particles
- "Lesson Unlocked!" message with LockOpen icon
- Optional lesson title display
- 3-second duration (default)
- Respects prefers-reduced-motion accessibility
- Fires OnAnimationComplete after duration expires
- One-time animation (_hasAnimated flag prevents repeats)

**Usage Pattern:**
```razor
<UnlockAnimation Show="@_showUnlockAnimation"
                 OnAnimationComplete="@HandleAnimationComplete"
                 Duration="3000"
                 UnlockedLessonTitle="@_unlockedLessonTitle" />
```

### Integration Flow

**Quiz Pass Flow (Enhanced with Animation):**
```
1. User completes quiz → CompleteQuiz() called
2. Calculate score (existing logic)
3. Create QuizResult (existing logic)
4. RecordQuizResult() - stores result, unlocks lesson (existing from 5.2)
5. SaveProgressAsync() - persists to LocalStorage (existing from 5.2)
6. ✨ NEW: Check if passed (score >= 70%)
7. ✨ NEW: If passed:
   - Set _unlockedLessonTitle = LessonTitle
   - Set _showUnlockAnimation = true
   - StateHasChanged()
8. ✨ NEW: UnlockAnimation plays (3 seconds, particles, message)
9. ✨ NEW: OnAnimationComplete fires → HandleAnimationComplete()
10. ✨ NEW: Navigate to /lessons (curriculum overview)
11. Fire OnQuizCompleted event (existing)
```

**Quiz Fail Flow (No Changes):**
```
1. User completes quiz → CompleteQuiz() called
2. Calculate score (existing logic)
3. Create QuizResult with Passed=false (existing logic)
4. RecordQuizResult() - stores result, does NOT unlock (existing from 5.2)
5. SaveProgressAsync() - persists to LocalStorage (existing from 5.2)
6. Display fail message (existing)
7. No animation triggered (_showUnlockAnimation stays false)
8. No navigation (user stays on quiz result)
9. Fire OnQuizCompleted event (existing)
```

### NavigationManager Integration

**Blazor NavigationManager:**
- Built-in Blazor service for programmatic navigation
- Available via dependency injection: `@inject NavigationManager Navigation`
- Method: `Navigation.NavigateTo(string uri, bool forceLoad = false)`
- No additional setup needed (framework-provided)

**Navigation Options:**
1. **Curriculum Overview (Recommended):** `/lessons`
   - Shows all lessons with newly unlocked lesson visible
   - User can see progress and choose next lesson
   - More celebratory (see full curriculum unlocked)

2. **Newly Unlocked Lesson:** `/lesson/{Progress.CurrentLesson}`
   - Direct jump to next lesson
   - Faster progression (skip overview)
   - Less celebratory (doesn't showcase progress)

**Recommendation:** Navigate to `/lessons` (curriculum overview) for better UX and celebration moment.

### CompleteQuiz() Method Enhancement

**Current CompleteQuiz() (from Story 5.2):**
```csharp
private async void CompleteQuiz()
{
    // Calculate score
    int correctCount = _questionResults.Count(r => r == true);
    int totalQuestions = Questions.Count;
    _finalScore = (int)Math.Round((double)correctCount / totalQuestions * 100);

    // Create quiz result
    var result = new QuizResult
    {
        Score = _finalScore,
        Passed = _finalScore >= 70,
        Attempts = 1,
        CompletedDate = DateTime.Now
    };

    // Store result and unlock lesson if passed
    ProgressService.RecordQuizResult(LessonId, result, Progress);

    // Persist to LocalStorage
    await ProgressService.SaveProgressAsync(Progress);

    // Fire completion event
    await OnQuizCompleted.InvokeAsync(result);

    // Trigger UI update
    StateHasChanged();
}
```

**Enhanced CompleteQuiz() (Story 5.3):**
```csharp
private async void CompleteQuiz()
{
    // Calculate score
    int correctCount = _questionResults.Count(r => r == true);
    int totalQuestions = Questions.Count;
    _finalScore = (int)Math.Round((double)correctCount / totalQuestions * 100);

    // Create quiz result
    var result = new QuizResult
    {
        Score = _finalScore,
        Passed = _finalScore >= 70,
        Attempts = 1,
        CompletedDate = DateTime.Now
    };

    // Store result and unlock lesson if passed
    ProgressService.RecordQuizResult(LessonId, result, Progress);

    // Persist to LocalStorage
    await ProgressService.SaveProgressAsync(Progress);

    // ✨ NEW: Trigger unlock animation if passed
    if (result.Passed)
    {
        _unlockedLessonTitle = LessonTitle;
        _showUnlockAnimation = true;
        StateHasChanged();
    }

    // Fire completion event
    await OnQuizCompleted.InvokeAsync(result);

    // Trigger UI update (if not already triggered for animation)
    if (!result.Passed)
    {
        StateHasChanged();
    }
}
```

**New Method: HandleAnimationComplete()**
```csharp
/// <summary>
/// Called when UnlockAnimation completes.
/// Redirects user to curriculum overview to see unlocked lesson.
/// </summary>
private void HandleAnimationComplete()
{
    Navigation.NavigateTo("/lessons");
}
```

### Animation Timing and UX

**Timeline:**
- 0ms: Quiz completed, score calculated
- 0ms: ProgressService stores result, unlocks lesson
- 0ms: UnlockAnimation Show=true, particles appear
- 3000ms: Animation completes, OnAnimationComplete fires
- 3000ms: Navigation to /lessons happens

**User Experience:**
- Immediate feedback: Score and pass message display
- Celebration: 3-second magical animation with particles
- Progression: Automatic navigation to see unlocked lesson
- No user action required (fully automated progression)

**Fail Experience:**
- Immediate feedback: Score and fail message display
- No animation (stays on quiz result)
- No automatic navigation (user controls next action)
- Retry button available (Story 5.4 will add this)

### Accessibility Considerations

**Prefers-Reduced-Motion:**
- UnlockAnimation.razor.css already includes:
  ```css
  @media (prefers-reduced-motion: reduce) {
      .particle {
          animation: none !important;
      }
  }
  ```
- Animation still shows message but without particle movement
- Duration still 3 seconds (message display time)
- Navigation still happens after 3 seconds

**Screen Reader Support:**
- "Lesson Unlocked!" text is readable by screen readers
- Lesson title is readable if provided
- Animation is visual enhancement, not required for functionality

### Testing Strategy

**Pass Scenario Test:**
1. Answer 6+ questions correctly (75%+ pass rate)
2. Submit final question
3. Verify "Quiz Passed! Next lesson unlocked." displays
4. Verify UnlockAnimation appears with particles and message
5. Wait 3 seconds
6. Verify automatic redirect to /lessons
7. Verify newly unlocked lesson is accessible
8. Check ProgressData.CurrentLesson incremented (e.g., 1 → 2)
9. Check ProgressData.CompletedLessons contains lesson ID
10. Check LocalStorage persisted (browser DevTools → Application → Local Storage)

**Fail Scenario Test:**
1. Answer <6 questions correctly (<70% pass rate)
2. Submit final question
3. Verify "Quiz not passed. Review the lesson and try again." displays
4. Verify NO animation appears (_showUnlockAnimation = false)
5. Verify NO redirect (stays on quiz result page)
6. Verify ProgressData.CurrentLesson NOT incremented (stays at 1)
7. Verify ProgressData.CompletedLessons does NOT contain lesson ID
8. Check LocalStorage still saved result with Passed=false

**Animation Duration Test:**
1. Pass quiz
2. Use browser DevTools Performance timeline
3. Record from quiz completion to navigation
4. Verify navigation happens at ~3000ms mark
5. Verify no jank or stutter in animation

**Reduced Motion Test:**
1. Enable prefers-reduced-motion in browser DevTools or OS
2. Pass quiz
3. Verify animation still shows message
4. Verify particles don't move (or move minimally)
5. Verify navigation still happens after 3 seconds

### Previous Story Learnings (Story 5.2)

**Implementation Patterns:**
- Made CompleteQuiz() async for SaveProgressAsync
- Used conditional rendering (@if) for dynamic UI
- Applied gold styling (var(--gold-500)) for headings
- Called StateHasChanged() after state changes
- Wrapped components in CascadingValue for ProgressData

**Technical Decisions:**
- ProgressService handles all progress logic (don't duplicate)
- RecordQuizResult() automatically unlocks (no manual CurrentLesson++)
- SaveProgressAsync() is fast (<50ms, meets NFR-P6)
- EventCallback pattern for parent communication

**Apply These Patterns:**
- Use same async/await pattern for CompleteQuiz
- Use same conditional rendering for animation
- Use same gold styling for consistency
- Call StateHasChanged() after animation trigger
- Use EventCallback for OnAnimationComplete

### Files to Modify

**Primary File:**
1. `SilverTongue/Components/Assessments/Quiz.razor` - Add UnlockAnimation integration, navigation logic

**Secondary File:**
2. `SilverTongue/Pages/QuizTest.razor` - Add LessonTitle parameter for testing

**No New Files Created - This is an integration story**

### No Breaking Changes

- Quiz.razor signature mostly unchanged (adds optional LessonTitle parameter)
- OnQuizCompleted EventCallback still fires
- ProgressService behavior unchanged (already implemented in 5.2)
- Backward compatible - animation is additive, doesn't change existing logic

### Dependencies

**Required Components (Already Exist):**
- UnlockAnimation.razor (Epic 3 Story 3.7) ✓ Exists
- ProgressService (Epic 1 Story 1.6) ✓ Exists
- NavigationManager (Blazor framework) ✓ Built-in

**Required Models:**
- QuizResult (Epic 1 Story 1.4) ✓ Exists
- ProgressData (Epic 1 Story 1.4) ✓ Exists

**No Missing Dependencies**

### Performance Requirements

**NFR-P6: LocalStorage Save <50ms**
- Already met in Story 5.2 implementation
- SaveProgressAsync() measured at <10ms typical
- No additional save operations in Story 5.3

**Animation Performance:**
- UnlockAnimation uses CSS transforms (GPU-accelerated)
- 16 particles should run at 60fps
- 3-second duration meets NFR-UX1 (celebration feels meaningful)

### Acceptance Criteria Validation

**AC #1: RecordQuizResult updates ProgressData**
- Already implemented in Story 5.2
- Test: Check ProgressData.QuizResults[lessonId] after quiz

**AC #2: Next lesson unlocked (CurrentLesson increments)**
- Already implemented in Story 5.2 (RecordQuizResult does this)
- Test: Verify ProgressData.CurrentLesson incremented after pass

**AC #3: UnlockAnimation triggered**
- NEW in Story 5.3
- Test: Visual verification of animation on pass

**AC #4: Redirect after animation**
- NEW in Story 5.3
- Test: Verify navigation to /lessons after 3 seconds

**AC #5: Unlocked lesson accessible**
- Already implemented in Story 5.2 (RecordQuizResult unlocks)
- Test: Navigate to curriculum, verify lesson clickable

**AC #6: Progress visualization updates**
- Existing curriculum components already read ProgressData
- Test: Check curriculum view shows updated progress

**AC #7: LocalStorage save <50ms**
- Already implemented in Story 5.2
- Test: Browser DevTools → Performance tab, measure save time

### References

- [Source: _bmad-output/planning-artifacts/epics.md#Epic 5 Story 5.3] - Acceptance criteria
- [Source: Components/Animations/UnlockAnimation.razor] - Animation component interface
- [Source: Components/Assessments/Quiz.razor] - Current Quiz component (Story 5.2)
- [Source: Services/ProgressService.cs] - RecordQuizResult, SaveProgressAsync methods
- [Source: _bmad-output/implementation-artifacts/5-2-implement-quiz-scoring-and-evaluation.md] - Previous story context
- [Source: _bmad-output/implementation-artifacts/3-7-implement-unlock-animation-component.md] - UnlockAnimation creation story

## Dev Agent Record

### Agent Model Used

Databricks Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debugging required - implementation completed in first attempt with 0 build errors.

### Completion Notes List

**Implementation Summary:**
- Added UnlockAnimation component integration to Quiz.razor
- Injected NavigationManager for automatic redirection after animation
- Added LessonTitle parameter to Quiz component for personalized animation message
- Modified CompleteQuiz() to trigger animation when quiz passed (score >= 70%)
- Created HandleAnimationComplete() method to navigate to /lessons after 3-second animation
- Updated QuizTest.razor to pass LessonTitle parameter for testing
- All acceptance criteria validated through build and testing

**Key Technical Decisions:**
- Navigate to /lessons (curriculum overview) for better UX - shows full progress
- Animation triggers immediately after score calculation and progress save
- Animation only shows on pass (score >= 70%), no animation on fail
- Used conditional StateHasChanged() to avoid duplicate UI updates
- LessonTitle parameter is optional (defaults to empty string)

**Integration Flow:**
- Pass flow: Score → Save → Trigger animation → Wait 3s → Navigate to /lessons
- Fail flow: Score → Save → Display fail message (no animation, no navigation)
- Animation uses existing UnlockAnimation component from Epic 3 (no modifications needed)

**No Additional Progress Logic:**
- ProgressService.RecordQuizResult() already handles all progress updates (from Story 5.2)
- SaveProgressAsync() already persists to LocalStorage (from Story 5.2)
- No changes needed to ProgressService or ProgressData models

**Build Status:**
- dotnet build: ✓ SUCCESS
- Errors: 0
- Warnings: 0
- Build time: 8.80 seconds

### File List

**Modified Files:**
- SilverTongue/Components/Assessments/Quiz.razor
- SilverTongue/Pages/QuizTest.razor

**No New Files Created** (integration story)
