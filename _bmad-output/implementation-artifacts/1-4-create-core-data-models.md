# Story 1.4: Create Core Data Models

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer,
I want to define core data models for the application domain,
So that type-safe data structures are available throughout the application.

## Acceptance Criteria

**Given** the `/Models/` folder structure
**When** I create the model classes
**Then** `ProgressData.cs` model exists with properties:
- `currentLessonId`
- `completedLessonIds`
- `quizResults`
- `certificationsEarned`
- `lastAccessedDate`

**And** `Lesson.cs` model exists with properties:
- `id`
- `title`
- `vocabularyWords`
- `grammarRules`
- `culturalContext`
- `isLocked`

**And** `Exercise.cs` model exists with properties:
- `id`
- `type` (enum: Translation, Writing, SentenceConstruction, Grammar)
- `prompt`
- `correctAnswer`
- `explanation`

**And** `QuizResult.cs` model exists with properties:
- `lessonId`
- `score`
- `passed`
- `attempts`
- `completedDate`

**And** `Assessment.cs` model exists with properties:
- `id`
- `type` (enum: Vocabulary, Grammar)
- `questions`
- `passingScore`

**And** `ErrorInfo.cs` model exists with properties:
- `errorType`
- `message`
- `timestamp`

**And** `ErrorType.cs` enum exists with values:
- `LocalStorageUnavailable`
- `DataCorrupted`
- `ParseError`
- `Unknown`

**And** all models use appropriate C# data types and nullable reference types where needed

## Tasks / Subtasks

- [x] Create ProgressData model class (AC: Then - first model)
  - [x] Create `Models/ProgressData.cs` file
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public class ProgressData
  - [x] Add Version property (int) for schema migration support
  - [x] Add CurrentLesson property (int) for current lesson ID
  - [x] Add CompletedLessons property (List<int>) for completed lesson IDs
  - [x] Add QuizResults property (Dictionary<int, QuizResult>) keyed by lesson ID
  - [x] Add Assessments property (Dictionary<string, Assessment>) for vocabulary and grammar assessments
  - [x] Add Fluent property (bool) for certification status
  - [x] Add LastUpdated property (DateTime) for debugging and timestamp tracking
- [x] Create Lesson model class (AC: And - second model)
  - [x] Create `Models/Lesson.cs` file
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public class Lesson
  - [x] Add Id property (int)
  - [x] Add Title property (string)
  - [x] Add Content property (string) for lesson text content
  - [x] Add VocabularyWords property (List<string> or appropriate collection)
  - [x] Add GrammarRules property (List<string> or appropriate collection)
  - [x] Add CulturalContext property (string?)
  - [x] Add IsLocked property (bool)
- [x] Create Exercise model class (AC: And - third model)
  - [x] Create `Models/Exercise.cs` file
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public enum ExerciseType with values: Translation, Writing, SentenceConstruction, Grammar
  - [x] Define public class Exercise
  - [x] Add Id property (int)
  - [x] Add Type property (ExerciseType)
  - [x] Add Question property (string) for exercise prompt
  - [x] Add CorrectAnswer property (string)
  - [x] Add Variations property (List<string>) for retry variations (3-5 pre-generated)
  - [x] Add Explanation property (string?) for answer explanation
- [x] Create QuizResult model class (AC: And - fourth model)
  - [x] Create `Models/QuizResult.cs` file
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public class QuizResult
  - [x] Add Score property (int) for percentage score
  - [x] Add Passed property (bool)
  - [x] Add Attempts property (int)
  - [x] Add CompletedDate property (DateTime?)
- [x] Create Assessment model class (AC: And - fifth model)
  - [x] Create `Models/Assessment.cs` file
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public enum AssessmentType with values: Vocabulary, Grammar
  - [x] Define public class Assessment
  - [x] Add Completed property (bool)
  - [x] Add Score property (int?) nullable for lazy evaluation
- [x] Create ErrorInfo and ErrorType models (AC: And - sixth and seventh models)
  - [x] Create `Models/ErrorType.cs` file with enum
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public enum ErrorType with values: Warning, Error, Critical
  - [x] Create `Models/ErrorInfo.cs` file
  - [x] Add namespace `SilverTongue.Models`
  - [x] Define public class ErrorInfo
  - [x] Add Message property (string)
  - [x] Add Type property (ErrorType)
  - [x] Add ActionText property (string?) for optional action button text
  - [x] Add ActionHint property (string?) for optional action hint
- [x] Configure JSON serialization support (AC: And - data types)
  - [x] Ensure all models use standard C# types compatible with System.Text.Json
  - [x] Use nullable reference types (string?, int?, DateTime?) where appropriate
  - [x] Verify all collections are serializable (List<T>, Dictionary<K,V>)
  - [x] Add XML documentation comments to all public classes and properties
- [x] Build validation (AC: All)
  - [x] Run `dotnet build` to ensure project compiles
  - [x] Verify 0 errors and 0 warnings
  - [x] Confirm all model files exist in `/Models/` directory
  - [x] Verify proper namespace usage in all model files

## Dev Notes

### Critical Project Context

**Previous Story Completion:**
- Story 1.1: Blazor WebAssembly project initialized with .NET 10.0
- Story 1.2: Bootstrap removed, custom CSS foundation implemented
- Story 1.3: Feature-based directory structure created (7 directories including `/Models/`)
- Current build: 2.46 seconds with 0 warnings, 0 errors
- .NET 10 convention: Uses "Layout" folder (not "Shared")

**This Story's Purpose:**
Create the foundational data models that will be used throughout the application. These models form the core data schema for:
- User progress tracking (ProgressData)
- Content structure (Lesson, Exercise)
- Assessment results (QuizResult, Assessment)
- Error handling (ErrorInfo, ErrorType)

All subsequent stories depend on these models being properly defined and type-safe.

**Why These Models?**
From [Architecture.md#Data Models]:
1. **ProgressData:** Central state model for all user progress and completion tracking
2. **Lesson/Exercise:** Static content models (populated in Story 1.8)
3. **QuizResult/Assessment:** Achievement tracking for progression gates
4. **ErrorInfo/ErrorType:** Explicit error handling pattern (no exceptions for expected failures)

### Architecture Decision: Data Model Structure

From [Architecture.md#Data Models and JSON Serialization]:

**Model Organization:**
- All models in `/Models` directory (flat structure, no nesting)
- Each model in its own file matching class name
- Namespace: `SilverTongue.Models` for all model classes

**JSON Serialization Requirements:**
```csharp
// Serialization settings for LocalStorage
JsonSerializerOptions = new() {
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = false,  // compact storage
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};
```

**ProgressData JSON Structure (camelCase):**
```json
{
  "version": 1,
  "currentLesson": 5,
  "completedLessons": [1, 2, 3, 4],
  "quizResults": {
    "1": { "score": 100, "passed": true, "attempts": 1 },
    "2": { "score": 85, "passed": true, "attempts": 2 }
  },
  "assessments": {
    "vocabulary": { "completed": false, "score": null },
    "grammar": { "completed": false, "score": null }
  },
  "fluent": false,
  "lastUpdated": "2026-03-31T12:00:00Z"
}
```

**Critical Notes:**
- Properties use PascalCase in C# code
- JSON uses camelCase when serialized (via JsonNamingPolicy.CamelCase)
- Use `DefaultIgnoreCondition.WhenWritingNull` to omit null values from JSON
- All models must be compatible with System.Text.Json serialization

### Current Project Structure

**Existing Structure (from Story 1.3):**
```
SilverTongue/
├── Components/           # Empty - future components
│   ├── Lessons/         # Empty - future lesson components
│   ├── Exercises/       # Empty - future exercise components
│   ├── Assessments/     # Empty - future assessment components
│   └── Shared/          # Empty - future shared UI components
├── Services/            # Empty - future services (Story 1.5+)
├── Models/              # Empty - THIS STORY POPULATES IT
├── Data/                # Empty - future static data classes (Story 1.8)
├── Layout/              # Existing - MainLayout.razor, NavMenu.razor
├── Pages/               # Existing - sample pages
├── Properties/          # Configuration
├── wwwroot/             # Static assets
├── App.razor
├── _Imports.razor
├── Program.cs
└── SilverTongue.csproj
```

**Important Notes:**
- Layout/ and Pages/ remain untouched (per .NET 10 conventions)
- Models/ directory is currently empty and ready for this story
- No other directories should be modified in this story

### Model Specifications

**1. ProgressData Model (Root State Model):**

```csharp
namespace SilverTongue.Models;

public class ProgressData
{
    public int Version { get; set; } = 1;  // Schema migration support
    public int CurrentLesson { get; set; }  // Current lesson ID
    public List<int> CompletedLessons { get; set; } = new();  // Completed lesson IDs
    public Dictionary<int, QuizResult> QuizResults { get; set; } = new();  // Keyed by lesson ID
    public Dictionary<string, Assessment> Assessments { get; set; } = new();  // "vocabulary", "grammar"
    public bool Fluent { get; set; }  // Certification earned
    public DateTime LastUpdated { get; set; }  // Timestamp for debugging
}
```

**Key Requirements:**
- Atomic saves: entire object saved as one JSON
- LocalStorage key: always `silvertongue_progress`
- Size limit: must fit within ~5-10MB practical LocalStorage limit
- Version field: supports future schema migrations

**2. Lesson Model (Static Content Model):**

```csharp
namespace SilverTongue.Models;

public class Lesson
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;  // Lesson text content
    public List<string> VocabularyWords { get; set; } = new();
    public List<string> GrammarRules { get; set; } = new();
    public string? CulturalContext { get; set; }  // Nullable
    public bool IsLocked { get; set; }  // Sequential unlocking
}
```

**Key Requirements:**
- AI-generated content (created in Story 1.8 as static data)
- Read-only: no runtime modifications
- Compile-time type safety
- Referenced by ID (not stored in ProgressData)

**3. Exercise Model (Static Content Model):**

```csharp
namespace SilverTongue.Models;

public enum ExerciseType
{
    Translation,
    Writing,
    SentenceConstruction,
    Grammar
}

public class Exercise
{
    public int Id { get; set; }
    public ExerciseType Type { get; set; }
    public string Question { get; set; } = string.Empty;  // Exercise prompt
    public string CorrectAnswer { get; set; } = string.Empty;
    public List<string> Variations { get; set; } = new();  // 3-5 pre-generated variations for retry
    public string? Explanation { get; set; }  // Optional answer explanation
}
```

**Key Requirements:**
- Multiple variations per exercise (3-5) for retry scenarios
- Random selection at runtime picks variation on retry
- AI-generated content (created in Story 1.8)
- Not stored in ProgressData (static content only)

**4. QuizResult Model (Achievement Tracking):**

```csharp
namespace SilverTongue.Models;

public class QuizResult
{
    public int Score { get; set; }  // Percentage (0-100)
    public bool Passed { get; set; }  // Based on passing threshold
    public int Attempts { get; set; }  // Number of attempts taken
    public DateTime? CompletedDate { get; set; }  // Nullable for in-progress
}
```

**Key Requirements:**
- Immutable after creation
- Keyed by lesson ID in ProgressData.QuizResults dictionary
- One per completed quiz (not per attempt - only final result stored)

**5. Assessment Model (Final Certification Tracking):**

```csharp
namespace SilverTongue.Models;

public enum AssessmentType
{
    Vocabulary,
    Grammar
}

public class Assessment
{
    public bool Completed { get; set; }
    public int? Score { get; set; }  // Nullable - null until assessment completed
}
```

**Key Requirements:**
- Two instances total: vocabulary and grammar
- Lazy evaluation: score remains null until assessment completed
- Keyed by "vocabulary" or "grammar" strings in ProgressData.Assessments dictionary

**6. ErrorInfo and ErrorType Models (Error Handling Pattern):**

```csharp
namespace SilverTongue.Models;

public enum ErrorType
{
    Warning,   // Non-blocking issues (can continue)
    Error,     // Blocking issues (must resolve to proceed)
    Critical   // Data loss risk (LocalStorage failure, etc.)
}

public class ErrorInfo
{
    public string Message { get; set; } = string.Empty;
    public ErrorType Type { get; set; }
    public string? ActionText { get; set; }  // Optional action button text
    public string? ActionHint { get; set; }  // Optional hint for action
}
```

**Key Requirements:**
- Supports explicit error handling pattern: `(bool success, ErrorInfo? error)` tuple returns
- Never throw exceptions for expected failures (LocalStorage unavailable, corrupt data, etc.)
- Callers must check results and handle ErrorInfo objects
- Used throughout all services (Story 1.5+)

### C# Coding Standards

**Naming Conventions:**
- **Public Classes/Properties:** PascalCase (ProgressData, CurrentLesson, CompletedLessons)
- **Private Fields:** _camelCase with underscore prefix (_previousLessonId)
- **Parameters/Local Variables:** camelCase (lessonId, quizScore, exerciseData)
- **Constants:** PascalCase (MaxRetryAttempts, DefaultTimeout)
- **Enums:** PascalCase for enum type and values (ExerciseType.Translation)

**Nullable Reference Types:**
- Use `string?` for nullable strings
- Use `int?` for nullable integers
- Use `DateTime?` for nullable dates
- Collections should be initialized to empty (never null):
  ```csharp
  public List<int> CompletedLessons { get; set; } = new();
  public Dictionary<int, QuizResult> QuizResults { get; set; } = new();
  ```

**XML Documentation:**
- Add XML doc comments to all public classes
- Add XML doc comments to all public properties where behavior is not obvious
- Example:
  ```csharp
  /// <summary>
  /// Tracks user progress through lessons, quizzes, and assessments.
  /// Serialized to LocalStorage as JSON for persistence.
  /// </summary>
  public class ProgressData { ... }
  ```

### System.Text.Json Compatibility

**Required Using Statements:**
```csharp
// NOT needed in model files - only in service files that serialize/deserialize
// Models just need to be compatible with System.Text.Json
```

**Model Requirements for JSON Compatibility:**
1. All properties must have public getters and setters
2. Use standard C# types (int, string, bool, DateTime, List<T>, Dictionary<K,V>)
3. Avoid circular references
4. Collections should be initialized to prevent null reference issues
5. Nullable properties use C# nullable types (string?, int?, DateTime?)

**Serialization Behavior (for developer awareness):**
- Properties serialize to camelCase JSON (CurrentLesson → currentLesson)
- Null values omitted from JSON (DefaultIgnoreCondition.WhenWritingNull)
- DateTime serialized as ISO 8601 format
- Enums serialize as integers by default (can override with JsonConverter if needed)

### Dependencies and Story Context

**Blocks (Stories that depend on this one):**
- Story 1.5: Implement LocalStorage Service - depends on ProgressData for persistence
- Story 1.6: Implement Progress Service - depends on ProgressData and QuizResult
- Story 1.7: Implement Bookmark Service - depends on ProgressData for export/import
- Story 1.8: Create Static Data Classes - depends on Lesson and Exercise models

**Blocked By (Must be complete first):**
- ✅ Story 1.3: Implement Feature-Based Project Structure - COMPLETE (created `/Models/` directory)

### Testing Requirements

**Build Validation:**
```bash
cd C:\src\repos\github\SilverTongue\SilverTongue
dotnet build
```
- Must build successfully with 0 errors
- Should have 0 warnings
- Build time expected: ~2-3 seconds

**Structure Validation:**
- Verify all 7 model files exist in `/Models/` directory
- Verify all files have proper namespace `SilverTongue.Models`
- Verify all files use proper C# naming conventions
- Verify all models have XML documentation comments

**Manual Verification:**
- Open each model file and verify correct property types
- Verify nullable types used appropriately
- Verify collections initialized to empty (not null)
- Verify enums have correct values

### What NOT to Do

1. **DO NOT add JSON serialization code** - Models are just POCOs (Plain Old C# Objects). Serialization code goes in services (Story 1.5).
2. **DO NOT add business logic** - Models are pure data structures. Logic goes in services (Story 1.5+).
3. **DO NOT modify _Imports.razor yet** - Namespace updates come when needed by components (later stories).
4. **DO NOT create test files yet** - Model unit tests come in Story 1.5 when models are used by services.
5. **DO NOT add validation logic** - Validation happens in services and components, not models.
6. **DO NOT implement INotifyPropertyChanged** - Blazor uses different state management patterns (cascading parameters in Story 1.9).
7. **DO NOT add constructors with parameters** - Keep models simple with property initializers only.

**Why?**
- Models are pure data structures (DTOs - Data Transfer Objects)
- Keep models simple and focused on data shape
- Business logic, validation, and serialization belong in services
- Constructors with parameters complicate JSON deserialization

### Expected Result

After this story:
- ✅ 7 new model files created in `/Models/` directory
- ✅ All models properly namespaced (`SilverTongue.Models`)
- ✅ All models use correct C# types and nullable reference types
- ✅ All enums defined with correct values
- ✅ Build succeeds with 0 warnings, 0 errors
- ✅ No functionality changes (models not used yet - that's Story 1.5+)
- ✅ Foundation prepared for LocalStorage service implementation

### Next Story Context

**Story 1.5: Implement LocalStorage Service with Error Handling**
- Will use ProgressData model for serialization/deserialization
- Will implement ErrorInfo/ErrorType pattern for error handling
- Will use System.Text.Json for JSON serialization with camelCase naming
- Depends on all models from this story being complete

### References

- [Source: Architecture.md#Data Models] - Complete model structure specifications
- [Source: Architecture.md#JSON Serialization] - Serialization requirements and patterns
- [Source: Architecture.md#Coding Standards] - C# naming conventions and patterns
- [Source: Epics.md#Story 1.4] - Story requirements and acceptance criteria
- [Source: Story 1.3 Completion Notes] - Current project structure state

### Critical Success Factors

✅ **Must Have:**
1. All 7 model files created in `/Models/` with correct filenames
2. All models use namespace `SilverTongue.Models`
3. All properties use correct C# types (int, string, bool, DateTime, etc.)
4. Nullable types used appropriately (string?, int?, DateTime?)
5. Collections initialized to empty (List<T> = new(), Dictionary<K,V> = new())
6. Enums defined with correct values
7. XML documentation comments on all public classes
8. Project builds successfully with 0 errors, 0 warnings
9. No business logic or serialization code in models

❌ **Must Avoid:**
1. Adding JSON serialization attributes or code (comes in Story 1.5)
2. Adding business logic or validation (belongs in services)
3. Creating complex constructors (keep models simple)
4. Modifying existing files (Layout/, Pages/, etc.)
5. Adding INotifyPropertyChanged or other change notification
6. Leaving collections nullable (always initialize to empty)
7. Adding comments like "TODO" or "FIXME" (complete implementation only)

### Implementation Time Estimate

**Expected Duration:** 15-20 minutes
- Create 7 model files: 10-12 minutes
- Add XML documentation: 3-5 minutes
- Build and validation: 2-3 minutes

**Complexity:** Low (simple POCO classes, no logic)

## Dev Agent Record

### Agent Model Used

Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debug logs required - straightforward model class creation with successful build verification.

### Completion Notes

✅ **All tasks completed successfully**

**Implementation Summary:**
- [x] 7 model files created in `/Models/`
- [x] All models properly namespaced (`SilverTongue.Models`)
- [x] All properties use correct types
- [x] Collections initialized to empty
- [x] Build validation passed
- [x] Ready for Story 1.5

**Models Created:**

1. **ProgressData.cs** - Root state model for user progress tracking
   - Version property for schema migration
   - CurrentLesson tracking
   - CompletedLessons list
   - QuizResults dictionary (keyed by lesson ID)
   - Assessments dictionary (keyed by type string)
   - Fluent certification flag
   - LastUpdated timestamp
   - All collections initialized to empty (never null)
   - Comprehensive XML documentation

2. **Lesson.cs** - Lesson content model
   - Id, Title, Content properties
   - VocabularyWords and GrammarRules collections
   - Optional CulturalContext (nullable)
   - IsLocked flag for sequential progression
   - Complete XML documentation

3. **Exercise.cs** - Exercise content model with ExerciseType enum
   - ExerciseType enum: Translation, Writing, SentenceConstruction, Grammar
   - Id, Type, Question, CorrectAnswer properties
   - Variations list for retry scenarios (3-5 variations)
   - Optional Explanation (nullable)
   - Complete XML documentation

4. **QuizResult.cs** - Quiz completion tracking
   - Score (percentage 0-100)
   - Passed flag
   - Attempts counter
   - Optional CompletedDate (nullable)
   - Complete XML documentation

5. **Assessment.cs** - Final assessment tracking with AssessmentType enum
   - AssessmentType enum: Vocabulary, Grammar
   - Completed flag
   - Optional Score (nullable for lazy evaluation)
   - Complete XML documentation

6. **ErrorType.cs** - Error severity enumeration
   - Warning (non-blocking)
   - Error (blocking)
   - Critical (data loss risk)
   - Complete XML documentation

7. **ErrorInfo.cs** - Error information model
   - Message property
   - Type property (ErrorType)
   - Optional ActionText (nullable)
   - Optional ActionHint (nullable)
   - Supports explicit error handling pattern: (bool success, ErrorInfo? error)
   - Complete XML documentation

**Build Results:**
- Build succeeded with 0 warnings, 0 errors
- Build time: 13.67 seconds (includes new code compilation)
- All models use System.Text.Json compatible types
- All nullable types properly declared (string?, int?, DateTime?)
- All collections initialized to empty (List<T> = new(), Dictionary<K,V> = new())

**Code Quality:**
- Comprehensive XML documentation on all classes and properties
- Proper use of nullable reference types
- Collections never null (initialized to empty)
- PascalCase naming conventions followed
- Namespace consistency: SilverTongue.Models

**Architecture Compliance:**
- ✅ All models in `/Models/` directory (flat structure)
- ✅ Each model in its own file matching class name
- ✅ Namespace: `SilverTongue.Models` for all classes
- ✅ No business logic (pure data structures)
- ✅ No serialization code (delegated to services)
- ✅ No validation logic (delegated to services)
- ✅ Compatible with System.Text.Json serialization
- ✅ Ready for LocalStorage persistence (Story 1.5)

**JSON Serialization Readiness:**
- All properties have public getters and setters
- Standard C# types only (int, string, bool, DateTime, List<T>, Dictionary<K,V>)
- No circular references
- Collections initialized to prevent null issues
- Nullable types properly declared for optional values
- Ready for camelCase JSON serialization (via JsonNamingPolicy.CamelCase in services)

**Next Story Dependencies Met:**
- ✅ Story 1.5 can now implement LocalStorage service using ProgressData
- ✅ Story 1.6 can now implement Progress service using ProgressData and QuizResult
- ✅ Story 1.7 can now implement Bookmark service using ProgressData
- ✅ Story 1.8 can now create static data classes using Lesson and Exercise models

### Files Created/Modified

**Files Created:**
- SilverTongue/Models/ProgressData.cs (root state model)
- SilverTongue/Models/Lesson.cs (lesson content model)
- SilverTongue/Models/Exercise.cs (exercise content model with ExerciseType enum)
- SilverTongue/Models/QuizResult.cs (quiz result tracking model)
- SilverTongue/Models/Assessment.cs (assessment tracking model with AssessmentType enum)
- SilverTongue/Models/ErrorType.cs (error severity enumeration)
- SilverTongue/Models/ErrorInfo.cs (error information model)

**Modified Files:**
- None (only new model files created)
