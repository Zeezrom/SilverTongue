using SilverTongue.Models;

namespace SilverTongue.Services;

/// <summary>
/// Provides business logic for progress tracking and lesson unlocking.
/// Stateless service that works with ProgressData passed as parameters.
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
    /// Returns (success, data, error) tuple - success with data, or failure with error.
    /// </summary>
    public async Task<(bool success, ProgressData? data, ErrorInfo? error)> LoadProgressAsync()
    {
        var (success, data, error) = await _storageService.LoadProgressAsync();

        if (!success || data == null)
        {
            // Return error to caller so they can display it
            // Caller is responsible for initializing fresh ProgressData if needed
            return (success, data, error);
        }

        return (true, data, null);
    }

    /// <summary>
    /// Saves progress to LocalStorage.
    /// Returns (success, error) tuple for detailed error handling.
    /// </summary>
    public virtual async Task<(bool success, ErrorInfo? error)> SaveProgressAsync(ProgressData data)
    {
        if (data == null)
        {
            return (false, new ErrorInfo
            {
                Type = ErrorType.Error,
                Message = "Progress data cannot be null",
                ActionText = null
            });
        }

        var (success, error) = await _storageService.SaveProgressAsync(data);
        return (success, error);
    }

    /// <summary>
    /// Checks if a lesson is unlocked for the user.
    /// Sequential progression: lesson N is unlocked only if CurrentLesson >= N.
    /// </summary>
    public bool IsLessonUnlocked(int lessonId, ProgressData progress)
    {
        return lessonId <= progress.CurrentLesson;
    }

    /// <summary>
    /// Unlocks the next lesson in the curriculum.
    /// Adds current lesson to completed list and increments CurrentLesson.
    /// </summary>
    public void UnlockNextLesson(ProgressData progress)
    {
        // Add current lesson to completed list if not already present
        if (!progress.CompletedLessons.Contains(progress.CurrentLesson))
        {
            progress.CompletedLessons.Add(progress.CurrentLesson);
        }

        // Increment to next lesson
        progress.CurrentLesson++;
    }

    /// <summary>
    /// Records a quiz result and unlocks next lesson if passed.
    /// Updates LastUpdated timestamp.
    /// </summary>
    public void RecordQuizResult(int lessonId, QuizResult result, ProgressData progress)
    {
        // Add or update quiz result in dictionary
        progress.QuizResults[lessonId] = result;

        // If passed AND this is the current lesson (not a retake of an older lesson), unlock next lesson
        if (result.Passed && lessonId == progress.CurrentLesson)
        {
            // Add current lesson to completed list if not already present
            if (!progress.CompletedLessons.Contains(lessonId))
            {
                progress.CompletedLessons.Add(lessonId);
            }

            // Increment to next lesson
            progress.CurrentLesson++;
        }
        else if (result.Passed && lessonId < progress.CurrentLesson)
        {
            // Retaking an old lesson - just mark it as completed if not already
            if (!progress.CompletedLessons.Contains(lessonId))
            {
                progress.CompletedLessons.Add(lessonId);
            }
        }

        // Update timestamp
        progress.LastUpdated = DateTime.UtcNow;
    }
}
