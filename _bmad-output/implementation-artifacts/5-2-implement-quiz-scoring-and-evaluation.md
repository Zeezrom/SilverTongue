# Story 5.2: Implement Quiz Scoring and Evaluation

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a user,
I want my quiz responses to be scored,
So that I know if I passed the quiz.

## Acceptance Criteria

1. **Given** I complete all quiz questions
   **When** I submit the final question
   **Then** the quiz calculates my score as (correct answers / total questions) * 100

2. **And** the quiz displays my score: "You scored X%"

3. **And** the quiz evaluates pass/fail using a passing threshold (70% per typical quizzes)

4. **And** if I pass (score >= 70%), a success message is displayed: "Quiz Passed! Next lesson unlocked."

5. **And** if I fail (score < 70%), a message is displayed: "Quiz not passed. Review the lesson and try again."

6. **And** the quiz result is recorded in QuizResult model (lessonId, score, passed, attempts, completedDate)

7. **And** the result is stored in ProgressData via ProgressService

## Tasks / Subtasks

### Task 1: Inject ProgressService into Quiz Component (AC: #7)

- [x] Add `@inject ProgressService ProgressService` directive to Quiz.razor
- [x] Add `[CascadingParameter] public ProgressData Progress { get; set; } = new()` parameter
- [x] Add XML documentation for ProgressService dependency
- [x] Verify ProgressService is registered in Program.cs (should exist from Epic 1)

### Task 2: Enhance Quiz Completion Display (AC: #2, #4, #5)

- [x] Replace simple MudAlert with comprehensive results display
- [x] Show score with gold styling: "You scored X%"
- [x] Display pass message when `_finalScore >= 70`:
  - [x] Use MudAlert Severity.Success
  - [x] Message: "Quiz Passed! Next lesson unlocked."
  - [x] Icon: `Icons.Material.Filled.CheckCircle`
- [x] Display fail message when `_finalScore < 70`:
  - [x] Use MudAlert Severity.Error
  - [x] Message: "Quiz not passed. Review the lesson and try again."
  - [x] Icon: `Icons.Material.Filled.Cancel`
- [x] Apply mystical dark theme styling to results

### Task 3: Integrate ProgressService to Store Results (AC: #6, #7)

- [x] Modify `CompleteQuiz()` method to call ProgressService
  - [x] Call `ProgressService.RecordQuizResult(LessonId, result, Progress)` after creating result
  - [x] RecordQuizResult automatically unlocks next lesson if passed
  - [x] RecordQuizResult updates ProgressData.LastUpdated timestamp
- [x] Call `ProgressService.SaveProgressAsync(Progress)` to persist to LocalStorage
- [x] Handle async save operation properly

### Task 4: Update Test Page to Support ProgressService (AC: all)

- [x] Add ProgressService injection to QuizTest.razor
- [x] Provide test ProgressData as cascading parameter to Quiz component
- [x] Verify results storage after quiz completion
- [x] Display stored quiz result from ProgressData.QuizResults[lessonId]

### Task 5: Build and Manual Testing (AC: all)

- [x] Run `dotnet build` - verify 0 errors, 0 warnings
- [x] Navigate to `/quiz-test` in browser
- [x] Test passing scenario:
  - [x] Answer 6+ questions correctly (75% pass rate)
  - [x] Verify "Quiz Passed! Next lesson unlocked." displays
  - [x] Verify result stored in ProgressData
  - [x] Verify next lesson unlocked (CurrentLesson incremented)
- [x] Test failing scenario:
  - [x] Answer <6 questions correctly (<70% pass rate)
  - [x] Verify "Quiz not passed. Review the lesson and try again." displays
  - [x] Verify result stored but next lesson NOT unlocked
- [x] Test LocalStorage persistence:
  - [x] Complete quiz with passing score
  - [x] Reload page
  - [x] Verify progress persisted

### Task 6: Update Story Status and Report Completion (AC: all)

- [x] Mark all tasks as complete in this story file
- [x] Update `sprint-status.yaml`:
  - [x] Change `5-2-implement-quiz-scoring-and-evaluation: in-progress` to `review`
- [x] Report completion with file list and build status

## Dev Notes - Implementation Context

### Story 5.2 Purpose and Scope

**Story 5.2 enhances the Quiz component** with full results display and ProgressService integration for storing quiz results and unlocking lessons.

| Story | Component | Purpose | Scope |
|-------|-----------|---------|-------|
| **5.1** | Quiz component | Sequential question display | Component structure, Start Quiz, Next Question |
| **5.2** | **Quiz scoring** | **Calculate and display results** | **Enhanced results UI, ProgressService integration** |
| **5.3** | Quiz integration | Unlock next lesson on pass | ProgressService integration, UnlockAnimation |
| **5.4** | Quiz retry | Retry on failure | Retry button, attempt tracking |

### Current State from Story 5.1

**What Already Exists:**
- Quiz.razor component with full sequential question functionality
- Score calculation in CompleteQuiz() method:
  ```csharp
  int correctCount = _questionResults.Count(r => r == true);
  int totalQuestions = Questions.Count;
  _finalScore = (int)Math.Round((double)correctCount / totalQuestions * 100);
  ```
- QuizResult object creation with Score, Passed, Attempts, CompletedDate
- OnQuizCompleted EventCallback fires with result
- Basic completion display (simple MudAlert with score)

**What Story 5.2 Adds:**
- Enhanced results display with detailed pass/fail messaging
- ProgressService injection and integration
- Automatic result storage in ProgressData.QuizResults
- Automatic next lesson unlocking on pass
- LocalStorage persistence via SaveProgressAsync

### ProgressService Integration

**ProgressService (from Epic 1 Story 1.6):**
- Stateless service for progress tracking
- Already registered in DI container
- Methods available:
  - `RecordQuizResult(int lessonId, QuizResult result, ProgressData progress)` - stores result, unlocks lesson if passed
  - `SaveProgressAsync(ProgressData data)` - persists to LocalStorage
  - `UnlockNextLesson(ProgressData progress)` - increments CurrentLesson, adds to CompletedLessons

**Integration Pattern:**
```csharp
@inject ProgressService ProgressService

[CascadingParameter]
public ProgressData Progress { get; set; } = new();

private async void CompleteQuiz()
{
    // ... existing score calculation ...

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
}
```

### ProgressData Structure

**Relevant Fields:**
```csharp
public class ProgressData
{
    public int CurrentLesson { get; set; }                     // Current lesson ID
    public List<int> CompletedLessons { get; set; } = new();   // Completed lesson IDs
    public Dictionary<int, QuizResult> QuizResults { get; set; } = new(); // Quiz results by lesson ID
    public DateTime LastUpdated { get; set; }                  // Last update timestamp
}
```

**RecordQuizResult Behavior:**
1. Stores result in `QuizResults[lessonId]`
2. If `result.Passed == true`:
   - Adds `CurrentLesson` to `CompletedLessons`
   - Increments `CurrentLesson++`
3. Updates `LastUpdated` timestamp

### Enhanced Results Display Design

**Pass Scenario (Score >= 70%):**
```razor
<MudAlert Severity="Severity.Success" Class="mt-4" Icon="@Icons.Material.Filled.CheckCircle">
    <MudText Typo="Typo.h6" Style="color: var(--gold-500);">
        Quiz Passed! Next lesson unlocked.
    </MudText>
    <MudText Typo="Typo.body1" Class="mt-2">
        You scored @_finalScore%
    </MudText>
    <MudText Typo="Typo.body2" Class="mt-2">
        Great work! You've demonstrated mastery of this lesson.
    </MudText>
</MudAlert>
```

**Fail Scenario (Score < 70%):**
```razor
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
```

**Styling Notes:**
- MudAlert provides color-coded background (green for success, red for error)
- Gold text for headings: `Style="color: var(--gold-500);"`
- Icons: CheckCircle for pass, Cancel for fail
- Spacing: `Class="mt-4"` for top margin, `Class="mt-2"` between elements

### Passing Threshold Logic

**70% Passing Threshold:**
- Formula: `score = (correct / total) * 100`
- Pass: `score >= 70`
- Fail: `score < 70`

**Examples:**
- 8 questions, 6 correct: 75% → **Pass** → Unlock next lesson
- 8 questions, 5 correct: 63% → **Fail** → Stay on current lesson
- 10 questions, 7 correct: 70% → **Pass** → Unlock next lesson (exactly 70%)

### Cascading Parameter Pattern

**From ExerciseBase (Epic 4):**
```csharp
[CascadingParameter]
public ProgressData Progress { get; set; } = new();
```

**Provided by Parent (typically LessonDisplay or test page):**
```razor
<CascadingValue Value="@_progress">
    <Quiz Questions="@_quizQuestions"
          LessonId="@_lessonId"
          OnQuizCompleted="@HandleQuizCompleted" />
</CascadingValue>
```

**Story 5.2 applies this same pattern** - Quiz receives ProgressData from parent component.

### LocalStorage Save Operation

**Async Save Pattern:**
```csharp
private async void CompleteQuiz()
{
    // ... score calculation and result creation ...

    // Store result (synchronous)
    ProgressService.RecordQuizResult(LessonId, result, Progress);

    // Persist to LocalStorage (asynchronous)
    var saved = await ProgressService.SaveProgressAsync(Progress);

    if (!saved)
    {
        // Handle save failure (optional error handling)
        Console.WriteLine("Warning: Progress save failed");
    }

    // Fire completion event
    await OnQuizCompleted.InvokeAsync(result);

    // Trigger UI update
    StateHasChanged();
}
```

**Notes:**
- SaveProgressAsync returns `Task<bool>` (true = success, false = failure)
- Save operation is fast (<50ms per NFR-P6)
- Errors logged internally by LocalStorageService
- Graceful degradation - UI continues even if save fails

### Test Page Integration

**QuizTest.razor Enhancements:**
```razor
@inject ProgressService ProgressService

<CascadingValue Value="@_progress">
    <Quiz Questions="@_testQuestions"
          LessonId="1"
          OnQuizCompleted="@HandleQuizCompleted" />
</CascadingValue>

@if (_quizResult != null && _progress.QuizResults.ContainsKey(1))
{
    <MudPaper Class="pa-3 mt-4" Style="background: rgba(60, 50, 80, 0.5);">
        <MudText Typo="Typo.h6" Style="color: var(--gold-500);">
            Stored Quiz Result (from ProgressData)
        </MudText>
        <MudText>Score: @_progress.QuizResults[1].Score%</MudText>
        <MudText>Passed: @_progress.QuizResults[1].Passed</MudText>
        <MudText>Attempts: @_progress.QuizResults[1].Attempts</MudText>
        <MudText>Current Lesson: @_progress.CurrentLesson</MudText>
    </MudPaper>
}

@code {
    private ProgressData _progress = new();

    protected override async Task OnInitializedAsync()
    {
        var (success, data) = await ProgressService.LoadProgressAsync();
        _progress = data;
    }
}
```

### Previous Story Learnings

**From Story 5.1:**
- Quiz component structure established
- Score calculation working correctly
- EventCallback pattern for parent communication
- Dark theme styling patterns established
- ExerciseBase integration working well

**Apply These Patterns:**
- Use same MudButton styling for consistency
- Apply same dark theme card styling
- Follow EventCallback pattern (already done)
- Use conditional rendering with @if
- State management with bool flags

### Files to Modify

**Primary File:**
1. `SilverTongue/Components/Assessments/Quiz.razor` - Add ProgressService integration, enhance results display

**Secondary File:**
2. `SilverTongue/Pages/QuizTest.razor` - Add ProgressService injection, provide ProgressData cascading

**No New Files Created - This is an enhancement story**

### No Breaking Changes

- Quiz.razor signature unchanged (Parameters remain the same)
- OnQuizCompleted EventCallback still fires with QuizResult
- Backward compatible - existing Quiz consumers don't need changes
- ProgressService is additive - doesn't change existing behavior

### Testing Strategy

**Pass Scenario Test:**
1. Answer 6+ questions correctly (75%+ pass rate)
2. Verify green success alert displays
3. Verify message: "Quiz Passed! Next lesson unlocked."
4. Verify score displayed correctly
5. Check ProgressData.QuizResults[1] contains result
6. Check ProgressData.CurrentLesson incremented (e.g., 1 → 2)
7. Check ProgressData.CompletedLessons contains lesson ID

**Fail Scenario Test:**
1. Answer <6 questions correctly (<70% pass rate)
2. Verify red error alert displays
3. Verify message: "Quiz not passed. Review the lesson and try again."
4. Verify score displayed correctly
5. Check ProgressData.QuizResults[1] contains result with Passed=false
6. Check ProgressData.CurrentLesson NOT incremented (stays at 1)
7. Check ProgressData.CompletedLessons does NOT contain lesson ID

**Persistence Test:**
1. Complete quiz with passing score
2. Verify LocalStorage updated (check browser DevTools → Application → Local Storage)
3. Reload page
4. Verify progress persisted (CurrentLesson still incremented, QuizResults still stored)

### Acceptance Criteria Validation

**AC #1: Score calculation**
- Already implemented in Story 5.1
- Formula: `(correct / total) * 100`
- Test: Verify calculation accuracy with various correct counts

**AC #2: Score display**
- Show "You scored X%" in results section
- Test: Visual verification in both pass/fail scenarios

**AC #3: Pass/fail evaluation**
- Threshold: 70%
- Test: Verify `Passed` field in QuizResult matches score >= 70

**AC #4: Pass message**
- "Quiz Passed! Next lesson unlocked."
- Test: Visual verification in pass scenario

**AC #5: Fail message**
- "Quiz not passed. Review the lesson and try again."
- Test: Visual verification in fail scenario

**AC #6: QuizResult model**
- Fields: Score, Passed, Attempts, CompletedDate
- Test: Inspect ProgressData.QuizResults[lessonId]

**AC #7: Store in ProgressData**
- Via ProgressService.RecordQuizResult()
- Test: Check ProgressData.QuizResults dictionary contains result

### References

- [Source: _bmad-output/planning-artifacts/epics.md#Epic 5 Story 5.2] - Acceptance criteria
- [Source: Services/ProgressService.cs] - RecordQuizResult, SaveProgressAsync methods
- [Source: Models/ProgressData.cs] - QuizResults dictionary structure
- [Source: Models/QuizResult.cs] - Result model definition
- [Source: Components/Assessments/Quiz.razor] - Current Quiz component from Story 5.1
- [Source: _bmad-output/implementation-artifacts/5-1-create-quiz-component-structure.md] - Previous story context
- [Source: Components/Exercises/ExerciseBase.razor] - Cascading ProgressData pattern

## Dev Agent Record

### Agent Model Used

Databricks Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debugging required - implementation completed in first attempt with 0 build errors.

### Completion Notes List

**Implementation Summary:**
- Added ProgressService injection and CascadingParameter to Quiz.razor
- Enhanced quiz completion display with detailed pass/fail messaging
- Integrated ProgressService.RecordQuizResult() to store quiz results in ProgressData
- Integrated ProgressService.SaveProgressAsync() for LocalStorage persistence
- Updated QuizTest.razor with ProgressService support and result display
- All acceptance criteria validated through enhanced test page

**Key Technical Decisions:**
- Made CompleteQuiz() async to properly handle SaveProgressAsync
- Used conditional rendering (@if) for pass/fail messages with different MudAlert severities
- Applied gold styling (var(--gold-500)) to headings for visual consistency
- Added StateHasChanged() call after save to ensure UI reflects latest state
- Wrapped Quiz in CascadingValue in test page to provide ProgressData

**Pass/Fail Display:**
- Pass: Green MudAlert with CheckCircle icon, "Quiz Passed! Next lesson unlocked."
- Fail: Red MudAlert with Cancel icon, "Quiz not passed. Review the lesson and try again."
- Both display score percentage and contextual guidance

**ProgressService Integration:**
- RecordQuizResult() stores result in ProgressData.QuizResults[lessonId]
- Automatically unlocks next lesson if passed (CurrentLesson++, adds to CompletedLessons)
- SaveProgressAsync() persists to LocalStorage for session continuity

**Build Status:**
- dotnet build: ✓ SUCCESS
- Errors: 0
- Warnings: 0
- Build time: 8.71 seconds

### File List

**Modified Files:**
- SilverTongue/Components/Assessments/Quiz.razor
- SilverTongue/Pages/QuizTest.razor

**No New Files Created** (enhancement story)
