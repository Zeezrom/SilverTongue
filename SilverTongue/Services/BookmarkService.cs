using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SilverTongue.Models;

namespace SilverTongue.Services;

/// <summary>
/// Provides bookmark export and import functionality for progress data.
/// Serializes ProgressData to Base64-encoded bookmark codes for cross-device portability.
/// </summary>
public class BookmarkService
{
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>
    /// Exports progress data as a Base64-encoded bookmark code.
    /// Deterministic - same progress always produces the same code.
    /// </summary>
    public string ExportBookmark(ProgressData progress)
    {
        if (progress == null)
        {
            throw new ArgumentNullException(nameof(progress));
        }

        // Serialize to JSON
        var json = JsonSerializer.Serialize(progress, _serializerOptions);

        // Convert to UTF-8 bytes
        var bytes = Encoding.UTF8.GetBytes(json);

        // Encode to Base64
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Imports progress data from a Base64-encoded bookmark code.
    /// Returns (true, data, null) on success or (false, null, error) on failure.
    /// </summary>
    public (bool success, ProgressData? data, ErrorInfo? error) ImportBookmark(string bookmarkCode)
    {
        if (string.IsNullOrWhiteSpace(bookmarkCode))
        {
            return (false, null, new ErrorInfo
            {
                Message = "Bookmark code cannot be empty.",
                Type = ErrorType.Error
            });
        }

        try
        {
            // Decode from Base64
            var bytes = Convert.FromBase64String(bookmarkCode);

            // Convert to JSON string
            var json = Encoding.UTF8.GetString(bytes);

            // Deserialize to ProgressData
            var data = JsonSerializer.Deserialize<ProgressData>(json, _serializerOptions);

            if (data == null)
            {
                return (false, null, new ErrorInfo
                {
                    Message = "Bookmark data is corrupt. Cannot restore progress.",
                    Type = ErrorType.Critical
                });
            }

            // Validate version
            if (data.Version != 1)
            {
                return (false, null, new ErrorInfo
                {
                    Message = $"Bookmark version {data.Version} is not supported. Expected version 1.",
                    Type = ErrorType.Error
                });
            }

            return (true, data, null);
        }
        catch (FormatException)
        {
            return (false, null, new ErrorInfo
            {
                Message = "Invalid bookmark code format. Please check and try again.",
                Type = ErrorType.Error
            });
        }
        catch (JsonException)
        {
            return (false, null, new ErrorInfo
            {
                Message = "Bookmark data is corrupt. Cannot restore progress.",
                Type = ErrorType.Critical
            });
        }
        catch (Exception)
        {
            return (false, null, new ErrorInfo
            {
                Message = "Failed to import bookmark. Please try again.",
                Type = ErrorType.Error
            });
        }
    }
}
