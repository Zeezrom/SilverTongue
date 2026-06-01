# Story 7.1: Implement Automatic Progress Saving

Status: ready-for-dev

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a user,
I want my progress to be automatically saved after every exercise completion,
so that I never lose my learning progress.

## Acceptance Criteria

1. **Given** I complete any exercise, quiz, or lesson activity
   **When** the activity completion is recorded in ProgressData
   **Then** ProgressService.SaveProgressAsync is automatically invoked

2. **And** progress is saved to LocalStorage within 50ms (imperceptible per NFR-P6)

3. **And** the save operation uses LocalStorageService with error handling

4. **And** if save fails with a critical error (quota exceeded, storage unavailable), a notification is displayed to the user

5. **And** the save operation does not block UI interactions

6. **And** the save operation is idempotent (saving same data multiple times is safe)

7. **And** no explicit "Save" button is required (fully automatic)

8. **And** auto-save implements debouncing to prevent excessive saves (minimum 30-second interval)

9. **And** auto-save skips saves if no changes have been made since last save

10. **And** a visual indicator shows "Last saved: X minutes ago" status

## Tasks / Subtasks

### Task 1: Create AutoSaveService Foundation (AC: #1, #2, #5)

- [ ] Create file: `Services/AutoSaveService.cs`
- [ ] Add using directives:
  - [ ] `using System.Threading`
  - [ ] `using Microsoft.Extensions.Logging`
  - [ ] `using SilverTongue.Models`
- [ ] Implement IAsyncDisposable interface for timer cleanup
- [ ] Add constructor with dependencies:
  - [ ] `ILogger<AutoSaveService> logger`
  - [ ] `ProgressService progressService`
- [ ] Add private fields:
  - [ ] `private Timer? _autoSaveTimer`
  - [ ] `private DateTime _lastSaveTime = DateTime.MinValue`
  - [ ] `private int _consecutiveFailures = 0`
  - [ ] `private const int AutoSaveIntervalSeconds = 30`
  - [ ] `private const int MinimumSaveIntervalSeconds = 30`
  - [ ] `private ProgressData? _progressData`
- [ ] Add configuration constant for save interval

### Task 2: Implement Timer-Based Auto-Save Logic (AC: #1, #8, #9)

- [ ] Create `StartAutoSave(ProgressData progress)` method:
  - [ ] Store reference to ProgressData
  - [ ] Create Timer with 30-second interval
  - [ ] Timer callback: `async _ => await PerformAutoSaveAsync()`
  - [ ] Handle timer creation errors with try-catch
- [ ] Create `StopAutoSave()` method:
  - [ ] Dispose existing timer if not null
  - [ ] Set timer to null
- [ ] Create `PerformAutoSaveAsync()` private method:
  - [ ] Check if ProgressData reference is null (skip if null)
  - [ ] Implement debouncing logic (check `LastUpdated` timestamp)
  - [ ] Skip save if no changes since last save
  - [ ] Skip save if saved too recently (< 30 seconds)
  - [ ] Call ProgressService.SaveProgressAsync
  - [ ] Update `_lastSaveTime` on successful save
  - [ ] Handle errors (increment `_consecutiveFailures` counter)

### Task 3: Implement Change Detection and Debouncing (AC: #8, #9)

- [ ] Create `HasChanges()` private method:
  - [ ] Compare `_progressData.LastUpdated` with `_lastSaveTime`
  - [ ] Return true if `LastUpdated` is newer than `_lastSaveTime`
  - [ ] Return false if no changes detected
- [ ] Create `ShouldDebounce()` private method:
  - [ ] Calculate time since last save: `DateTime.UtcNow - _lastSaveTime`
  - [ ] Return true if less than MinimumSaveIntervalSeconds
  - [ ] Return false if enough time has passed
- [ ] Add logging for skip conditions:
  - [ ] Log when save skipped due to no changes
  - [ ] Log when save skipped due to debouncing
  - [ ] Log when save is performed

### Task 4: Implement Error Handling and Critical Error Detection (AC: #3, #4)

- [ ] Create `HandleSaveErrorAsync(bool success)` private method:
  - [ ] Increment `_consecutiveFailures` if save failed
  - [ ] Reset `_consecutiveFailures` to 0 if save succeeded
  - [ ] Check if `_consecutiveFailures >= 3`:
    - [ ] Log warning about repeated save failures
    - [ ] Return indication that bookmark export should be suggested
  - [ ] Return success status
- [ ] Add error logging with categorization:
  - [ ] Log.Information for successful saves
  - [ ] Log.Warning for transient failures
  - [ ] Log.Error for critical failures (quota, storage unavailable)
- [ ] Note: Critical error notifications will be handled in Task 6 (UI integration)

### Task 5: Implement Graceful Disposal (AC: #5)

- [ ] Implement `DisposeAsync()` method:
  - [ ] Perform final save attempt before disposal
  - [ ] Call StopAutoSave() to dispose timer
  - [ ] Set ProgressData reference to null
  - [ ] Log disposal completion
- [ ] Add try-catch around final save:
  - [ ] Log if final save fails but don't throw
  - [ ] Ensure timer disposal happens even if save fails

### Task 6: Integrate AutoSaveService in App.razor (AC: #1, #4, #10)

- [ ] Update `App.razor` to inject AutoSaveService:
  - [ ] Add `@inject AutoSaveService AutoSaveService` directive
- [ ] Add state variable: `private string _lastSavedStatus = "Never saved"`
- [ ] Modify `OnInitializedAsync()`:
  - [ ] Call `AutoSaveService.StartAutoSave(_progress)` after loading progress
  - [ ] Handle startup errors with try-catch
- [ ] Create `UpdateLastSavedStatus()` method:
  - [ ] Calculate time since last save
  - [ ] Format as "Last saved: X minutes ago" or "Last saved: moments ago"
  - [ ] Update `_lastSavedStatus` state variable
  - [ ] Call `StateHasChanged()`
- [ ] Create timer to update status display every 60 seconds
- [ ] Implement `IAsyncDisposable` in App.razor:
  - [ ] Call `await AutoSaveService.DisposeAsync()` in DisposeAsync
  - [ ] Dispose status update timer

### Task 7: Add Visual Indicator Component (AC: #10)

- [ ] Add status display in MainLayout.razor:
  - [ ] Place in footer or unobtrusive location
  - [ ] Style: subtle, small text, low opacity
  - [ ] Format: "Last saved: X minutes ago"
  - [ ] Use MudText with Style="opacity: 0.6; font-size: 0.875rem;"
- [ ] Add cascading parameter to receive last saved status:
  - [ ] App.razor cascades `_lastSavedStatus` to MainLayout
  - [ ] MainLayout displays status
- [ ] Add icon indicator:
  - [ ] Green checkmark icon when recently saved (< 1 minute)
  - [ ] Yellow warning icon when save is overdue (> 2 minutes)
  - [ ] Red error icon if multiple save failures detected

### Task 8: Implement Critical Error Notification (AC: #4)

- [ ] Create `NotifyCriticalSaveError(string message)` method in App.razor:
  - [ ] Use MudSnackbar for persistent notification
  - [ ] Severity: Error
  - [ ] Include "Export Bookmark" action button
  - [ ] Notification should not auto-dismiss
- [ ] Add event or callback from AutoSaveService to App.razor:
  - [ ] Pass critical error messages to App for display
  - [ ] Use Action<string> callback property on AutoSaveService
  - [ ] App.razor provides `NotifyCriticalSaveError` as callback
- [ ] Handle specific critical errors:
  - [ ] "Storage quota exceeded. Export bookmark to save progress."
  - [ ] "LocalStorage is unavailable. Progress cannot be saved."
  - [ ] Include clickable action to navigate to bookmark export

### Task 9: Register AutoSaveService in Program.cs (AC: #1)

- [ ] Open `Program.cs`
- [ ] Add AutoSaveService registration:
  - [ ] `builder.Services.AddScoped<AutoSaveService>();`
  - [ ] Use Scoped lifetime (tied to user session)
- [ ] Verify ProgressService is already registered (from Story 1.6)
- [ ] Verify LocalStorageService is already registered (from Story 1.5)

### Task 10: Add Auto-Save Event Hooks to Exercise Components (AC: #1)

- [ ] Identify exercise completion points in existing components:
  - [ ] Quiz.razor - already saves manually (verify still works)
  - [ ] VocabularyTest.razor - already saves manually (verify still works)
  - [ ] GrammarTest.razor - already saves manually (verify still works)
  - [ ] Certification.razor - already saves manually (verify still works)
- [ ] Note: Exercise components don't currently call save
  - [ ] This is intentional - auto-save timer handles all saves
  - [ ] Manual saves in tests/quizzes serve as immediate backup
  - [ ] Auto-save provides additional safety net
- [ ] Document that future exercise components don't need explicit saves
  - [ ] Auto-save timer catches all ProgressData changes automatically
  - [ ] Components just update ProgressData via cascading parameters

### Task 11: Implement Browser Lifecycle Hooks (AC: #1, #6)

- [ ] Add `beforeunload` event handler in App.razor:
  - [ ] Use JSInterop to register event listener
  - [ ] Handler: perform final synchronous save attempt
  - [ ] Note: Can't use async in beforeunload (browser limitation)
- [ ] Create `PerformFinalSaveBeforeUnload()` method:
  - [ ] Check if changes exist
  - [ ] Call ProgressService.SaveProgressAsync without await
  - [ ] Log final save attempt
- [ ] Add Page Visibility API integration (optional):
  - [ ] Pause auto-save timer when tab hidden
  - [ ] Resume auto-save timer when tab visible
  - [ ] Reduces unnecessary background work

### Task 12: Add Comprehensive Logging (AC: #2, #3)

- [ ] Add log statements for all save operations:
  - [ ] Log.Debug: Timer tick, change detection checks
  - [ ] Log.Information: Successful saves with duration
  - [ ] Log.Warning: Skipped saves (no changes, debouncing)
  - [ ] Log.Error: Failed saves with error details
- [ ] Log performance metrics:
  - [ ] Measure save operation duration with Stopwatch
  - [ ] Log if save exceeds 50ms threshold
  - [ ] Include duration in log message
- [ ] Add structured logging properties:
  - [ ] SaveDurationMs: milliseconds to complete save
  - [ ] ConsecutiveFailures: current failure count
  - [ ] LastSaveTime: timestamp of last successful save

### Task 13: Update ProgressData Model (AC: #9)

- [ ] Verify ProgressData.LastUpdated exists:
  - [ ] Already implemented in Story 1.4
  - [ ] Automatically updated by LocalStorageService.SaveProgressAsync
- [ ] Document that LastUpdated is used for change detection
- [ ] No model changes needed (existing property sufficient)

### Task 14: Test and Validate Implementation (AC: All)

- [ ] Build verification:
  - [ ] Run `dotnet build`
  - [ ] Expected: 0 errors, 0 warnings
- [ ] Manual testing:
  - [ ] Complete an exercise, wait 30 seconds, verify auto-save triggers
  - [ ] Check browser console for auto-save logs
  - [ ] Verify "Last saved" status updates in UI
  - [ ] Make multiple changes rapidly, verify debouncing (only 1 save)
  - [ ] Refresh page, verify progress persists
  - [ ] Test with LocalStorage disabled (browser settings)
  - [ ] Verify critical error notification displays
- [ ] Performance testing:
  - [ ] Measure save operation duration (should be < 50ms)
  - [ ] Verify no UI blocking during saves
  - [ ] Test with large ProgressData (many completed lessons/quizzes)
- [ ] Error scenario testing:
  - [ ] Simulate quota exceeded (fill LocalStorage with dummy data)
  - [ ] Verify critical error notification with "Export Bookmark" action
  - [ ] Simulate storage unavailable (disable LocalStorage in browser)
  - [ ] Verify graceful degradation
- [ ] Browser lifecycle testing:
  - [ ] Close tab, reopen, verify final save occurred
  - [ ] Switch tabs, verify auto-save continues in background
  - [ ] Test page visibility API (if implemented)

### Task 15: Documentation and Cleanup

- [ ] Add XML doc comments to AutoSaveService public methods
- [ ] Document auto-save configuration (interval, debouncing)
- [ ] Add code comments explaining change detection logic
- [ ] Document error handling strategy (silent vs. critical errors)
- [ ] Note integration points for future components

## Dev Notes

### CRITICAL CONTEXT FROM STORIES 1.5 & 1.6

**Current Progress Saving Pattern (MANUAL ONLY):**
- Progress is currently saved manually in 5 locations:
  1. App.razor - HandleProgressChanged (cascading callback)
  2. Quiz.razor - after quiz completion
  3. VocabularyTest.razor - after test completion
  4. GrammarTest.razor - after test completion
  5. Certification.razor - when certification awarded
- **Gap:** Exercise components don't save progress yet
- **Gap:** No automatic time-based saves between user actions
- **Gap:** No debouncing for rapid user actions

**Existing Services (from Stories 1.5 & 1.6):**
```csharp
// LocalStorageService.cs (Story 1.5)
public async Task<(bool success, ErrorInfo? error)> SaveProgressAsync(ProgressData data)
{
    // Automatically updates data.LastUpdated = DateTime.UtcNow
    // Returns tuple for error handling (no exceptions)
    // Storage key: "silvertongue_progress"
    // JSON format: camelCase, compact (no indentation)
}

// ProgressService.cs (Story 1.6)
public async Task<bool> SaveProgressAsync(ProgressData data)
{
    // Simplified wrapper - returns bool only
    // Calls LocalStorageService.SaveProgressAsync internally
    // No error details - just success/failure
}
```

**Performance Baseline:**
- LocalStorage save operations: typically < 10ms
- Well within 50ms requirement (NFR-P6)
- JSON serialization is fast (compact format)
- No performance concerns with current architecture

**Error Handling Pattern:**
- LocalStorageService uses tuple returns: `(bool success, ErrorInfo? error)`
- ProgressService simplifies to `bool` return
- Three error types: Warning, Error, Critical
- Critical errors: QuotaExceededError, LocalStorage unavailable
- Transient errors: Generic failures (should retry)

**Graceful Degradation:**
- All current save call sites use try-catch and continue on failure
- UI never blocks on save errors
- Failed saves logged to console, not shown to user (except critical)

### AUTO-SAVE IMPLEMENTATION STRATEGY

**Timer-Based Approach:**
```csharp
private Timer _autoSaveTimer;

public void StartAutoSave(ProgressData progress)
{
    _progressData = progress;  // Store reference

    _autoSaveTimer = new Timer(
        callback: async _ => await PerformAutoSaveAsync(),
        state: null,
        dueTime: TimeSpan.FromSeconds(30),  // First save after 30s
        period: TimeSpan.FromSeconds(30)    // Repeat every 30s
    );
}
```

**Debouncing Logic (using LastUpdated):**
```csharp
private async Task PerformAutoSaveAsync()
{
    // Skip if no changes since last save
    if (_progressData.LastUpdated <= _lastSaveTime)
    {
        _logger.LogDebug("Auto-save skipped: no changes detected");
        return;
    }

    // Skip if saved too recently (debouncing)
    var timeSinceLastSave = DateTime.UtcNow - _lastSaveTime;
    if (timeSinceLastSave.TotalSeconds < MinimumSaveIntervalSeconds)
    {
        _logger.LogDebug("Auto-save skipped: debouncing ({Seconds}s since last save)",
            timeSinceLastSave.TotalSeconds);
        return;
    }

    // Perform save
    var stopwatch = Stopwatch.StartNew();
    var success = await _progressService.SaveProgressAsync(_progressData);
    stopwatch.Stop();

    if (success)
    {
        _lastSaveTime = DateTime.UtcNow;
        _consecutiveFailures = 0;
        _logger.LogInformation("Auto-save succeeded ({DurationMs}ms)",
            stopwatch.ElapsedMilliseconds);
    }
    else
    {
        _consecutiveFailures++;
        _logger.LogWarning("Auto-save failed (attempt {Count})",
            _consecutiveFailures);

        // Notify on repeated failures
        if (_consecutiveFailures >= 3)
        {
            OnCriticalSaveError?.Invoke("Multiple save failures. Export bookmark to preserve progress.");
        }
    }
}
```

**Critical Error Detection:**
```csharp
public Action<string>? OnCriticalSaveError { get; set; }  // Callback to App.razor

private async Task HandleCriticalErrorAsync(ErrorInfo error)
{
    if (error.Type == ErrorType.Critical)
    {
        OnCriticalSaveError?.Invoke(error.Message);
        StopAutoSave();  // Disable auto-save to prevent infinite errors
    }
}
```

**Change Detection Strategy:**
- Use `ProgressData.LastUpdated` timestamp (already updated by LocalStorageService)
- Compare with `_lastSaveTime` to detect changes
- No need for dirty flags or serialization comparison
- Simple and efficient

### INTEGRATION WITH EXISTING COMPONENTS

**No Changes Needed to Exercise/Quiz Components:**
- Exercise components already update ProgressData via cascading parameters
- ProgressData.LastUpdated automatically updated by existing services
- Auto-save timer detects changes via LastUpdated comparison
- Manual saves in tests/quizzes continue to work (immediate backup)
- Auto-save provides additional safety net (timer-based)

**App.razor Integration:**
```csharp
@inject AutoSaveService AutoSaveService

private ProgressData _progress = new();
private string _lastSavedStatus = "Never saved";

protected override async Task OnInitializedAsync()
{
    // Load progress
    var (success, progress) = await ProgressService.LoadProgressAsync();
    _progress = progress;

    // Start auto-save
    AutoSaveService.OnCriticalSaveError = NotifyCriticalSaveError;
    AutoSaveService.StartAutoSave(_progress);

    // Start status update timer
    StartLastSavedStatusTimer();
}

private void NotifyCriticalSaveError(string message)
{
    // Show persistent snackbar with "Export Bookmark" action
    Snackbar.Add(message, Severity.Error, config =>
    {
        config.Action = "Export Bookmark";
        config.ActionColor = Color.Error;
        config.Onclick = snackbar =>
        {
            Navigation.NavigateTo("/bookmark/export");
            return Task.CompletedTask;
        };
        config.VisibleStateDuration = int.MaxValue;  // Persistent
    });
}

public async ValueTask DisposeAsync()
{
    await AutoSaveService.DisposeAsync();
}
```

**MainLayout.razor Integration:**
```razor
<!-- Footer status indicator -->
<MudContainer Class="py-2">
    <MudText Typo="Typo.caption" Style="opacity: 0.6; text-align: center;">
        <MudIcon Icon="@GetSaveStatusIcon()" Size="Size.Small" Style="font-size: 0.875rem;" />
        @LastSavedStatus
    </MudText>
</MudContainer>

@code {
    [CascadingParameter] public string LastSavedStatus { get; set; } = "Never saved";

    private string GetSaveStatusIcon()
    {
        if (LastSavedStatus.Contains("moments ago") || LastSavedStatus.Contains("seconds ago"))
            return Icons.Material.Filled.CheckCircle;  // Green
        else if (LastSavedStatus.Contains("minute") || LastSavedStatus.Contains("minutes"))
            return Icons.Material.Filled.Info;  // Yellow
        else
            return Icons.Material.Filled.Warning;  // Red (overdue)
    }
}
```

### BROWSER LIFECYCLE HANDLING

**beforeunload Event:**
```csharp
// App.razor
protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)
    {
        // Register beforeunload handler
        await _jsRuntime.InvokeVoidAsync("registerBeforeUnloadHandler",
            DotNetObjectReference.Create(this));
    }
}

[JSInvokable]
public void OnBeforeUnload()
{
    // Perform final save (synchronous - no await)
    _ = AutoSaveService.PerformFinalSaveAsync();
}
```

**JavaScript Interop:**
```javascript
// wwwroot/js/app.js
window.registerBeforeUnloadHandler = (dotNetHelper) => {
    window.addEventListener('beforeunload', (event) => {
        dotNetHelper.invokeMethodAsync('OnBeforeUnload');
    });
};
```

**Note:** beforeunload has limitations:
- Browser may ignore async operations
- Use synchronous save if possible
- Don't rely 100% on beforeunload (browser can kill tab)
- Timer-based auto-save is primary mechanism

### PERFORMANCE CONSIDERATIONS

**NFR-P6: Save operations within 50ms**
- Current implementation: < 10ms typical
- Auto-save adds minimal overhead (timer callback)
- Debouncing prevents excessive saves
- No performance concerns

**Memory Considerations:**
- AutoSaveService stores reference to ProgressData (not a copy)
- Mutations to ProgressData immediately visible to auto-save
- No memory leaks if Dispose pattern followed correctly
- Timer disposal crucial in DisposeAsync

**Timer Performance:**
- System.Threading.Timer is lightweight
- 30-second interval is low frequency
- No impact on UI thread (runs on thread pool)

### ERROR HANDLING STRATEGY

**Silent Failures (Transient Errors):**
- Don't show notification to user
- Log warning to console
- Retry on next timer tick
- Count consecutive failures

**Critical Errors (Show Notification):**
1. **QuotaExceededError:**
   - Message: "Storage quota exceeded. Export bookmark to save progress."
   - Action: Navigate to bookmark export
   - Stop auto-save timer (avoid infinite errors)

2. **LocalStorage Unavailable:**
   - Message: "LocalStorage is unavailable. Progress cannot be saved."
   - Action: Navigate to bookmark export
   - Stop auto-save timer

3. **Multiple Consecutive Failures (>= 3):**
   - Message: "Multiple save failures. Export bookmark to preserve progress."
   - Action: Navigate to bookmark export
   - Continue auto-save timer (might recover)

**Error Recovery:**
- Reset `_consecutiveFailures` counter on successful save
- Don't stop auto-save for transient errors
- Only stop auto-save for critical errors (quota, unavailable)

### TESTING CHECKLIST

**Build Verification:**
```bash
cd "C:\src\repos\github\SilverTongue\SilverTongue" && dotnet build
```
- Expected: 0 errors, 0 warnings

**Functional Testing:**
1. Complete exercise → wait 30s → verify auto-save log
2. Make rapid changes → verify only 1 save (debouncing)
3. Refresh page → verify progress persists
4. Close tab → reopen → verify final save occurred
5. Verify "Last saved" status updates every 60s

**Error Scenario Testing:**
1. Fill LocalStorage to quota → verify quota exceeded notification
2. Disable LocalStorage in browser → verify unavailable notification
3. Simulate 3 consecutive failures → verify repeated failure notification
4. Verify "Export Bookmark" action navigates correctly

**Performance Testing:**
1. Measure save duration with Stopwatch → verify < 50ms
2. Perform save during UI interaction → verify no blocking
3. Test with large ProgressData (many lessons/quizzes) → verify performance

**Cross-Browser Testing:**
- Chrome (latest)
- Firefox (latest)
- Edge (latest)
- Safari (latest, if available)

### PROJECT STRUCTURE ALIGNMENT

**Component Location:**
- Service: `C:\src\repos\github\SilverTongue\SilverTongue\Services\AutoSaveService.cs`
- No new models needed (existing ProgressData, ErrorInfo sufficient)
- Integration in: App.razor, MainLayout.razor, Program.cs

**Dependencies (Existing, No New Files):**
- ProgressService: `Services/ProgressService.cs` (Story 1.6)
- LocalStorageService: `Services/LocalStorageService.cs` (Story 1.5)
- ProgressData model: `Models/ProgressData.cs` (Story 1.4)
- ErrorInfo model: `Models/ErrorInfo.cs` (Story 1.4)

**Naming Conventions:**
- Service: `AutoSaveService.cs` (PascalCase, descriptive)
- Private fields: `_autoSaveTimer`, `_lastSaveTime` (underscore prefix, camelCase)
- Public methods: `StartAutoSave()`, `StopAutoSave()` (PascalCase, verb-noun)
- Constants: `AutoSaveIntervalSeconds` (PascalCase)

### REFERENCES

**Epic 7 Context:**
- [Source: _bmad-output/planning-artifacts/epics.md#Epic 7] - Epic objectives, all stories, dependencies
- [Source: _bmad-output/planning-artifacts/epics.md#Story 7.1] - User story, acceptance criteria, technical requirements

**PRD Requirements:**
- [Source: _bmad-output/planning-artifacts/prd.md#FR27] - System automatically saves progress to LocalStorage
- [Source: _bmad-output/planning-artifacts/prd.md#FR28] - Progress persists across browser sessions
- [Source: _bmad-output/planning-artifacts/prd.md#FR42] - Save operations within 50ms

**Architecture:**
- [Source: _bmad-output/planning-artifacts/architecture.md#LocalStorage Service] - Error handling pattern, tuple returns
- [Source: _bmad-output/planning-artifacts/architecture.md#State Management] - Cascading parameters pattern

**UX Design:**
- [Source: _bmad-output/planning-artifacts/ux-design-specification.md#UX-DR30] - Automatic progress saving specification
- [Source: _bmad-output/planning-artifacts/ux-design-specification.md#UX-DR31] - Session restoration user experience

**Previous Story Learnings:**
- [Source: _bmad-output/implementation-artifacts/1-5-implement-localstorage-service-with-error-handling.md] - LocalStorage patterns, error handling
- [Source: _bmad-output/implementation-artifacts/1-6-implement-progress-service-business-logic.md] - ProgressService patterns, business logic
- [Source: Services/LocalStorageService.cs] - Reference implementation (~174 lines)
- [Source: Services/ProgressService.cs] - Reference implementation (~107 lines)

**Functional Requirements:**
- FR27: System automatically saves progress to LocalStorage
- FR28: Progress persists across browser sessions
- FR29: System remembers exact lesson position
- FR42: Save operations within 50ms

**Non-Functional Requirements:**
- NFR-P6: Save operations within 50 milliseconds
- NFR-R1: LocalStorage persistence across sessions
- NFR-R2: Progress survives browser restart

## Dev Agent Record

### Agent Model Used

(To be filled by dev agent during implementation)

### Debug Log References

(To be filled by dev agent if debugging needed)

### Completion Notes List

(To be filled by dev agent after implementation)

### File List

**Files to Create:**
- Services/AutoSaveService.cs

**Files to Modify:**
- App.razor (integrate AutoSaveService, add status display)
- MainLayout.razor (add "Last saved" status indicator)
- Program.cs (register AutoSaveService)
- wwwroot/js/app.js (add beforeunload handler, if doesn't exist)

**Files to Reference (No Modifications):**
- Services/LocalStorageService.cs (Story 1.5 - SaveProgressAsync method)
- Services/ProgressService.cs (Story 1.6 - SaveProgressAsync method)
- Models/ProgressData.cs (Story 1.4 - LastUpdated property)
- Models/ErrorInfo.cs (Story 1.4 - Error types)

### Review Findings

**Code Review Date:** 2026-04-07
**Reviewer:** Elite Code Review Agent (Parallel adversarial review)
**Review Layers:** Blind Hunter, Edge Case Hunter, Acceptance Auditor

#### Decision-Needed (Requires Clarification)

- [ ] [Review][Decision] Last saved time not exposed to UI components — `_lastSaveTime` is private with no public accessor. `App.razor:207` hardcodes "Last saved: recently". UI cannot display accurate "Last saved: X minutes ago" per AC#10. Options: (A) Add public `DateTime LastSaveTime` property, (B) Add `string GetFormattedLastSaveStatus()` method, (C) Expose via event/callback pattern.

- [ ] [Review][Decision] Critical error types lost in ProgressService layer — `ProgressService.SaveProgressAsync` returns only `bool`, discarding `ErrorInfo` from `LocalStorageService`. AutoSaveService cannot distinguish quota exceeded from transient failures, violating AC#4. Options: (A) Change ProgressService API to return tuple, (B) AutoSaveService calls LocalStorageService directly.

- [ ] [Review][Decision] Manual save redundancy in HandleProgressChanged — `App.razor:159-177` HandleProgressChanged still calls SaveProgressAsync directly, creating redundant saves alongside auto-save timer. Is this intentional backup or should AC#7 ("fully automatic") mean removal of manual saves?

- [ ] [Review][Decision] Timer-based polling vs event-driven saves — AC#1 states "When activity completion is recorded...Then SaveProgressAsync is automatically invoked" implying immediate save. Current 30s timer means user waits up to 30s. Accept timer approach or redesign for event-driven?

- [ ] [Review][Decision] Visual indicator implementation completeness — Icon colors (green/yellow/red) and time calculations ("X minutes ago") not fully implemented per AC#10 details and Task 7. Implement full time calculation logic or acceptable as-is with hardcoded "recently"?

#### Patch Findings (Fixable)

- [ ] [Review][Patch] Async void in Timer callback - unobserved exceptions [AutoSaveService.cs:48] — `async _ => await PerformAutoSaveAsync()` creates async void lambda. Exceptions will crash application. Fix: Wrap in try-catch or use synchronous wrapper.

- [ ] [Review][Patch] Race condition on _autoSaveTimer disposal [AutoSaveService.cs:69,216] — Timer disposed while callback executing concurrently. No synchronization. Multiple findings: disposal during callback, DisposeAsync order, concurrent saves. Fix: Add lock/SemaphoreSlim or use Timer.Change before disposal.

- [ ] [Review][Patch] Race condition on _progressData access [AutoSaveService.cs:82,217] — `_progressData` read by timer and nulled in DisposeAsync without synchronization. Timer could access null. Fix: Add volatile or lock, check null before every access.

- [ ] [Review][Patch] Missing thread-safety on shared fields [AutoSaveService.cs:18-19] — `_lastSaveTime` and `_consecutiveFailures` modified in HandleSaveResult and read in HasChanges/ShouldDebounce without synchronization. Fix: Use Interlocked or lock.

- [ ] [Review][Patch] Event handler exception propagation [AutoSaveService.cs:164] — If OnCriticalSaveError subscriber throws, exception propagates through timer callback stopping all saves. Fix: Wrap invocation in try-catch.

- [ ] [Review][Patch] Multiple concurrent StartAutoSave calls [AutoSaveService.cs:41-59] — Calling StartAutoSave twice orphans first timer causing memory leak and duplicate saves. Fix: Check and stop existing timer first or throw exception.

- [ ] [Review][Patch] DisposeAsync not idempotent [AutoSaveService.cs:201-220] — Calling DisposeAsync multiple times (possible with scoped services) attempts to dispose already-disposed timer. Fix: Add idempotency guard.

- [ ] [Review][Patch] beforeunload uses unreliable async pattern [lifecycle.js:17] — Uses `await` in beforeunload. Browsers don't guarantee async completion before unload. Spec states "Can't use async". Fix: Remove await or use navigator.sendBeacon().

- [ ] [Review][Patch] Debouncing prevents urgent final save on page close [AutoSaveService.cs:178-181] — PerformFinalSaveAsync checks HasChanges which respects debouncing. User closing page within 30s of last save loses changes. Fix: Skip debounce in final save.

- [ ] [Review][Patch] _progressData mutation during concurrent save [AutoSaveService.cs:106] — HandleProgressChanged mutates `_progress` while PerformAutoSaveAsync serializes it. JSON reads live fields. Fix: Lock around serialization or defensive copy.

- [ ] [Review][Patch] Event handler not reliably unsubscribed [App.razor:98,208] — If exception after subscribing OnCriticalSaveError but before DisposeAsync unsubscription, memory leak occurs. Fix: Ensure unsubscription always reached.

#### Deferred (Out of Scope / Pre-existing)

- [x] [Review][Defer] No cancellation token support [AutoSaveService.cs:106,185] — deferred: Feature enhancement, not critical for Story 7.1. ProgressService API doesn't support cancellation currently.

- [x] [Review][Defer] DateTime comparison vulnerable to clock skew [AutoSaveService.cs:122,133] — deferred: Edge case unlikely in practice. Would require Stopwatch-based duration tracking.

- [x] [Review][Defer] LocalStorageService overwrites LastUpdated timestamp [LocalStorageService.cs:108] — deferred: Pre-existing behavior from Story 1.5. Changing affects all save call sites.

- [x] [Review][Defer] ProgressData.LastUpdated not updated by all components [Various components] — deferred: Component responsibility documented. Would require audit of 30+ story implementations.

- [x] [Review][Defer] Performance measurement incomplete [AutoSaveService.cs:105-107] — deferred: Stopwatch measures async call, not JS interop completion. Current measurement "good enough" for warnings.

