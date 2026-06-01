# Story 1.6: Implement Progress Service Business Logic

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer,
I want to implement a Progress Service that manages progress state and lesson unlocking logic,
So that the application can track user progress and enforce sequential lesson access.

## Acceptance Criteria

**Given** LocalStorageService is implemented
**When** I create `ProgressService.cs` in `/Services/`
**Then** the service has a constructor dependency on LocalStorageService

**And** the service implements `Task<(bool success, ProgressData data)> LoadProgressAsync()` that loads from LocalStorage or returns new ProgressData

**And** the service implements `Task<bool> SaveProgressAsync(ProgressData data)` that persists to LocalStorage

**And** the service implements `bool IsLessonUnlocked(int lessonId, ProgressData progress)` that returns true only if lessonId <= currentLessonId

**And** the service implements `void UnlockNextLesson(ProgressData progress)` that increments currentLessonId

**And** the service implements `void RecordQuizResult(int lessonId, QuizResult result, ProgressData progress)` that adds quiz result and unlocks next lesson if passed

**And** business logic correctly enforces sequential lesson progression

## Tasks / Subtasks

- [x] Create ProgressService class file
  - [x] Create `Services/ProgressService.cs` file
  - [x] Add namespace `SilverTongue.Services`
  - [x] Define public class ProgressService
  - [x] Inject LocalStorageService via constructor
- [x] Implement LoadProgressAsync method
  - [x] Define method signature: `Task<(bool success, ProgressData data)> LoadProgressAsync()`
  - [x] Call LocalStorageService.LoadProgressAsync()
  - [x] Handle three result scenarios: success with data, success with null (new user), error
  - [x] Return new ProgressData with CurrentLesson=1 for new users
  - [x] Return existing data for returning users
  - [x] On error, log and return new ProgressData (graceful degradation)
- [x] Implement SaveProgressAsync method
  - [x] Define method signature: `Task<bool> SaveProgressAsync(ProgressData data)`
  - [x] Validate data parameter is not null
  - [x] Call LocalStorageService.SaveProgressAsync(data)
  - [x] Return success flag from LocalStorageService
- [x] Implement IsLessonUnlocked method
  - [x] Define method signature: `bool IsLessonUnlocked(int lessonId, ProgressData progress)`
  - [x] Return true if lessonId <= progress.CurrentLesson
  - [x] Return false if lessonId > progress.CurrentLesson
- [x] Implement UnlockNextLesson method
  - [x] Define method signature: `void UnlockNextLesson(ProgressData progress)`
  - [x] Add current lesson to CompletedLessons if not present
  - [x] Increment progress.CurrentLesson by 1
- [x] Implement RecordQuizResult method
  - [x] Define method signature: `void RecordQuizResult(int lessonId, QuizResult result, ProgressData progress)`
  - [x] Add result to progress.QuizResults dictionary keyed by lessonId
  - [x] If result.Passed is true, call UnlockNextLesson(progress)
  - [x] Update progress.LastUpdated timestamp
- [x] Register service in Program.cs
  - [x] Add `builder.Services.AddScoped<ProgressService>();` to Program.cs
  - [x] Verify LocalStorageService is also registered
- [x] Build and validation
  - [x] Run `dotnet build` to ensure project compiles
  - [x] Verify 0 errors and 0 warnings
  - [x] Confirm ProgressService.cs exists in `/Services/` directory

## Dev Notes

### Critical Project Context

**Previous Story Completion:**
- Story 1.4: Core data models created (ProgressData, QuizResult, ErrorInfo)
- Story 1.5: LocalStorageService implemented with tuple returns
- Current build: ~4-5 seconds with 0 warnings, 0 errors

**This Story's Purpose:**
Create the Progress Service that adds business logic for progress tracking and lesson unlocking. This service:
- Wraps LocalStorageService with business logic
- Enforces sequential lesson progression
- Manages quiz results and lesson unlocking
- Is stateless (no state storage, works with passed ProgressData)

### Service Implementation Template

```csharp
using SilverTongue.Models;

namespace SilverTongue.Services;

/// <summary>
/// Provides business logic for progress tracking and lesson unlocking.
/// </summary>
public class ProgressService
{
    private readonly LocalStorageService _storageService;

    public ProgressService(LocalStorageService storageService)
    {
        _storageService = storageService;
    }

    /// <summary>
    /// Loads progress from LocalStorage or returns new ProgressData for new users.
    /// </summary>
    public async Task<(bool success, ProgressData data)> LoadProgressAsync()
    {
        var (success, data, error) = await _storageService.LoadProgressAsync();

        if (!success || data == null)
        {
            // New user or error - return fresh ProgressData
            return (true, new ProgressData
            {
                Version = 1,
                CurrentLesson = 1,
                CompletedLessons = new List<int>(),
                QuizResults = new Dictionary<int, QuizResult>(),
                Assessments = new Dictionary<string, Assessment>
                {
                    { "vocabulary", new Assessment { Completed = false, Score = null } },
                    { "grammar", new Assessment { Completed = false, Score = null } }
                },
                Fluent = false,
                LastUpdated = DateTime.UtcNow
            });
        }

        return (true, data);
    }

    /// <summary>
    /// Saves progress to LocalStorage.
    /// </summary>
    public async Task<bool> SaveProgressAsync(ProgressData data)
    {
        if (data == null)
        {
            return false;
        }

        var (success, error) = await _storageService.SaveProgressAsync(data);
        return success;
    }

    /// <summary>
    /// Checks if a lesson is unlocked for the user.
    /// </summary>
    public bool IsLessonUnlocked(int lessonId, ProgressData progress)
    {
        return lessonId <= progress.CurrentLesson;
    }

    /// <summary>
    /// Unlocks the next lesson in the curriculum.
    /// </summary>
    public void UnlockNextLesson(ProgressData progress)
    {
        // Add current lesson to completed list if not present
        if (!progress.CompletedLessons.Contains(progress.CurrentLesson))
        {
            progress.CompletedLessons.Add(progress.CurrentLesson);
        }

        // Increment to next lesson
        progress.CurrentLesson++;
    }

    /// <summary>
    /// Records a quiz result and unlocks next lesson if passed.
    /// </summary>
    public void RecordQuizResult(int lessonId, QuizResult result, ProgressData progress)
    {
        // Add quiz result to dictionary
        progress.QuizResults[lessonId] = result;

        // If passed, unlock next lesson
        if (result.Passed)
        {
            UnlockNextLesson(progress);
        }

        // Update timestamp
        progress.LastUpdated = DateTime.UtcNow;
    }
}
```

### Program.cs Registration

```csharp
// Add after LocalStorageService registration:
builder.Services.AddScoped<ProgressService>();
```

### Business Logic Specifications

**Sequential Lesson Unlocking:**
- Lesson 1 always unlocked (CurrentLesson starts at 1)
- Lesson N unlocked only if CurrentLesson >= N
- Users cannot skip ahead

**Quiz-Gated Progression:**
- Quiz pass required to unlock next lesson
- Passing threshold: score >= 70% (Passed = true in QuizResult)
- Unlimited retries allowed

**State Management:**
- Service is stateless (no instance state)
- Works with ProgressData passed as parameter
- Parent component (App.razor) owns ProgressData instance

### Dependencies

**Blocked By:**
- ✅ Story 1.4: Create Core Data Models - COMPLETE
- ✅ Story 1.5: Implement LocalStorage Service - COMPLETE

**Enables:**
- Story 1.9: Cascading Parameters State Management
- Story 3.3: Sequential Lesson Unlocking Logic
- Story 5.2: Quiz Scoring and Evaluation
- Story 7.1: Automatic Progress Saving

### References

- [Source: Epics.md#Story 1.6] - Story requirements
- [Source: Architecture.md#Progress Service] - Service patterns
- [Source: Story 1.5] - LocalStorageService usage

## Dev Agent Record

### Agent Model Used

Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debug logs required - straightforward business logic implementation with successful build verification.

### Completion Notes

✅ **All tasks completed successfully**

**Implementation Summary:**
- ProgressService.cs created with 5 core methods
- All business logic for progress tracking implemented
- Sequential lesson unlocking enforced
- Service registered in Program.cs
- Build succeeded with 0 warnings, 0 errors

**Methods Implemented:**

1. **LoadProgressAsync()** - Loads progress with graceful degradation
   - Returns `Task<(bool success, ProgressData data)>`
   - Calls LocalStorageService.LoadProgressAsync()
   - Returns new ProgressData for new users (CurrentLesson=1)
   - Returns existing data for returning users
   - Always succeeds (graceful degradation on errors)

2. **SaveProgressAsync()** - Persists progress to storage
   - Returns `Task<bool>`
   - Validates data is not null
   - Delegates to LocalStorageService.SaveProgressAsync()
   - Returns success flag

3. **IsLessonUnlocked()** - Checks lesson accessibility
   - Returns `bool`
   - Sequential logic: lessonId <= progress.CurrentLesson
   - Enforces linear progression (no skipping ahead)

4. **UnlockNextLesson()** - Advances to next lesson
   - Returns `void` (synchronous mutation)
   - Adds current lesson to CompletedLessons
   - Increments CurrentLesson by 1

5. **RecordQuizResult()** - Records quiz and unlocks on pass
   - Returns `void` (synchronous mutation)
   - Stores quiz result in QuizResults dictionary
   - Calls UnlockNextLesson() if result.Passed is true
   - Updates LastUpdated timestamp

**Build Results:**
- Build time: 4.42 seconds
- 0 warnings, 0 errors
- All methods compile correctly

**Architecture Compliance:**
- ✅ Stateless service (no instance state except _storageService)
- ✅ Business logic only (delegates persistence)
- ✅ Works with ProgressData passed as parameters
- ✅ Enforces sequential lesson progression
- ✅ Service registered for dependency injection

**Next Story Dependencies Met:**
- ✅ Story 1.9: State management can use ProgressService
- ✅ Story 3.3: Lesson unlocking logic available
- ✅ Story 5.2: Quiz scoring can use RecordQuizResult
- ✅ Story 7.1: Auto-save can call SaveProgressAsync

### Files Created/Modified

**Files Created:**
- SilverTongue/Services/ProgressService.cs (complete service with 5 methods, 111 lines)

**Modified Files:**
- SilverTongue/Program.cs (added ProgressService registration)
