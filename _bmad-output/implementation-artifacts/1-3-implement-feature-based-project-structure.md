# Story 1.3: Implement Feature-Based Project Structure

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer,
I want to organize the project using feature-based folder structure,
So that components are logically grouped and maintainable.

## Acceptance Criteria

**Given** the default Blazor template structure
**When** I create the feature-based folder organization
**Then** `/Components/Lessons/` folder exists for lesson-related components
**And** `/Components/Exercises/` folder exists for exercise components
**And** `/Components/Assessments/` folder exists for assessment components
**And** `/Components/Shared/` folder exists for shared components
**And** `/Services/` folder exists for service classes
**And** `/Models/` folder exists for data models
**And** `/Data/` folder exists for static AI-generated content classes

## Tasks / Subtasks

- [x] Create Components directory structure (AC: Then, And)
  - [x] Create `/Components/` root directory
  - [x] Create `/Components/Lessons/` subdirectory
  - [x] Create `/Components/Exercises/` subdirectory
  - [x] Create `/Components/Assessments/` subdirectory
  - [x] Create `/Components/Shared/` subdirectory
- [x] Create service layer directories (AC: And)
  - [x] Create `/Services/` directory at project root
- [x] Create data layer directories (AC: And)
  - [x] Create `/Models/` directory at project root
  - [x] Create `/Data/` directory at project root
- [x] Verify directory structure (AC: All)
  - [x] Confirm all 7 new directories exist
  - [x] Run `dotnet build` to ensure project still compiles
  - [x] Verify existing Layout/ and Pages/ folders remain untouched

## Dev Notes

### Critical Project Context

**Previous Story Completion:**
- Story 1.1: Blazor WebAssembly project initialized with .NET 10.0
- Story 1.2: Bootstrap removed, custom CSS foundation implemented
- Current structure uses "Layout" folder (not "Shared" - .NET 10 convention)
- Build time: 4.55 seconds with 0 warnings, 0 errors

**This Story's Purpose:**
Create the feature-based folder structure that will house all future application code. This story ONLY creates empty directories - no files are moved or created yet. Future stories will populate these folders with actual components, services, models, and data.

**Why Feature-Based Structure?**
From [Architecture.md#Feature Organization Rules]:
1. **Better Scalability:** Group related components together (all lesson components in one place)
2. **Clearer Dependencies:** Feature folders show what depends on what
3. **Easier Navigation:** Developers find components by feature, not by type
4. **Reduced Merge Conflicts:** Different features can be worked on in parallel

### Architecture Decision: Feature-Based Organization

From [Architecture.md#Project Structure]:

**Directory Structure:**
```
SilverTongue/
├── App.razor                            # Root component
├── _Imports.razor                       # Global using statements
│
├── Components/                          # All UI components organized by feature
│   ├── Lessons/                         # Lesson display components
│   ├── Exercises/                       # Exercise type components
│   ├── Assessments/                     # Quiz/test components
│   └── Shared/                          # Reusable UI primitives (buttons, cards, etc.)
│
├── Services/                            # Business logic services
│   ├── LocalStorageService.cs
│   ├── ProgressService.cs
│   └── BookmarkService.cs
│
├── Models/                              # Data models
│   ├── ProgressData.cs
│   ├── Lesson.cs
│   ├── Exercise.cs
│   └── (other models)
│
├── Data/                                # Static AI-generated content
│   ├── LessonData.cs
│   ├── ExerciseData.cs
│   └── VocabularyData.cs
│
├── Layout/                              # Existing - DO NOT MOVE
│   ├── MainLayout.razor
│   └── NavMenu.razor
│
├── Pages/                               # Existing - DO NOT MOVE
│   ├── Home.razor
│   ├── Counter.razor
│   └── Weather.razor
│
├── Properties/                          # Configuration
└── wwwroot/                             # Static assets
```

**Feature Organization Rules:**
- **Lessons**: All lesson display components → `/Components/Lessons`
- **Exercises**: All exercise type components → `/Components/Exercises`
- **Assessments**: All quiz/test components → `/Components/Assessments`
- **Shared**: Only reusable UI primitives (buttons, inputs, cards) - no domain logic
- **Services**: All services at root `/Services` level (not nested)
- **Models**: All data models at root `/Models` level (not nested)
- **Data**: Static content classes at root `/Data` level

### Current Project Structure

**Existing Directories (from Story 1.1):**
```
SilverTongue/
├── Layout/              # MainLayout.razor, NavMenu.razor (+ .css files)
├── Pages/               # Home.razor, Counter.razor, Weather.razor, NotFound.razor
├── Properties/          # launchSettings.json
├── wwwroot/            # Static assets (css/, index.html, favicon.png)
├── App.razor
├── _Imports.razor
├── Program.cs
└── SilverTongue.csproj
```

**Important Notes:**
- **Layout/** folder remains (do NOT move to Components/Shared yet)
- **Pages/** folder remains (sample pages will be replaced in future stories)
- .NET 10 uses "Layout" folder instead of "Shared" for layouts
- This is intentional and correct per .NET 10 template conventions

### Directories to Create (This Story)

**New Directories (all empty for now):**
1. `/Components/` - Root for all feature-based components
2. `/Components/Lessons/` - Future home of lesson display components
3. `/Components/Exercises/` - Future home of exercise components
4. `/Components/Assessments/` - Future home of quiz/assessment components
5. `/Components/Shared/` - Future home of shared UI primitives
6. `/Services/` - Future home of business logic services
7. `/Models/` - Future home of data models
8. `/Data/` - Future home of static content classes

**Total:** 7 new directories (all empty)

### What This Story Does NOT Do

❌ **DO NOT move existing files** - Layout/ and Pages/ stay where they are
❌ **DO NOT create any .cs or .razor files** - Only create directories
❌ **DO NOT delete template files** - Sample pages remain for now
❌ **DO NOT modify _Imports.razor** - Namespace updates come in Story 1.4
❌ **DO NOT add .gitkeep files** - Empty directories are fine in Git

**Why?**
- This story establishes structure only
- Story 1.4 will create Models
- Story 1.5+ will create Services
- Story 1.8 will create Data classes
- Future stories will gradually populate Components/ as features are built

### Directory Creation Commands

**Windows/Git Bash:**
```bash
cd C:\src\repos\github\SilverTongue\SilverTongue
mkdir -p Components/Lessons
mkdir -p Components/Exercises
mkdir -p Components/Assessments
mkdir -p Components/Shared
mkdir Services
mkdir Models
mkdir Data
```

**Verification:**
```bash
# List all directories (excluding bin, obj, wwwroot internals)
find . -maxdepth 2 -type d ! -path "./bin*" ! -path "./obj*" ! -path "./wwwroot/*" | sort
```

**Expected Output:**
```
.
./Components
./Components/Assessments
./Components/Exercises
./Components/Lessons
./Components/Shared
./Data
./Layout
./Models
./Pages
./Properties
./Services
./wwwroot
```

### Testing Requirements

**Build Validation:**
```bash
cd C:\src\repos\github\SilverTongue\SilverTongue
dotnet build
```
- Must build successfully with 0 errors
- Empty directories do not affect build
- No warnings expected

**Structure Validation:**
- Verify all 7 new directories exist
- Verify existing Layout/ and Pages/ folders remain
- Verify all folders are empty (no files created yet)

### What NOT to Do

1. **DO NOT move Layout/ contents to Components/Shared** - Layout stays separate per .NET 10 conventions
2. **DO NOT move Pages/ contents to Components/** - Pages will be replaced, not moved
3. **DO NOT create placeholder files** - Directories remain empty until future stories
4. **DO NOT modify any existing files** - This is directory creation only
5. **DO NOT worry about Git** - Git will track these directories when files are added later

### Expected Result

After this story:
- ✅ 7 new empty directories created
- ✅ Project structure ready for feature-based development
- ✅ Build still succeeds (empty directories don't affect compilation)
- ✅ Existing Layout/ and Pages/ folders remain untouched
- ✅ No functionality changes (purely structural)

### Next Story Context

**Story 1.4: Create Core Data Models**
- Will populate `/Models/` directory with data models
- Models: ProgressData, Lesson, Exercise, QuizResult, Assessment, ErrorInfo
- Depends on clean Models/ directory from this story

**Story 1.5: Implement LocalStorage Service**
- Will populate `/Services/` directory with LocalStorageService
- Depends on Models from Story 1.4
- Depends on clean Services/ directory from this story

### References

- [Source: Architecture.md#Project Structure] - Complete directory structure
- [Source: Architecture.md#Feature Organization Rules] - Organization principles
- [Source: Story 1.2 Completion Notes] - Current state of project
- [Source: Epics.md#Story 1.3] - Story requirements and acceptance criteria

### Critical Success Factors

✅ **Must Have:**
1. All 7 new directories created
2. Directories are empty (no files created)
3. Existing Layout/ and Pages/ folders remain untouched
4. Project builds successfully with no errors
5. Directory structure matches architecture specification

❌ **Must Avoid:**
1. Moving or deleting existing files
2. Creating placeholder files in new directories
3. Modifying _Imports.razor or other existing files
4. Changing Layout/ or Pages/ folder structure
5. Adding any .cs or .razor files (comes in future stories)

### Implementation Time Estimate

**Expected Duration:** 2-5 minutes
- Create directories: 1-2 minutes
- Verify structure: 1 minute
- Build validation: 1-2 minutes

**Complexity:** Very Low (mkdir commands only)

## Dev Agent Record

### Agent Model Used

Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debug logs required - straightforward directory creation with successful build verification.

### Completion Notes

✅ **All tasks completed successfully**

**Implementation Summary:**
- [x] 7 new directories created
- [x] All directories verified empty
- [x] Build validation passed
- [x] Existing folders untouched
- [x] Ready for Story 1.4

**Directory Structure Created:**
- Created `/Components/` root directory with 4 feature subdirectories:
  - `/Components/Lessons/` - Future home of lesson display components
  - `/Components/Exercises/` - Future home of exercise components
  - `/Components/Assessments/` - Future home of quiz/assessment components
  - `/Components/Shared/` - Future home of shared UI primitives
- Created `/Services/` - Future home of business logic services
- Created `/Models/` - Future home of data models
- Created `/Data/` - Future home of static AI-generated content classes

**Verification Results:**
- Directory verification successful: All 7 directories confirmed via `find` command
- Existing directories preserved: Layout/, Pages/, Properties/, wwwroot/ remain untouched
- Build validation: `dotnet build` succeeded with 0 warnings, 0 errors
- Build time: 2.46 seconds (consistent with previous builds)

**Architecture Compliance:**
- Feature-based organization established per Architecture.md specifications
- No files created (directories remain empty as intended)
- No modifications to existing code or configuration files
- Project structure now ready for Story 1.4 (Create Core Data Models)

### Files Created/Modified

**Directories Created:**
- SilverTongue/Components/ (directory)
- SilverTongue/Components/Lessons/ (directory)
- SilverTongue/Components/Exercises/ (directory)
- SilverTongue/Components/Assessments/ (directory)
- SilverTongue/Components/Shared/ (directory)
- SilverTongue/Services/ (directory)
- SilverTongue/Models/ (directory)
- SilverTongue/Data/ (directory)

**Modified Files:**
- None (only directory structure created)
