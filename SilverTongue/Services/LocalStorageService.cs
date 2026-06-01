using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;
using SilverTongue.Models;

namespace SilverTongue.Services;

/// <summary>
/// Provides LocalStorage operations for persisting user progress data.
/// Uses explicit error handling with tuple returns (no exceptions thrown to callers).
///
/// Graceful Degradation:
/// When LocalStorage is unavailable (browser privacy settings, incognito mode, or unsupported):
/// - Save/load operations return ErrorType.Critical with user-friendly messages
/// - Application continues to function with in-memory progress storage
/// - Users are informed via error banner with "Export Bookmark" or "Import Bookmark" action
/// - Progress persists only for current session, lost on browser close/refresh
/// - Error banner reappears on every page refresh until LocalStorage becomes available
/// </summary>
public class LocalStorageService
{
    private const string StorageKey = "silvertongue_progress";
    private readonly IJSRuntime _jsRuntime;

    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public LocalStorageService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Loads progress data from LocalStorage.
    /// Returns (true, data, null) if successful, (true, null, null) if no data exists,
    /// or (false, null, error) if an error occurred.
    /// </summary>
    public async Task<(bool success, ProgressData? data, ErrorInfo? error)> LoadProgressAsync()
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey);

            if (string.IsNullOrWhiteSpace(json))
            {
                // No saved data - this is not an error
                return (true, null, null);
            }

            var data = JsonSerializer.Deserialize<ProgressData>(json, _serializerOptions);

            if (data == null)
            {
                return (false, null, new ErrorInfo
                {
                    Message = "Saved progress data is corrupted. Start fresh or import bookmark.",
                    Type = ErrorType.Critical,
                    ActionText = "Start Fresh",
                    ActionHint = "Clear corrupted data and begin again"
                });
            }

            return (true, data, null);
        }
        catch (JsonException)
        {
            return (false, null, new ErrorInfo
            {
                Message = "Saved progress data is corrupted. Start fresh or import bookmark.",
                Type = ErrorType.Critical,
                ActionText = "Start Fresh"
            });
        }
        catch (JSException ex)
        {
            Console.Error.WriteLine($"Critical error: LocalStorage unavailable during load - {ex}");
            return (false, null, new ErrorInfo
            {
                Message = "Progress loading failed. Your browser does not support LocalStorage or it is disabled.",
                Type = ErrorType.Critical,
                ActionText = "Import Bookmark",
                ActionHint = "Restore progress from bookmark code"
            });
        }
        catch (Exception)
        {
            return (false, null, new ErrorInfo
            {
                Message = "Failed to load progress. Please try again.",
                Type = ErrorType.Error
            });
        }
    }

    /// <summary>
    /// Saves progress data to LocalStorage.
    /// Returns (true, null) if successful, or (false, error) if an error occurred.
    /// </summary>
    public async Task<(bool success, ErrorInfo? error)> SaveProgressAsync(ProgressData data)
    {
        if (data == null)
        {
            return (false, new ErrorInfo
            {
                Message = "Cannot save null progress data.",
                Type = ErrorType.Error
            });
        }

        try
        {
            // Update timestamp before saving
            data.LastUpdated = DateTime.UtcNow;

            var json = JsonSerializer.Serialize(data, _serializerOptions);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKey, json);

            return (true, null);
        }
        catch (JsonException ex)
        {
            Console.Error.WriteLine($"Failed to serialize progress data: {ex}");
            return (false, new ErrorInfo
            {
                Message = "Failed to save progress due to data format error.",
                Type = ErrorType.Error
            });
        }
        catch (JSException ex) when (ex.Message?.Contains("QuotaExceededError") == true)
        {
            Console.Error.WriteLine($"Critical error: Storage quota exceeded - {ex}");
            return (false, new ErrorInfo
            {
                Message = "Storage quota exceeded. Export bookmark to save progress.",
                Type = ErrorType.Critical,
                ActionText = "Export Bookmark",
                ActionHint = "Save your progress as a bookmark code"
            });
        }
        catch (JSException ex)
        {
            Console.Error.WriteLine($"Critical error: LocalStorage unavailable during save - {ex}");
            return (false, new ErrorInfo
            {
                Message = "Progress saving is unavailable. Your browser does not support LocalStorage or it is disabled. Progress will not be saved.",
                Type = ErrorType.Critical,
                ActionText = "Export Bookmark",
                ActionHint = "Use bookmark code to preserve progress"
            });
        }
        catch (Exception)
        {
            return (false, new ErrorInfo
            {
                Message = "Failed to save progress. Please try again.",
                Type = ErrorType.Error
            });
        }
    }

    /// <summary>
    /// Clears all progress data from LocalStorage.
    /// Returns (true, null) if successful, or (false, error) if an error occurred.
    /// </summary>
    public async Task<(bool success, ErrorInfo? error)> ClearProgressAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", StorageKey);
            return (true, null);
        }
        catch (JSException)
        {
            return (false, new ErrorInfo
            {
                Message = "LocalStorage is unavailable. Cannot clear progress.",
                Type = ErrorType.Warning
            });
        }
        catch (Exception)
        {
            return (false, new ErrorInfo
            {
                Message = "Failed to clear progress. Please try again.",
                Type = ErrorType.Error
            });
        }
    }
}
