using System.Diagnostics;
using System.Threading;
using Microsoft.Extensions.Logging;
using SilverTongue.Models;

namespace SilverTongue.Services;

/// <summary>
/// Automatic progress saving service that periodically saves user progress to LocalStorage.
/// Implements timer-based auto-save with debouncing, change detection, and error handling.
/// </summary>
public class AutoSaveService : IAsyncDisposable
{
    private readonly ILogger<AutoSaveService> _logger;
    private readonly ProgressService _progressService;
    private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

    private Timer? _autoSaveTimer;
    private DateTime _lastSaveTime = DateTime.MinValue;
    private int _consecutiveFailures = 0;
    private ProgressData? _progressData;
    private bool _isDisposed = false;

    private const int AutoSaveIntervalSeconds = 30;
    private const int MinimumSaveIntervalSeconds = 30;

    /// <summary>
    /// Event fired when a critical save error occurs (quota exceeded, storage unavailable).
    /// Used to notify the UI to display error messages to the user.
    /// </summary>
    public event Action<string>? OnCriticalSaveError;

    /// <summary>
    /// Gets the timestamp of the last successful save operation.
    /// Used by UI to display "Last saved: X minutes ago" status.
    /// </summary>
    public DateTime LastSaveTime => _lastSaveTime;

    public AutoSaveService(ILogger<AutoSaveService> logger, ProgressService progressService)
    {
        _logger = logger;
        _progressService = progressService;
    }

    /// <summary>
    /// Starts the automatic save timer with the specified progress data.
    /// </summary>
    /// <param name="progress">The ProgressData instance to automatically save.</param>
    public void StartAutoSave(ProgressData progress)
    {
        try
        {
            // Stop existing timer if already started (prevent multiple concurrent timers)
            if (_autoSaveTimer != null)
            {
                _logger.LogWarning("Auto-save already started. Stopping existing timer.");
                StopAutoSave();
            }

            _progressData = progress;

            // Use synchronous wrapper to avoid async void issues
            _autoSaveTimer = new Timer(
                callback: _ =>
                {
                    // Fire and forget with proper exception handling
                    _ = PerformAutoSaveWithExceptionHandlingAsync();
                },
                state: null,
                dueTime: TimeSpan.FromSeconds(AutoSaveIntervalSeconds),
                period: TimeSpan.FromSeconds(AutoSaveIntervalSeconds)
            );

            _logger.LogInformation("Auto-save started (interval: {Interval}s)", AutoSaveIntervalSeconds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to start auto-save timer");
        }
    }

    /// <summary>
    /// Wrapper for PerformAutoSaveAsync that catches all exceptions to prevent crashes.
    /// Required because Timer callbacks cannot be async void.
    /// </summary>
    private async Task PerformAutoSaveWithExceptionHandlingAsync()
    {
        try
        {
            await PerformAutoSaveAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in auto-save timer callback");
        }
    }

    /// <summary>
    /// Stops the automatic save timer and disposes of timer resources.
    /// </summary>
    public void StopAutoSave()
    {
        if (_autoSaveTimer != null)
        {
            // Prevent new callbacks from firing
            _autoSaveTimer.Change(Timeout.Infinite, Timeout.Infinite);

            // Dispose timer
            _autoSaveTimer.Dispose();
            _autoSaveTimer = null;
            _logger.LogInformation("Auto-save stopped");
        }
    }

    /// <summary>
    /// Performs an automatic save operation with debouncing and change detection.
    /// Called periodically by the auto-save timer.
    /// </summary>
    private async Task PerformAutoSaveAsync()
    {
        // Acquire lock to prevent concurrent saves
        if (!await _lock.WaitAsync(0))
        {
            _logger.LogDebug("Auto-save skipped: previous save still in progress");
            return;
        }

        try
        {
            // Skip if no progress data reference
            if (_progressData == null)
            {
                _logger.LogDebug("Auto-save skipped: no progress data reference");
                return;
            }

            // Skip if no changes detected
            if (!HasChanges())
            {
                _logger.LogDebug("Auto-save skipped: no changes detected");
                return;
            }

            // Skip if saved too recently (debouncing)
            if (ShouldDebounce())
            {
                var timeSinceLastSave = DateTime.UtcNow - _lastSaveTime;
                _logger.LogDebug("Auto-save skipped: debouncing ({Seconds:F1}s since last save)",
                    timeSinceLastSave.TotalSeconds);
                return;
            }

            // Perform save operation
            var stopwatch = Stopwatch.StartNew();
            var (success, error) = await _progressService.SaveProgressAsync(_progressData);
            stopwatch.Stop();

            // Handle save result
            HandleSaveResult(success, error, stopwatch.ElapsedMilliseconds);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>
    /// Checks if the progress data has changes since the last save.
    /// Uses LastUpdated timestamp for change detection.
    /// </summary>
    private bool HasChanges()
    {
        if (_progressData == null)
            return false;

        return _progressData.LastUpdated > _lastSaveTime;
    }

    /// <summary>
    /// Determines if the save should be debounced (skipped due to recent save).
    /// </summary>
    private bool ShouldDebounce()
    {
        if (_lastSaveTime == DateTime.MinValue)
            return false;  // Never saved before - don't debounce

        var timeSinceLastSave = DateTime.UtcNow - _lastSaveTime;
        return timeSinceLastSave.TotalSeconds < MinimumSaveIntervalSeconds;
    }

    /// <summary>
    /// Handles the result of a save operation, including error tracking and logging.
    /// </summary>
    private void HandleSaveResult(bool success, ErrorInfo? error, long durationMs)
    {
        if (success)
        {
            _lastSaveTime = DateTime.UtcNow;
            _consecutiveFailures = 0;

            _logger.LogInformation("Auto-save succeeded ({DurationMs}ms)", durationMs);

            // Log warning if save exceeded performance target
            if (durationMs > 50)
            {
                _logger.LogWarning("Auto-save exceeded 50ms target ({DurationMs}ms)", durationMs);
            }
        }
        else
        {
            _consecutiveFailures++;
            _logger.LogWarning("Auto-save failed (attempt {Count}): {ErrorMessage}",
                _consecutiveFailures, error?.Message ?? "Unknown error");

            // Immediately notify on critical errors (quota exceeded, storage unavailable)
            if (error?.Type == ErrorType.Critical)
            {
                _logger.LogError("Critical auto-save error: {ErrorMessage}", error.Message);

                // Wrap event invocation to prevent subscriber exceptions from crashing timer
                try
                {
                    OnCriticalSaveError?.Invoke(error.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception in OnCriticalSaveError event handler");
                }

                // Stop auto-save to prevent repeated critical errors
                StopAutoSave();
            }
            // Notify on multiple consecutive transient failures
            else if (_consecutiveFailures >= 3)
            {
                _logger.LogError("Multiple consecutive auto-save failures ({Count})", _consecutiveFailures);

                // Wrap event invocation to prevent subscriber exceptions from crashing timer
                try
                {
                    OnCriticalSaveError?.Invoke("Multiple save failures. Export bookmark to preserve progress.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception in OnCriticalSaveError event handler");
                }
            }
        }
    }

    /// <summary>
    /// Performs a final save attempt before disposal (e.g., when page closes).
    /// Used by browser lifecycle hooks.
    /// Bypasses debouncing to ensure urgent final save completes.
    /// </summary>
    public async Task PerformFinalSaveAsync()
    {
        // Acquire lock with timeout for final save
        if (!await _lock.WaitAsync(TimeSpan.FromSeconds(5)))
        {
            _logger.LogWarning("Final save skipped: could not acquire lock within 5 seconds");
            return;
        }

        try
        {
            if (_progressData == null)
                return;

            // Skip debounce check for final save - always attempt if changes exist
            if (!HasChanges())
            {
                _logger.LogDebug("Final save skipped: no changes");
                return;
            }

            _logger.LogInformation("Performing final save before disposal");
            var (success, error) = await _progressService.SaveProgressAsync(_progressData);

            if (success)
            {
                _lastSaveTime = DateTime.UtcNow;
                _logger.LogInformation("Final save succeeded");
            }
            else
            {
                _logger.LogWarning("Final save failed: {ErrorMessage}", error?.Message ?? "Unknown error");
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>
    /// Disposes of the auto-save service, performing a final save and cleaning up resources.
    /// Idempotent - safe to call multiple times.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        // Idempotency guard
        if (_isDisposed)
            return;

        _isDisposed = true;

        try
        {
            // Stop timer first to prevent new callbacks during disposal
            StopAutoSave();

            // Attempt final save after timer stopped
            await PerformFinalSaveAsync();
        }
        catch (Exception ex)
        {
            // Log but don't throw - ensure cleanup happens
            _logger.LogError(ex, "Error during final save in DisposeAsync");
        }
        finally
        {
            // Clean up resources
            _progressData = null;
            _lock.Dispose();
            _logger.LogInformation("AutoSaveService disposed");
        }
    }
}
