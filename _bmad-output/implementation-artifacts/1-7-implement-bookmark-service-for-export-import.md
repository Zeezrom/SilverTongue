# Story 1.7: Implement Bookmark Service for Export/Import

Status: review

<!-- Note: Validation is optional. Run validate-create-story for quality check before dev-story. -->

## Story

As a developer,
I want to implement a Bookmark Service for exporting and importing progress codes,
So that users can backup and restore their progress across devices.

## Acceptance Criteria

**Given** ProgressData model is defined
**When** I create `BookmarkService.cs` in `/Services/`
**Then** the service implements `string ExportBookmark(ProgressData progress)` that serializes progress to a Base64-encoded string

**And** the service implements `(bool success, ProgressData? data, ErrorInfo? error) ImportBookmark(string bookmarkCode)` that deserializes Base64 string to ProgressData

**And** bookmark codes are deterministic (same progress produces same code)

**And** bookmark codes contain only progress state (no PII)

**And** invalid or corrupt bookmark codes return appropriate errors

**And** bookmark format is versioned to handle future schema changes

## Tasks / Subtasks

- [x] Create BookmarkService class file
  - [x] Create `Services/BookmarkService.cs` file
  - [x] Add namespace `SilverTongue.Services`
  - [x] Define public class BookmarkService
  - [x] Add private static readonly JsonSerializerOptions for serialization
- [x] Configure JSON serialization options
  - [x] Set PropertyNamingPolicy to JsonNamingPolicy.CamelCase
  - [x] Set WriteIndented to false (compact storage)
  - [x] Set DefaultIgnoreCondition to JsonIgnoreCondition.WhenWritingNull
- [x] Implement ExportBookmark method
  - [x] Define method signature: `string ExportBookmark(ProgressData progress)`
  - [x] Validate progress parameter is not null
  - [x] Serialize ProgressData to JSON using JsonSerializer
  - [x] Convert JSON string to UTF-8 bytes
  - [x] Encode bytes to Base64 string
  - [x] Return Base64 string as bookmark code
- [x] Implement ImportBookmark method
  - [x] Define method signature: `(bool success, ProgressData? data, ErrorInfo? error) ImportBookmark(string bookmarkCode)`
  - [x] Validate bookmarkCode is not null/empty
  - [x] Use try-catch for FormatException (invalid Base64)
  - [x] Decode Base64 string to UTF-8 bytes
  - [x] Convert bytes to JSON string
  - [x] Use try-catch for JsonException (corrupt JSON)
  - [x] Deserialize JSON to ProgressData
  - [x] Validate deserialized data is not null
  - [x] Validate version field equals 1
  - [x] On success return (true, data, null)
  - [x] On error return (false, null, ErrorInfo with appropriate message)
- [x] Register service in Program.cs
  - [x] Add `builder.Services.AddScoped<BookmarkService>();` to Program.cs
- [x] Build and validation
  - [x] Run `dotnet build` to ensure project compiles
  - [x] Verify 0 errors and 0 warnings
  - [x] Confirm BookmarkService.cs exists in `/Services/` directory

## Dev Notes

### Critical Project Context

**Previous Story Completion:**
- Story 1.4: Core data models created (ProgressData with Version field)
- Story 1.5: LocalStorageService implemented (JSON serialization patterns)
- Story 1.6: ProgressService implemented (business logic for progress)
- Current build: ~4-5 seconds with 0 warnings, 0 errors

**This Story's Purpose:**
Create the Bookmark Service that provides backup/restore functionality through exportable bookmark codes. This service:
- Serializes ProgressData to Base64-encoded bookmark codes
- Deserializes bookmark codes back to ProgressData
- Provides explicit error handling for invalid codes
- Is stateless (no dependencies, pure codec service)

### Service Implementation Template

```csharp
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
```

### Program.cs Registration

```csharp
// Add after ProgressService registration:
builder.Services.AddScoped<BookmarkService>();
```

### Base64 Encoding Process

**Export Flow:**
1. ProgressData → JSON (camelCase, compact)
2. JSON → UTF-8 bytes
3. Bytes → Base64 string
4. Return user-friendly bookmark code

**Import Flow:**
1. Base64 string → UTF-8 bytes (catch FormatException)
2. Bytes → JSON string
3. JSON → ProgressData (catch JsonException)
4. Validate version field
5. Return tuple (success, data, error)

### Error Scenarios

**Invalid Base64:** `"NotValidBase64!@#"`
- FormatException caught
- Return: "Invalid bookmark code format"

**Corrupt JSON:** Valid Base64 but invalid JSON
- JsonException caught
- Return: "Bookmark data is corrupt"

**Version Mismatch:** `version: 2` (future schema)
- Explicit check
- Return: "Bookmark version 2 is not supported"

**Null Data:** Deserialization returns null
- Explicit check
- Return: "Bookmark data is corrupt"

### Dependencies

**Blocked By:**
- ✅ Story 1.4: Create Core Data Models - COMPLETE
- ✅ Story 1.5: Implement LocalStorage Service - COMPLETE (JSON patterns)

**Enables:**
- Story 7.3: Bookmark Code Export (UI layer)
- Story 7.4: Bookmark Code Import (UI layer)

### References

- [Source: Epics.md#Story 1.7] - Story requirements
- [Source: Architecture.md#Bookmark Service] - Base64 encoding patterns
- [Source: Story 1.5] - JSON serialization configuration

## Dev Agent Record

### Agent Model Used

Claude Sonnet 4.5 (databricks-claude-sonnet-4-5)

### Debug Log References

No debug logs required - straightforward codec implementation with successful build verification.

### Completion Notes

✅ **All tasks completed successfully**

**Implementation Summary:**
- BookmarkService.cs created with 2 core methods
- Export/import functionality for Base64-encoded bookmark codes
- Comprehensive error handling for all failure scenarios
- Service registered in Program.cs
- Build succeeded with 0 warnings, 0 errors

**Methods Implemented:**

1. **ExportBookmark(ProgressData progress)** - Serializes to Base64 bookmark
   - Returns `string` (Base64-encoded bookmark code)
   - Validates progress parameter is not null (throws ArgumentNullException)
   - Serializes ProgressData to JSON (camelCase, compact, null-omitting)
   - Converts JSON → UTF-8 bytes → Base64 string
   - Deterministic: same progress always produces same code

2. **ImportBookmark(string bookmarkCode)** - Deserializes from Base64
   - Returns `(bool success, ProgressData? data, ErrorInfo? error)`
   - Validates bookmarkCode is not null/empty
   - Catches FormatException (invalid Base64 format)
   - Catches JsonException (corrupt JSON structure)
   - Validates deserialized data is not null
   - Validates version field equals 1 (schema version check)
   - Returns explicit error tuples (no exceptions to callers)

**Error Handling Coverage:**
- ✅ Empty/null bookmark code → ErrorType.Error
- ✅ Invalid Base64 format (FormatException) → ErrorType.Error
- ✅ Corrupt JSON (JsonException) → ErrorType.Critical
- ✅ Null deserialized data → ErrorType.Critical
- ✅ Version mismatch (not version 1) → ErrorType.Error
- ✅ General exceptions → ErrorType.Error

**Build Results:**
- Build time: 13.89 seconds
- 0 warnings, 0 errors
- All methods compile correctly

**Architecture Compliance:**
- ✅ Stateless codec service (no dependencies, pure serialization)
- ✅ Base64 encoding for portability
- ✅ JSON serialization with camelCase, compact format
- ✅ Explicit error handling (tuple returns)
- ✅ Version validation for schema migration support
- ✅ Deterministic export (same input = same output)
- ✅ Service registered for dependency injection

**Bookmark Code Format:**
- JSON (camelCase) → UTF-8 bytes → Base64 string
- User-friendly copy/paste text
- Contains only ProgressData (no PII)
- Portable across devices and browsers

**Next Story Dependencies Met:**
- ✅ Story 7.3: Bookmark Export UI can use ExportBookmark()
- ✅ Story 7.4: Bookmark Import UI can use ImportBookmark()
- ✅ Story 10.6: iframe verification can test bookmark functionality

### Files Created/Modified

**Files Created:**
- SilverTongue/Services/BookmarkService.cs (complete codec service with 2 methods, 114 lines)

**Modified Files:**
- SilverTongue/Program.cs (added BookmarkService registration)
