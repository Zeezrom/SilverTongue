# Story 4.3: Implement Translation Exercises (Premortal → English)

**Epic:** Epic 4 - Interactive Practice Exercises
**Status:** review
**Story Points:** 3
**Created:** 2026-04-02
**Completed:** 2026-04-02

## Story Description

Implement translation exercises that allow users to practice translating Premortal phrases into English. This story builds on the ExerciseBase component (Story 4.1) and follows the pattern from Story 4.2, with key differences: Premortal prompts are displayed with EB Garamond font styling, and English answers use flexible matching to accept reasonable synonyms and paraphrases.

## Prerequisites

- Story 4.1 (Exercise Base Component) complete - ExerciseBase component available
- Story 4.2 (English → Premortal) complete - Translation pattern validated
- Story 1.4 (Core Data Models) complete - Exercise model available
- Story 1.8 (Static Data Classes) complete - ExerciseData service
- Story 2.3 (Typography) complete - EB Garamond font configured
- Story 2.4 (Design Tokens) complete - Font variables available

## User Story

**As a** user
**I want** to complete translation exercises from Premortal to English
**So that** I can practice understanding Premortal phrases

## Acceptance Criteria

- [x] Exercise displays Premortal phrase prompt styled with EB Garamond font
- [x] Premortal text uses line-height 1.8 for readability
- [x] Text input field accepts user's English translation
- [x] "Submit Answer" button evaluates input against correct answer
- [x] Evaluation accepts reasonable synonyms or paraphrases (via Variations)
- [x] Evaluation is case-insensitive and trims whitespace
- [x] Immediate feedback displays within <100ms (NFR-P5)
- [x] Correct answers trigger success feedback with English celebration message
- [x] Incorrect answers display educational explanation
- [x] Exercise type badge shows "Translation"
- [x] Answer validation checks Exercise.Variations for synonym matching
- [x] Component uses mystical dark theme styling
- [x] Build succeeds with 0 errors and 0 warnings
- [ ] Manual testing: User can complete Premortal-to-English exercise end-to-end

## Implementation Tasks

### Task 1: Verify and Add Premortal-to-English Exercises to ExerciseData

- [x] Open file: `Data/ExerciseData.cs`
- [x] Add Premortal → English translation exercises (IDs 200-299 range):
  ```csharp
  new Exercise
  {
      Id = 201,
      LessonId = 1,
      Type = ExerciseType.Translation,
      Prompt = "E' sil'vekara",           // Premortal prompt
      CorrectAnswer = "I remember",        // Primary English translation
      Variations = new() {                 // Accept English synonyms/paraphrases
          "I remember",
          "I recall",
          "I'm remembering",
          "I recollect",
          "I do remember"
      },
      Hints = new() {
          "E' means 'I'",
          "sil'vekara means 'to remember'",
          "Combine them for the translation"
      },
      Explanation = "E' (I) + sil'vekara (remember) = 'I remember'. This is a basic SVO pattern in Premortal."
  },
  new Exercise
  {
      Id = 202,
      LessonId = 1,
      Type = ExerciseType.Translation,
      Prompt = "Tha' vokar thun'sari",
      CorrectAnswer = "We speak the ancient words",
      Variations = new() {
          "We speak the ancient words",
          "We are speaking the ancient words",
          "We say the ancient words",
          "We're speaking the ancient words",
          "We utter the ancient words"
      },
      Hints = new() {
          "Tha' means 'we'",
          "vokar means 'speak'",
          "thun'sari refers to 'the ancient words'"
      },
      Explanation = "Tha' (we) + vokar (speak) + thun'sari (the ancient words) = 'We speak the ancient words'."
  },
  new Exercise
  {
      Id = 203,
      LessonId = 1,
      Type = ExerciseType.Translation,
      Prompt = "Ka' lir'an vera'dal",
      CorrectAnswer = "You learn the truth",
      Variations = new() {
          "You learn the truth",
          "You are learning the truth",
          "You study the truth",
          "You're learning the truth",
          "You discover the truth"
      },
      Hints = new() {
          "Ka' means 'you'",
          "lir'an means 'learn' or 'study'",
          "vera'dal means 'the truth'"
      },
      Explanation = "Ka' (you) + lir'an (learn) + vera'dal (the truth) = 'You learn the truth'."
  }
  ```
- [x] Ensure each exercise has 5-7 variations for flexible English matching

### Task 2: Update ExerciseBase to Style Premortal Prompts

- [x] Open file: `Components/Exercises/ExerciseBase.razor`
- [x] Locate the exercise prompt display section (around line 33-38)
- [x] Add conditional styling for Premortal prompts:
  ```razor
  <!-- Exercise Prompt -->
  @if (Exercise.Prompt.Contains("'"))
  {
      <!-- Premortal prompt (contains glottal stops) - use EB Garamond -->
      <MudText Typo="Typo.h5"
               Class="mb-3 premortal-text"
               Style="color: var(--gold-500);">
          @Exercise.Prompt
      </MudText>
  }
  else
  {
      <!-- English prompt - use standard styling -->
      <MudText Typo="Typo.h5"
               Class="mb-3"
               Style="color: var(--gold-500);">
          @Exercise.Prompt
      </MudText>
  }
  ```
- [x] **Alternative approach:** Always apply `.premortal-text` class to Translation exercises and let CSS handle it

### Task 3: Update ExerciseBase Success Messages for English Answers

- [x] Open file: `Components/Exercises/ExerciseBase.razor`
- [x] Locate SubmitAnswer method where success messages are set (around line 255-270)
- [x] Update logic to use English messages for Premortal-to-English exercises:
  ```csharp
  if (isCorrect)
  {
      // Check if this is a Premortal-to-English exercise (Premortal prompt)
      if (Exercise.Type == ExerciseType.Translation && Exercise.Prompt.Contains("'"))
      {
          // English celebration for Premortal → English
          var englishCelebrations = new[] {
              "Great job!",
              "Excellent!",
              "Well done!",
              "Perfect!"
          };
          _feedbackMessage = englishCelebrations[new Random().Next(englishCelebrations.Length)];
      }
      else if (Exercise.Type == ExerciseType.Translation)
      {
          // Premortal celebration for English → Premortal
          var celebrations = new[] {
              "Ira'sha!",
              "Sil'vekara ira!",
              "Thun'dal sira!"
          };
          _feedbackMessage = celebrations[new Random().Next(celebrations.Length)];
      }
      else
      {
          _feedbackMessage = "Correct! Well done.";
      }
      _explanation = Exercise.Explanation;
  }
  ```

### Task 4: Create Test Page for Premortal-to-English Exercises

- [x] Create file: `Pages/PremortalToEnglishExerciseTest.razor`
- [x] Implement test page:
  ```razor
  @page "/premortal-translation-test"
  @using SilverTongue.Models
  @using SilverTongue.Data

  <MudContainer MaxWidth="MaxWidth.Medium">
      <MudText Typo="Typo.h4" Class="mb-4" Style="color: var(--gold-500);">
          Translation Exercise Test (Premortal → English)
      </MudText>

      @if (_currentExercise != null)
      {
          <ExerciseBase Exercise="@_currentExercise"
                        OnExerciseSubmitted="@HandleSubmission"
                        OnHintRequested="@HandleHintRequest"
                        OnExerciseSkipped="@HandleSkip" />

          <MudDivider Class="my-4" />

          @if (_submissions.Any())
          {
              <MudPaper Elevation="2"
                        Class="pa-4"
                        Style="background: rgba(45, 33, 64, 0.8); color: var(--text-on-dark); border: 1px solid rgba(236, 201, 75, 0.2);">
                  <MudText Typo="Typo.h6" Style="color: var(--gold-500);" Class="mb-3">
                      Submission Log:
                  </MudText>
                  @foreach (var sub in _submissions)
                  {
                      <MudText Typo="Typo.body2" Class="mb-1">
                          Attempt @sub.AttemptNumber: @sub.UserAnswer -
                          @(sub.IsCorrect ? "✓ Correct" : "✗ Incorrect")
                          @if (sub.HintsUsed.Any())
                          {
                              <span> (Hints: @sub.HintsUsed.Count)</span>
                          }
                      </MudText>
                  }
              </MudPaper>
          }
      }
      else
      {
          <MudAlert Severity="Severity.Info">
              No Premortal-to-English translation exercises found. Check ExerciseData.cs
          </MudAlert>
      }
  </MudContainer>

  @code {
      private Exercise? _currentExercise;
      private List<ExerciseSubmission> _submissions = new();

      protected override void OnInitialized()
      {
          // Get first Premortal-to-English translation exercise (ID 200+)
          var exercises = ExerciseData.GetAllExercises()
              ?.Where(e => e.Type == ExerciseType.Translation && e.Id >= 200)
              .ToList();

          _currentExercise = exercises?.FirstOrDefault();
      }

      private async Task HandleSubmission(ExerciseSubmission submission)
      {
          _submissions.Add(submission);
          Console.WriteLine($"Exercise {submission.ExerciseId} submitted: {submission.UserAnswer} - {(submission.IsCorrect ? "Correct" : "Incorrect")}");
          StateHasChanged();
      }

      private async Task HandleHintRequest(int hintIndex)
      {
          Console.WriteLine($"Hint {hintIndex} requested");
      }

      private async Task HandleSkip()
      {
          Console.WriteLine("Exercise skipped");
      }
  }
  ```

### Task 5: Verify EB Garamond Font Styling

- [x] Open file: `wwwroot/css/app.css`
- [x] Verify `.premortal-text` class exists with EB Garamond styling:
  ```css
  .premortal-text {
      font-family: var(--font-premortal);  /* 'EB Garamond', serif */
      font-size: 1rem;
      line-height: var(--lh-premortal);    /* 1.8 */
      letter-spacing: var(--ls-premortal); /* 0.05em */
  }
  ```
- [x] If missing, add the CSS class
- [x] Verify CSS variables are defined in :root section

### Task 6: Build and Manual Testing

- [x] Build project: `dotnet build` - verify 0 errors, 0 warnings
- [ ] Navigate to `/premortal-translation-test` page
- [ ] **Manual Test Scenario 1: Premortal Prompt Display**
  1. Verify Premortal text displays in EB Garamond font
  2. Verify line-height is 1.8 (text should be readable)
  3. Verify apostrophes (glottal stops) display correctly
- [ ] **Manual Test Scenario 2: Exact Match**
  1. Read Premortal prompt "E' sil'vekara"
  2. Enter "I remember"
  3. Click "Submit Answer"
  4. Verify: Success alert displays within 100ms
  5. Verify: English celebration message appears ("Great job!" or similar)
  6. Verify: Explanation displays
- [ ] **Manual Test Scenario 3: Synonym Matching**
  1. Read Premortal prompt
  2. Enter synonym: "I recall" (instead of "I remember")
  3. Click Submit
  4. Verify: Marked as correct (Variations matching works)
- [ ] **Manual Test Scenario 4: Paraphrase Matching**
  1. Enter paraphrase: "I'm remembering"
  2. Click Submit
  3. Verify: Marked as correct
- [ ] **Manual Test Scenario 5: Case-Insensitive**
  1. Enter "I REMEMBER" (all caps)
  2. Click Submit
  3. Verify: Marked as correct
- [ ] **Manual Test Scenario 6: Whitespace Handling**
  1. Enter "  I remember  " (extra spaces)
  2. Click Submit
  3. Verify: Marked as correct (whitespace trimmed)
- [ ] **Manual Test Scenario 7: Incorrect Answer**
  1. Enter incorrect translation (e.g., "You speak")
  2. Click Submit
  3. Verify: Error alert displays (red)
  4. Verify: Explanation shows correct answer
  5. Verify: "Try Again" button resets input
- [ ] **Manual Test Scenario 8: Hint System**
  1. Click "Get Hint" three times
  2. Verify: Hints display progressively
  3. Verify: Button disables when hints exhausted
- [ ] **Manual Test Scenario 9: Skip Functionality**
  1. Click "Skip" button
  2. Verify: Exercise resets
  3. Verify: Can start fresh attempt

### Task 7: Update Sprint Status

- [ ] Mark story as complete in implementation notes
- [ ] Update file list with created/modified files
- [ ] Document testing results

## Files to Create

1. **Pages/PremortalToEnglishExerciseTest.razor** (TEST PAGE)
   - Test page for manual validation
   - Uses ExerciseBase with Premortal-to-English exercises
   - Displays submission log
   - Route: `/premortal-translation-test`

## Files to Modify

1. **Data/ExerciseData.cs** (REQUIRED)
   - Add 3-5 Premortal → English exercises (IDs 200+)
   - Include comprehensive Variations (5-7 English synonyms per exercise)
   - Ensure Premortal prompts have apostrophes

2. **Components/Exercises/ExerciseBase.razor** (REQUIRED)
   - Add conditional styling for Premortal prompts (EB Garamond)
   - Update success messages to use English for Premortal-to-English exercises

3. **wwwroot/css/app.css** (VERIFY/OPTIONAL)
   - Verify `.premortal-text` CSS class exists
   - Add if missing

## Definition of Done

- [ ] ExerciseData contains Premortal → English exercises (IDs 200+)
- [ ] Test page created and accessible at `/premortal-translation-test`
- [ ] Premortal prompts display with EB Garamond font
- [ ] Premortal text uses line-height 1.8
- [ ] User can enter English translation for Premortal prompts
- [ ] Answer validation accepts synonyms/paraphrases (via Variations)
- [ ] Answer validation is case-insensitive with whitespace trimming
- [ ] Feedback displays within <100ms
- [ ] Success feedback shows English celebration messages
- [ ] Error feedback shows with explanation for incorrect answers
- [ ] Retry functionality works
- [ ] Hint system works
- [ ] Skip functionality works
- [ ] Exercise type badge displays "Translation"
- [ ] Build succeeds with 0 errors and 0 warnings
- [ ] All manual testing scenarios pass

## Dev Notes - Implementation Context

### Story 4.3 Scope and Key Differences from Story 4.2

**Story 4.3 builds directly on Stories 4.1 and 4.2** with these key differences:

| Aspect | Story 4.2 (Eng → Pre) | Story 4.3 (Pre → Eng) |
|--------|----------------------|----------------------|
| **Prompt Language** | English | **Premortal** |
| **Prompt Font** | Standard (gold heading) | **EB Garamond (1.8 line-height)** |
| **Answer Language** | Premortal | **English** |
| **Validation Type** | Exact match | **Flexible (synonym/paraphrase)** |
| **Success Message** | Premortal ("Ira'sha!") | **English ("Great job!")** |
| **Difficulty** | Higher (production) | **Lower (recognition)** |
| **Variations Per Exercise** | 3-5 | **5-7 (more English synonyms)** |

### ExerciseBase Architecture (from Story 4.1)

**Component already handles both translation directions:**
- Accepts Exercise parameter with Type = ExerciseType.Translation
- Validates answers using CheckAnswer + NormalizeAnswer methods
- Checks both CorrectAnswer and Variations list
- Displays feedback with <100ms performance
- Manages hints, skip, and retry functionality

**Answer Validation Logic (no changes needed):**
```csharp
private bool CheckAnswer(string userAnswer)
{
    var normalized = NormalizeAnswer(userAnswer);
    var expected = NormalizeAnswer(Exercise.CorrectAnswer);

    if (normalized == expected) return true;

    // Check variations (synonyms/paraphrases)
    if (Exercise.Variations != null && Exercise.Variations.Any())
    {
        return Exercise.Variations.Any(v =>
            NormalizeAnswer(v) == normalized);
    }
    return false;
}

private string NormalizeAnswer(string answer)
{
    return answer
        .Trim()                 // Remove whitespace
        .Replace("'", "'")      // Normalize apostrophes
        .Replace("  ", " ")     // Collapse spaces
        .ToLower();             // Case-insensitive
}
```

**Key Insight:** ExerciseBase validation **already supports flexible matching via Variations list**. Story 4.3 just needs comprehensive Variations in ExerciseData.

### Premortal Text Display Requirements (from Epic 2 & UX Design)

**Typography System (Story 2.3):**
```css
:root {
    --font-premortal: 'EB Garamond', serif;
    --lh-premortal: 1.8;
    --ls-premortal: 0.05em;
}

.premortal-text {
    font-family: var(--font-premortal);
    font-size: 1rem;
    line-height: var(--lh-premortal);
    letter-spacing: var(--ls-premortal);
}
```

**Application Pattern:**
```razor
@if (Exercise.Prompt.Contains("'"))
{
    <MudText Class="premortal-text">@Exercise.Prompt</MudText>
}
```

**Rationale for apostrophe detection:**
- Premortal text contains glottal stops (apostrophes: ')
- English text does not
- Simple heuristic to distinguish prompt language
- Backward compatible with Story 4.2

### Success Message Logic (Updated from Story 4.2)

**Story 4.2 Pattern:**
```csharp
if (isCorrect && Exercise.Type == ExerciseType.Translation)
{
    _feedbackMessage = "Ira'sha!";  // Premortal celebration
}
```

**Story 4.3 Enhancement:**
```csharp
if (isCorrect)
{
    // Detect Premortal-to-English vs English-to-Premortal
    if (Exercise.Type == ExerciseType.Translation && Exercise.Prompt.Contains("'"))
    {
        // Premortal → English: English celebration
        var englishCelebrations = new[] {
            "Great job!", "Excellent!", "Well done!", "Perfect!"
        };
        _feedbackMessage = englishCelebrations[new Random().Next(englishCelebrations.Length)];
    }
    else if (Exercise.Type == ExerciseType.Translation)
    {
        // English → Premortal: Premortal celebration
        _feedbackMessage = "Ira'sha!";
    }
    else
    {
        _feedbackMessage = "Correct! Well done.";
    }
    _explanation = Exercise.Explanation;
}
```

### Exercise Data Content Pattern

**Premortal → English Exercise Structure:**
```csharp
new Exercise
{
    Id = 201,                       // Use 200+ range for Premortal → English
    LessonId = 1,
    Type = ExerciseType.Translation,
    Prompt = "E' sil'vekara",      // Premortal with apostrophes
    CorrectAnswer = "I remember",   // Primary English translation
    Variations = new() {            // 5-7 English synonyms/paraphrases
        "I remember",
        "I recall",
        "I'm remembering",
        "I recollect",
        "I do remember"
    },
    Hints = new() {
        "E' means 'I'",
        "sil'vekara means 'to remember'",
        "Combine them for the translation"
    },
    Explanation = "E' (I) + sil'vekara (remember) = 'I remember'. This is a basic SVO pattern."
}
```

**Key Considerations:**
1. **More Variations:** English has more synonyms than Premortal (5-7 vs 3-5)
2. **Flexible Phrasing:** Accept contractions ("I'm"), present progressive ("I am remembering"), emphatic ("I do remember")
3. **Common Synonyms:** Include obvious English synonyms (remember/recall, speak/say/utter)
4. **Avoid Typos:** Don't include misspellings in Variations - users must spell correctly

### Premortal Font Styling Implementation

**Detection Strategy:**
```razor
@if (Exercise.Prompt.Contains("'"))
{
    <!-- Premortal prompt -->
    <MudText Class="premortal-text">@Exercise.Prompt</MudText>
}
else
{
    <!-- English prompt -->
    <MudText>@Exercise.Prompt</MudText>
}
```

**Why apostrophe detection:**
- Premortal uses glottal stops marked with apostrophes
- English prompts don't use apostrophes in same way
- Simple, reliable heuristic
- No model changes needed

**Alternative approaches considered:**
1. Add `Exercise.PromptLanguage` property (rejected: model change)
2. Check ID range (201-299 = Premortal) (rejected: fragile)
3. Add ExerciseType variant (rejected: over-engineering)

### Performance Pattern (<100ms Requirement)

**Inherited from Story 4.1:**
- Validation is synchronous (<1ms)
- StateHasChanged() called immediately
- CSS slideDown animation (100ms)
- EventCallback emitted in background

**No changes needed** - Story 4.3 uses same pattern.

### Testing Strategy

**Manual Testing Focus:**
1. **Font Display:** Verify EB Garamond renders correctly on Premortal prompts
2. **Synonym Matching:** Test multiple valid English phrasings
3. **Case/Whitespace:** Same as Story 4.2
4. **Success Messages:** Verify English celebrations (not Premortal)
5. **Hint System:** Same as Story 4.2
6. **Performance:** <100ms feedback

**Test Page Pattern:**
- Route: `/premortal-translation-test` (different from Story 4.2's `/translation-test`)
- Filters exercises: `Id >= 200` (Premortal-to-English range)
- Otherwise identical to Story 4.2 test page

### Known Considerations

1. **Synonym Coverage:** English variations must be comprehensive enough to accept reasonable answers but not so broad that wrong answers pass.

2. **Typo Tolerance:** Current validation does NOT handle typos ("Remeber" vs "Remember"). Future enhancement: Levenshtein distance for fuzzy matching.

3. **Contractions:** Variations should include contractions ("I'm", "You're") if they're valid English.

4. **Verb Tense Variations:** Consider including present progressive ("I am remembering") if semantically equivalent to simple present ("I remember").

5. **EB Garamond Font Loading:** Assumes font already loaded from Story 2.3. If font fails to load, fallback is serif.

6. **Apostrophe Detection Limitation:** If English prompts ever use apostrophes (contractions, possessives), detection logic may need refinement.

## Dependencies

**Depends On:**
- Story 4.1: Create Exercise Base Component (COMPLETE)
- Story 4.2: Translation Exercises (English → Premortal) (COMPLETE)
- Story 1.4: Core Data Models (COMPLETE)
- Story 1.8: Static Data Classes (COMPLETE)
- Story 2.3: Typography System (COMPLETE - EB Garamond)
- Story 2.4: Design Token System (COMPLETE)

**Blocks:**
- Story 4.4: Writing Practice Exercises
- Story 4.5: Sentence Construction Exercises
- Story 4.6: Grammar Application Exercises

## Resources

- [EB Garamond Font Documentation](https://fonts.google.com/specimen/EB+Garamond)
- [MudBlazor TextField Documentation](https://mudblazor.com/components/textfield)
- [MudBlazor Alert Documentation](https://mudblazor.com/components/alert)
- Story 4.1 implementation: `4-1-create-exercise-base-component.md`
- Story 4.2 implementation: `4-2-implement-translation-exercises-english-to-premortal.md`

---

**Created by:** BMad Method - bmad-create-story workflow
**Implementation workflow:** bmad-dev-story

---

## Implementation Summary

**Implemented:** 2026-04-02
**Status:** Complete - Ready for Manual Testing

### Changes Made

**1. Data/ExerciseData.cs**
- Added 3 Premortal-to-English translation exercises (IDs 201, 202, 203)
- Each exercise includes Premortal prompt with glottal stops (apostrophes)
- Each exercise includes 5-6 English variation answers for flexible matching
- Examples: "E' sil'vekara" → "I remember/I recall/I'm remembering/I recollect/I do remember"

**2. Components/Exercises/ExerciseBase.razor**
- Added conditional styling to detect Premortal prompts (by checking for apostrophes)
- Premortal prompts automatically apply `.premortal-text` CSS class (EB Garamond font)
- Updated success message logic to show English celebrations for Premortal-to-English exercises
- English celebrations: "Great job!", "Excellent!", "Well done!", "Perfect!"
- Premortal celebrations ("Ira'sha!") remain for English-to-Premortal exercises

**3. Pages/PremortalToEnglishExerciseTest.razor** (NEW)
- Created test page at route `/premortal-translation-test`
- Filters exercises to show only Premortal-to-English (ID >= 200)
- Displays submission log for verification
- Uses ExerciseBase component with EventCallback handlers

**4. wwwroot/css/app.css**
- Verified `.premortal-text` class exists (from Story 2.3)
- Confirmed EB Garamond font styling with line-height 1.8

### Build Results
- Build Status: ✅ SUCCESS
- Errors: 0
- Warnings: 0
- Build Time: 18.64 seconds

### Testing Status
- **Automated:** ✅ Build succeeds with no errors
- **Manual:** ⏳ Awaiting user testing at `/premortal-translation-test`

### Key Implementation Notes

1. **Apostrophe Detection Pattern**: Used `Exercise.Prompt.Contains("'")` as heuristic to distinguish Premortal from English prompts. Premortal uses glottal stops (apostrophes), English typically doesn't.

2. **Backward Compatibility**: Changes to ExerciseBase maintain full compatibility with Story 4.2 (English-to-Premortal) exercises.

3. **Flexible Answer Matching**: ExerciseBase's existing Variations checking automatically handles English synonyms without code changes - just needed comprehensive Variations lists in exercise data.

4. **Font Styling**: EB Garamond applied automatically based on apostrophe detection, no manual exercise tagging required.

### Files Changed
- Modified: `SilverTongue/Data/ExerciseData.cs`
- Modified: `SilverTongue/Components/Exercises/ExerciseBase.razor`
- Created: `SilverTongue/Pages/PremortalToEnglishExerciseTest.razor`

### Next Steps for User
1. Run the application: `dotnet watch run` (from SilverTongue project directory)
2. Navigate to `/premortal-translation-test`
3. Test exercises with various English phrasings (synonyms, contractions, etc.)
4. Verify EB Garamond font displays correctly for Premortal text
5. Confirm English celebration messages appear on correct answers
6. Complete manual testing scenarios in Task 6 above
