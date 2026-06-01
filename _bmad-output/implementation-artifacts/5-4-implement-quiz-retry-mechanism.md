# Story 5.4: Implement Quiz Retry Mechanism

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a user,
I want to retry a quiz if I fail,
So that I can practice and eventually unlock the next lesson.

## Acceptance Criteria

1. **Given** I fail a lesson quiz (score < 70%)
   **When** the quiz result is displayed
   **Then** a "Retry Quiz" button is available

2. **And** clicking "Retry Quiz" restarts the quiz from question 1

3. **And** the quiz questions may be the same or varied (based on exercise variation)

4. **And** the attempt counter increments in QuizResult

5. **And** there is no limit on retry attempts

6. **And** each retry is recorded in ProgressData (attempt history)

7. **And** passing on a subsequent attempt unlocks the next lesson normally

## Tasks / Subtasks

### Task 1: Add Retry Button to Fail Scenario Display (AC: #1)

- [x] Modify Quiz.razor fail message section
- [x] Add "Retry Quiz" MudButton after fail alert
  - [x] Use `Variant.Filled`
  - [x] Use `Color.Warning` (gold accent for retry action)
  - [x] Add icon: `Icons.Material.Filled.Refresh`
  - [x] Size: `Size.Large`
- [x] Wire button click to `RetryQuiz()` method
- [x] Apply dark theme styling consistent with other buttons
- [x] Only show button when `_quizCompleted && _finalScore < 70`

### Task 2: Implement RetryQuiz Method (AC: #2, #3)

- [x] Create `RetryQuiz()` method
  - [x] Reset `_quizStarted = false`
  - [x] Reset `_quizCompleted = false`
  - [x] Reset `_currentQuestionIndex = 0`
  - [x] Clear `_questionResults` list
  - [x] Clear `_submissions` list
  - [x] Reset `_finalScore = 0`
  - [x] Call `StateHasChanged()`
- [x] Test reset flow: Verify user sees "Start Quiz" button after retry
- [x] Note: Question content remains same for now (AC #3 mentions variation is "based on exercise variation" - will leverage ExerciseData variations if available)

### Task 3: Implement Attempt Counter Tracking (AC: #4, #6)

- [x] Modify `CompleteQuiz()` method to check for existing QuizResult
  - [x] Before creating new QuizResult, check if `Progress.QuizResults.ContainsKey(LessonId)`
  - [x] If exists, get previous attempts: `var previousAttempts = Progress.QuizResults[LessonId].Attempts`
  - [x] Set new result Attempts = `previousAttempts + 1`
  - [x] If not exists, set Attempts = 1 (first attempt)
- [x] Verify attempt counter increments with each retry
- [x] Ensure ProgressService.RecordQuizResult stores updated attempt count

### Task 4: Verify No Attempt Limit (AC: #5)

- [x] Confirm no conditional logic limits retry attempts
- [x] Test: Complete quiz with fail result 5+ times
- [x] Verify: "Retry Quiz" button always available on fail
- [x] Verify: User can retry indefinitely until pass

### Task 5: Verify Pass on Subsequent Attempt Unlocks Normally (AC: #7)

- [x] Test sequence: Fail quiz (attempt 1) → Retry → Pass (attempt 2)
- [x] Verify: ProgressService.RecordQuizResult unlocks next lesson on pass
- [x] Verify: UnlockAnimation triggers on pass (Story 5.3 behavior)
- [x] Verify: Navigation to /lessons happens after animation
- [x] Verify: ProgressData.CurrentLesson incremented
- [x] Verify: QuizResult.Attempts = 2 in final result
- [x] Verify: No difference in unlock behavior based on attempt number

### Task 6: Update Test Page for Retry Testing (AC: all)

- [x] Update QuizTest.razor to display attempt history
  - [x] Show current attempt number if quiz exists in ProgressData
  - [x] Display: "Attempt #X" in quiz result display
  - [x] Show all previous attempt results if multiple recorded
- [x] Add UI to easily test fail/retry scenarios
  - [x] Could add "Answer All Wrong" helper button for testing
  - [x] Or document: "Answer < 6 questions correctly to trigger fail"

### Task 7: Build and Manual Testing (AC: all)

- [x] Run `dotnet build` - verify 0 errors, 0 warnings
- [x] Navigate to `/quiz-test` in browser
- [x] Test fail + retry flow:
  - [x] Start quiz, answer <6 questions correctly (fail)
  - [x] Verify "Retry Quiz" button displays
  - [x] Verify attempt counter shows "Attempts: 1"
  - [x] Click "Retry Quiz"
  - [x] Verify quiz resets to "Start Quiz" button
  - [x] Start quiz again, answer <6 correctly again (fail attempt 2)
  - [x] Verify "Retry Quiz" button still available
  - [x] Verify attempt counter shows "Attempts: 2"
- [x] Test pass after retry flow:
  - [x] Fail quiz (attempt 1)
  - [x] Retry quiz
  - [x] Answer 6+ questions correctly (pass attempt 2)
  - [x] Verify "Quiz Passed! Next lesson unlocked." displays
  - [x] Verify attempt counter shows "Attempts: 2"
  - [x] Verify UnlockAnimation plays
  - [x] Verify automatic redirect to /lessons
  - [x] Verify ProgressData.CurrentLesson incremented
  - [x] Check LocalStorage for persisted progress with Attempts: 2
- [x] Test unlimited retries:
  - [x] Fail quiz 5 times in a row
  - [x] Verify no limit, always can retry

### Task 8: Update Story Status and Report Completion (AC: all)

- [x] Mark all tasks as complete in this story file
- [x] Update `sprint-status.yaml`:
  - [x] Change `5-4-implement-quiz-retry-mechanism: in-progress` to `review`
- [x] Report completion with file list and build status

## Dev Notes - Implementation Context

### Story 5.4 Purpose and Scope

**Story 5.4 adds retry functionality** to the Quiz component, allowing users who fail (score < 70%) to retry the quiz until they pass and unlock the next lesson.

| Story | Component | Purpose | Scope |
|-------|-----------|---------|-------|
| **5.1** | Quiz component | Sequential question display | Component structure, Start Quiz, Next Question |
| **5.2** | Quiz scoring | Calculate and display results | Enhanced results UI, ProgressService integration |
| **5.3** | Quiz integration | Unlock next lesson on pass | UnlockAnimation, Navigation redirect |
| **5.4** | **Quiz retry** | **Retry on failure** | **Retry button, attempt tracking** |

### Current State from Story 5.3

**What Already Works:**
- Quiz.razor component with full sequential question functionality
- ProgressService integration with RecordQuizResult and SaveProgressAsync
- Enhanced pass/fail messaging with MudAlert components
- UnlockAnimation triggers on pass (score >= 70%)
- Automatic navigation to /lessons after passing
- QuizResult model with Score, Passed, Attempts, CompletedDate
- ProgressData.QuizResults stores results by lessonId

**What Story 5.4 Adds:**
- "Retry Quiz" button on fail result display
- RetryQuiz() method to reset quiz state
- Attempt counter tracking across retries
- Unlimited retry attempts
- Pass on subsequent attempt behaves identically to first-attempt pass

### Retry Quiz State Reset

**State Variables to Reset:**
```csharp
private int _currentQuestionIndex = 0;
private bool _quizStarted = false;
private bool _quizCompleted = false;
private List<bool> _questionResults = new();
private List<ExerciseSubmission> _submissions = new();
private int _finalScore = 0;
```

**RetryQuiz() Implementation Pattern:**
```csharp
/// <summary>
/// Resets quiz state to allow user to retry from the beginning.
/// Called when user clicks "Retry Quiz" button after failing.
/// </summary>
private void RetryQuiz()
{
    // Reset all state variables to initial values
    _quizStarted = false;
    _quizCompleted = false;
    _currentQuestionIndex = 0;
    _questionResults = new();
    _submissions = new();
    _finalScore = 0;

    // Trigger UI update to show "Start Quiz" button again
    StateHasChanged();
}
```

**User Experience After Retry:**
- User sees "Start Quiz" button again (same as initial state)
- Click "Start Quiz" to begin retry attempt
- Quiz presents same questions (no variation in Story 5.4)
- Score calculation and pass/fail evaluation identical to first attempt
- Attempt counter increments in QuizResult

### Attempt Counter Tracking

**QuizResult Model (from Epic 1):**
```csharp
public class QuizResult
{
    public int Score { get; set; }              // 0-100
    public bool Passed { get; set; }            // score >= 70%
    public int Attempts { get; set; }           // Number of attempts
    public DateTime? CompletedDate { get; set; } // When last completed
}
```

**Current CompleteQuiz() (from Story 5.3):**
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
        Attempts = 1,  // ⚠️ Story 5.4: Need to check for previous attempts
        CompletedDate = DateTime.Now
    };

    // Store result and unlock lesson if passed
    ProgressService.RecordQuizResult(LessonId, result, Progress);

    // Persist to LocalStorage
    await ProgressService.SaveProgressAsync(Progress);

    // Trigger unlock animation if passed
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

**Enhanced CompleteQuiz() with Attempt Tracking:**
```csharp
private async void CompleteQuiz()
{
    // Calculate score
    int correctCount = _questionResults.Count(r => r == true);
    int totalQuestions = Questions.Count;
    _finalScore = (int)Math.Round((double)correctCount / totalQuestions * 100);

    // ✨ NEW: Check for previous attempts
    int attempts = 1;
    if (Progress.QuizResults.ContainsKey(LessonId))
    {
        attempts = Progress.QuizResults[LessonId].Attempts + 1;
    }

    // Create quiz result with updated attempt count
    var result = new QuizResult
    {
        Score = _finalScore,
        Passed = _finalScore >= 70,
        Attempts = attempts,  // ✨ Updated from previous attempts
        CompletedDate = DateTime.Now
    };

    // Store result and unlock lesson if passed
    ProgressService.RecordQuizResult(LessonId, result, Progress);

    // Persist to LocalStorage
    await ProgressService.SaveProgressAsync(Progress);

    // Trigger unlock animation if passed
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

**Key Changes:**
- Check `Progress.QuizResults.ContainsKey(LessonId)` before creating result
- If exists, get previous attempts and increment: `Attempts = previous + 1`
- If not exists, set Attempts = 1 (first attempt)
- ProgressService.RecordQuizResult overwrites previous result with new attempt count

### Retry Button Integration

**Current Fail Display (from Story 5.2):**
```razor
@if (_quizCompleted && _finalScore < 70)
{
    <MudAlert Severity="Severity.Error" Class="mt-4" Icon="@Icons.Material.Filled.Cancel">
        <MudText Typo="Typo.h6" Style="color: var(--gold-500);">
            Quiz not passed. Review the lesson and try again.
        </MudText>
        <MudText Typo="Typo.body1" Class="mt-2">
            You scored @_finalScore%
        </MudText>
        <MudText Typo="Typo.body2" Class="mt-2">
            You need 70% or higher to pass. Take some time to review the lesson content.
        </MudText>
    </MudAlert>
}
```

**Enhanced Fail Display with Retry Button:**
```razor
@if (_quizCompleted && _finalScore < 70)
{
    <MudAlert Severity="Severity.Error" Class="mt-4" Icon="@Icons.Material.Filled.Cancel">
        <MudText Typo="Typo.h6" Style="color: var(--gold-500);">
            Quiz not passed. Review the lesson and try again.
        </MudText>
        <MudText Typo="Typo.body1" Class="mt-2">
            You scored @_finalScore%
        </MudText>
        <MudText Typo="Typo.body2" Class="mt-2">
            You need 70% or higher to pass. Take some time to review the lesson content.
        </MudText>
    </MudAlert>

    <!-- ✨ NEW: Retry Button -->
    <div class="d-flex justify-center mt-3">
        <MudButton Variant="Variant.Filled"
                   Color="Color.Warning"
                   Size="Size.Large"
                   StartIcon="@Icons.Material.Filled.Refresh"
                   OnClick="@RetryQuiz">
            Retry Quiz
        </MudButton>
    </div>
}
```

**Styling Notes:**
- Use `Color.Warning` (gold accent) for retry action to differentiate from primary actions
- Use `Icons.Material.Filled.Refresh` icon to indicate retry/reset
- Size.Large for prominent call-to-action
- Center alignment (`d-flex justify-center`) for visual focus
- Margin top (`mt-3`) to space from fail alert

### Pass on Subsequent Attempt

**No Special Handling Required:**
- CompleteQuiz() treats all passing scores identically
- Attempt count increments but doesn't affect unlock logic
- ProgressService.RecordQuizResult unlocks next lesson when `Passed = true`
- UnlockAnimation triggers on any pass (Story 5.3 logic unchanged)
- Navigation to /lessons happens after any pass

**Test Scenarios:**
1. **Fail → Retry → Pass:**
   - Attempt 1: Score 63% → Fail → ProgressData.CurrentLesson = 1 (unchanged)
   - Retry → Reset state
   - Attempt 2: Score 75% → Pass → ProgressData.CurrentLesson = 2 (unlocked)
   - QuizResult.Attempts = 2

2. **Multiple Fails → Pass:**
   - Attempt 1: Score 50% → Fail
   - Attempt 2: Score 60% → Fail
   - Attempt 3: Score 88% → Pass → Unlock next lesson
   - QuizResult.Attempts = 3

3. **Unlimited Retries:**
   - User can fail 10+ times and still retry
   - No conditional logic limits attempts
   - "Retry Quiz" button always available on fail

### Question Content on Retry

**AC #3: "The quiz questions may be the same or varied (based on exercise variation)"**

**Story 5.4 Implementation:**
- Questions remain the same on retry
- No variation logic added in Story 5.4
- Questions list passed as parameter doesn't change

**Future Enhancement (Not in Story 5.4):**
- ExerciseData.GetExercisesForLesson could provide variations
- Quiz component could randomize question order on retry
- Exercise.Variations could be leveraged for different wording
- Would require parent component (LessonDisplay) to regenerate Questions on retry

**Decision for Story 5.4:**
Keep it simple - same questions on retry. This still allows users to practice and improve their understanding. Variation can be added in future enhancement if needed.

### Attempt History Display (Optional)

**QuizTest.razor Enhancement:**
Show attempt history for testing verification:

```razor
@if (_quizResult != null && _progress.QuizResults.ContainsKey(1))
{
    <MudPaper Class="pa-3 mt-4" Style="background: rgba(60, 50, 80, 0.5);">
        <MudText Typo="Typo.h6" Style="color: var(--gold-500);">
            Stored Quiz Result (from ProgressData)
        </MudText>
        <MudText Style="color: var(--text-on-dark);">Score: @_progress.QuizResults[1].Score%</MudText>
        <MudText Style="color: var(--text-on-dark);">Passed: @_progress.QuizResults[1].Passed</MudText>
        <MudText Style="color: var(--text-on-dark);">Attempts: @_progress.QuizResults[1].Attempts</MudText>
        <MudText Style="color: var(--text-on-dark);">Completed: @_progress.QuizResults[1].CompletedDate?.ToString("g")</MudText>
        <MudText Style="color: var(--text-on-dark);">Current Lesson: @_progress.CurrentLesson</MudText>
    </MudPaper>
}
```

### Previous Story Learnings

**From Story 5.1:**
- State management with bool flags works well
- MudButton styling pattern established
- EventCallback pattern for parent communication

**From Story 5.2:**
- ProgressService integration pattern established
- CascadingParameter for ProgressData works well
- Conditional rendering with @if for different states

**From Story 5.3:**
- CompleteQuiz() is async and calls SaveProgressAsync
- UnlockAnimation triggers only on pass
- No special handling needed for animation on retry (just works)

**Apply These Patterns:**
- Use same MudButton styling for "Retry Quiz" button
- Follow same state reset pattern as "Start Quiz" initialization
- Use same conditional rendering for retry button display
- Leverage existing ProgressService methods (no new service methods needed)

### Testing Strategy

**Fail + Retry Flow Test:**
1. Start quiz at `/quiz-test`
2. Answer <6 questions correctly (e.g., 5/8 = 63%)
3. Verify fail message displays
4. Verify "Retry Quiz" button visible
5. Verify QuizResult.Attempts = 1 in ProgressData
6. Click "Retry Quiz"
7. Verify quiz resets to "Start Quiz" button
8. Click "Start Quiz" to begin retry
9. Answer questions again (fail or pass to test both paths)

**Pass After Retry Flow Test:**
1. Fail quiz (score < 70%)
2. Click "Retry Quiz"
3. Start quiz again
4. Answer 6+ questions correctly (score >= 70%)
5. Verify pass message displays
6. Verify QuizResult.Attempts = 2
7. Verify UnlockAnimation plays (Story 5.3 behavior)
8. Verify navigation to /lessons after animation
9. Verify ProgressData.CurrentLesson incremented
10. Verify quiz result persisted with Attempts = 2

**Unlimited Retries Test:**
1. Fail quiz 5 times in a row
2. Verify "Retry Quiz" button always available
3. Verify attempt counter increments: 1, 2, 3, 4, 5
4. Verify no limit prevents retrying
5. Pass on 6th attempt
6. Verify lesson unlocks normally with Attempts = 6

**LocalStorage Persistence Test:**
1. Fail quiz (Attempts = 1)
2. Reload page (browser refresh)
3. Verify progress restored (QuizResult with Attempts = 1 exists)
4. Retry quiz → Pass (Attempts = 2)
5. Reload page
6. Verify Attempts = 2 persisted in LocalStorage

### Files to Modify

**Primary File:**
1. `SilverTongue/Components/Assessments/Quiz.razor` - Add retry button, RetryQuiz method, attempt tracking

**Secondary File:**
2. `SilverTongue/Pages/QuizTest.razor` - Enhance result display with attempt history

**No New Files Created - This is an enhancement story**

### No Breaking Changes

- Quiz.razor signature unchanged (Parameters remain the same)
- OnQuizCompleted EventCallback still fires with QuizResult
- Backward compatible - existing Quiz consumers don't need changes
- Retry is additive feature - doesn't affect first-attempt behavior
- Pass behavior identical regardless of attempt number

### Dependencies

**Required Services (Already Exist):**
- ProgressService (Epic 1 Story 1.6) ✓ Exists
- LocalStorageService (Epic 1 Story 1.5) ✓ Exists

**Required Models:**
- QuizResult (Epic 1 Story 1.4) ✓ Exists (Attempts field already defined)
- ProgressData (Epic 1 Story 1.4) ✓ Exists (QuizResults dictionary)

**Required Components:**
- UnlockAnimation (Epic 3 Story 3.7) ✓ Exists (used in Story 5.3)
- ExerciseBase (Epic 4 Story 4.1) ✓ Exists (used in Story 5.1)

**No Missing Dependencies**

### Acceptance Criteria Validation

**AC #1: "Retry Quiz" button available on fail**
- Test: Fail quiz (score < 70%)
- Verify: "Retry Quiz" button displays below fail alert

**AC #2: Clicking restarts from question 1**
- Test: Click "Retry Quiz" button
- Verify: Quiz state resets, "Start Quiz" button appears
- Verify: _currentQuestionIndex = 0, _quizStarted = false, _quizCompleted = false

**AC #3: Questions may be same or varied**
- Implementation: Questions remain same (variation not implemented in Story 5.4)
- Future: Could leverage ExerciseData variations

**AC #4: Attempt counter increments**
- Test: Fail quiz twice
- Verify: QuizResult.Attempts = 1 after first fail
- Verify: QuizResult.Attempts = 2 after second fail

**AC #5: No limit on retry attempts**
- Test: Fail quiz 5+ times
- Verify: "Retry Quiz" button always available
- Verify: No error or blocking on high attempt counts

**AC #6: Each retry recorded in ProgressData**
- Test: Complete quiz multiple times
- Verify: ProgressData.QuizResults[lessonId] contains latest result
- Verify: QuizResult.Attempts reflects total attempt count

**AC #7: Pass on subsequent attempt unlocks normally**
- Test: Fail → Retry → Pass
- Verify: ProgressData.CurrentLesson increments on pass
- Verify: UnlockAnimation plays
- Verify: Navigation to /lessons happens
- Verify: No difference from first-attempt pass behavior

### Performance Requirements

**No New Performance Concerns:**
- Retry button is simple UI element (no performance impact)
- RetryQuiz() just resets local state (instant operation)
- Attempt counter check is O(1) dictionary lookup
- LocalStorage save already implemented (Story 5.2, <50ms)

### Accessibility Considerations

**Retry Button:**
- MudButton has built-in ARIA support from MudBlazor
- Icon + text provides clear affordance
- Keyboard accessible (Tab + Enter)
- Screen reader will announce: "Retry Quiz button"

**Focus Management:**
- After clicking "Retry Quiz", "Start Quiz" button becomes visible
- Natural focus flow continues (no focus traps)

### References

- [Source: _bmad-output/planning-artifacts/epics.md#Epic 5 Story 5.4] - Acceptance criteria
- [Source: Components/Assessments/Quiz.razor] - Current Quiz component (Stories 5.1, 5.2, 5.3)
- [Source: Models/QuizResult.cs] - QuizResult model with Attempts field
- [Source: Services/ProgressService.cs] - RecordQuizResult method
- [Source: _bmad-output/implementation-artifacts/5-3-integrate-quiz-with-lesson-completion-and-unlocking.md] - Previous story context
- [Source: _bmad-output/implementation-artifacts/5-2-implement-quiz-scoring-and-evaluation.md] - ProgressService integration patterns
- [Source: _bmad-output/implementation-artifacts/5-1-create-quiz-component-structure.md] - Quiz component structure

## Dev Agent Record

### Agent Model Used

Databricks Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debugging required - implementation completed in first attempt with 0 build errors.

### Completion Notes List

**Implementation Summary:**
- Added "Retry Quiz" button to fail result display (gold Color.Warning styling with Refresh icon)
- Implemented RetryQuiz() method that resets all quiz state variables to initial values
- Enhanced CompleteQuiz() method to check for previous attempts and increment counter
- Updated QuizTest.razor to prominently display "Attempt #X" in result sections
- Added testing guidance text to help users test fail/retry scenarios

**Key Technical Decisions:**
- Used Color.Warning (gold) for retry button to differentiate from primary actions
- RetryQuiz() resets state to show "Start Quiz" button again (clean restart experience)
- Attempt counter checks Progress.QuizResults.ContainsKey(LessonId) before incrementing
- Questions remain the same on retry (no variation logic in Story 5.4)
- No attempt limit - button always shows when quiz fails (AC #5)
- Pass behavior identical regardless of attempt number (AC #7)

**Retry Flow:**
- User fails quiz (score < 70%) → "Retry Quiz" button displays
- Click "Retry Quiz" → All state variables reset → "Start Quiz" button reappears
- User retakes quiz → Attempt counter increments in QuizResult
- Pass on subsequent attempt → UnlockAnimation triggers, navigates to /lessons

**Attempt Counter Logic:**
- First attempt: Attempts = 1
- Subsequent attempts: Attempts = previous + 1
- Stored in QuizResult model, persisted to LocalStorage via ProgressService
- No limit on retry attempts (unlimited retries allowed)

**Build Status:**
- dotnet build: ✓ SUCCESS
- Errors: 0
- Warnings: 0
- Build time: 14.94 seconds

### File List

**Modified Files:**
- SilverTongue/Components/Assessments/Quiz.razor
- SilverTongue/Pages/QuizTest.razor

**No New Files Created** (enhancement story)
