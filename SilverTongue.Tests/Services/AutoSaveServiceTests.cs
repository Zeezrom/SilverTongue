using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;
using SilverTongue.Models;
using SilverTongue.Services;
using Xunit;

namespace SilverTongue.Tests.Services;

/// <summary>
/// Unit tests for AutoSaveService covering timer-based auto-save, debouncing,
/// change detection, error handling, and disposal logic.
/// </summary>
public class AutoSaveServiceTests
{
    private readonly Mock<ILogger<AutoSaveService>> _mockLogger;
    private readonly Mock<IJSRuntime> _mockJSRuntime;
    private readonly TestableProgressService _progressService;
    private readonly AutoSaveService _autoSaveService;

    public AutoSaveServiceTests()
    {
        _mockLogger = new Mock<ILogger<AutoSaveService>>();
        _mockJSRuntime = new Mock<IJSRuntime>();

        var localStorageService = new LocalStorageService(_mockJSRuntime.Object);
        _progressService = new TestableProgressService(localStorageService);

        _autoSaveService = new AutoSaveService(_mockLogger.Object, _progressService);
    }

    #region StartAutoSave Tests

    [Fact]
    public void StartAutoSave_WithValidProgressData_StartsTimer()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        // Act
        _autoSaveService.StartAutoSave(progressData);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Auto-save started")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void StartAutoSave_WithNullProgressData_DoesNotThrow()
    {
        // Arrange
        ProgressData? progressData = null;

        // Act & Assert - should not throw
        var exception = Record.Exception(() => _autoSaveService.StartAutoSave(progressData!));
        Assert.Null(exception);
    }

    #endregion

    #region StopAutoSave Tests

    [Fact]
    public void StopAutoSave_AfterStarting_DisposesTimer()
    {
        // Arrange
        var progressData = new ProgressData { LastUpdated = DateTime.UtcNow };
        _autoSaveService.StartAutoSave(progressData);

        // Act
        _autoSaveService.StopAutoSave();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Auto-save stopped")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void StopAutoSave_WithoutStarting_DoesNotThrow()
    {
        // Act & Assert - should not throw
        var exception = Record.Exception(() => _autoSaveService.StopAutoSave());
        Assert.Null(exception);
    }

    #endregion

    #region PerformFinalSaveAsync Tests

    [Fact]
    public async Task PerformFinalSaveAsync_WithNoProgressData_SkipsSave()
    {
        // Arrange - no StartAutoSave called, so no progress data

        // Act
        await _autoSaveService.PerformFinalSaveAsync();

        // Assert - SaveProgressAsync should not be called
        Assert.Equal(0, _progressService.SaveCallCount);
    }

    [Fact]
    public async Task PerformFinalSaveAsync_WithNoChanges_SkipsSave()
    {
        // Arrange - use timestamp definitely in the past
        var baseTime = DateTime.UtcNow.AddHours(-1);
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = baseTime
        };

        _autoSaveService.StartAutoSave(progressData);
        _progressService.SetSaveResult(true);

        // Perform first save to establish _lastSaveTime
        await _autoSaveService.PerformFinalSaveAsync();
        Assert.Equal(1, _progressService.SaveCallCount);

        // Act - try to save again without updating LastUpdated
        // (LastUpdated is still baseTime, but _lastSaveTime is now > baseTime)
        await Task.Delay(10); // Small delay to ensure _lastSaveTime is definitely after baseTime
        await _autoSaveService.PerformFinalSaveAsync();

        // Assert - SaveProgressAsync should still be 1 (no second save because no changes)
        Assert.Equal(1, _progressService.SaveCallCount);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Debug,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Final save skipped: no changes")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task PerformFinalSaveAsync_WithChanges_PerformsSave()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        _autoSaveService.StartAutoSave(progressData);
        _progressService.SetSaveResult(true);

        // Act
        await _autoSaveService.PerformFinalSaveAsync();

        // Assert
        Assert.Equal(1, _progressService.SaveCallCount);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Performing final save before disposal")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Final save succeeded")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task PerformFinalSaveAsync_WhenSaveFails_LogsWarning()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        _autoSaveService.StartAutoSave(progressData);
        _progressService.SetSaveResult(false);

        // Act
        await _autoSaveService.PerformFinalSaveAsync();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Final save failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task OnCriticalSaveError_AfterThreeConsecutiveFailures_FiresEvent()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        string? errorMessage = null;
        _autoSaveService.OnCriticalSaveError += (message) => errorMessage = message;

        _autoSaveService.StartAutoSave(progressData);
        _progressService.SetSaveResult(false);

        // Act - Simulate 3 consecutive failures via reflection (accessing HandleSaveResult)
        var handleSaveResultMethod = typeof(AutoSaveService)
            .GetMethod("HandleSaveResult", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var error = new ErrorInfo { Type = ErrorType.Error, Message = "Test error" };
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 1
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 2
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 3

        // Assert
        Assert.NotNull(errorMessage);
        Assert.Contains("Multiple save failures", errorMessage);
        Assert.Contains("Export bookmark", errorMessage);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Multiple consecutive auto-save failures")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleSaveResult_OnSuccess_ResetsConsecutiveFailures()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        string? errorMessage = null;
        _autoSaveService.OnCriticalSaveError += (message) => errorMessage = message;

        _autoSaveService.StartAutoSave(progressData);

        var handleSaveResultMethod = typeof(AutoSaveService)
            .GetMethod("HandleSaveResult", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        // Act - Simulate 2 failures, then success, then 2 more failures (should not trigger critical error)
        var error = new ErrorInfo { Type = ErrorType.Error, Message = "Test error" };
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 1
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 2
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { true, null, 10L });  // Success (resets counter)
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 1 (after reset)
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { false, error, 10L }); // Failure 2 (after reset)

        // Assert - critical error should not fire because counter was reset after success
        Assert.Null(errorMessage);
    }

    [Fact]
    public async Task HandleSaveResult_WhenSaveExceeds50ms_LogsPerformanceWarning()
    {
        // Arrange
        var handleSaveResultMethod = typeof(AutoSaveService)
            .GetMethod("HandleSaveResult", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        // Act - Simulate save that took 75ms
        handleSaveResultMethod!.Invoke(_autoSaveService, new object?[] { true, null, 75L });

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Auto-save exceeded 50ms target")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region DisposeAsync Tests

    [Fact]
    public async Task DisposeAsync_PerformsFinalSaveAndDisposesTimer()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        _autoSaveService.StartAutoSave(progressData);
        _progressService.SetSaveResult(true);

        // Act
        await _autoSaveService.DisposeAsync();

        // Assert - should perform final save
        Assert.Equal(1, _progressService.SaveCallCount);

        // Assert - should log disposal
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("AutoSaveService disposed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task DisposeAsync_WhenFinalSaveThrows_StillDisposesTimer()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            LastUpdated = DateTime.UtcNow
        };

        _autoSaveService.StartAutoSave(progressData);
        _progressService.SetSaveException(new Exception("Storage error"));

        // Act - should not throw
        var exception = await Record.ExceptionAsync(async () => await _autoSaveService.DisposeAsync());

        // Assert
        Assert.Null(exception);

        // Assert - should still log disposal despite error
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("AutoSaveService disposed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        // Assert - should log the error
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error during final save in DisposeAsync")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion

    #region Integration-Style Tests

    [Fact]
    public async Task AutoSaveWorkflow_CompleteScenario_WorksAsExpected()
    {
        // Arrange - use timestamps definitely in the past
        var baseTime = DateTime.UtcNow.AddHours(-1);
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            CompletedLessons = new List<int>(),
            LastUpdated = baseTime
        };

        _progressService.SetSaveResult(true);

        // Act - Start auto-save
        _autoSaveService.StartAutoSave(progressData);

        // Act - Perform final save (simulates user progress change)
        await _autoSaveService.PerformFinalSaveAsync();
        Assert.Equal(1, _progressService.SaveCallCount);

        // Act - Update progress with new timestamp AFTER first save and save again
        await Task.Delay(50); // Ensure time has advanced past the first save
        progressData.LastUpdated = DateTime.UtcNow; // Set to current time, which is after _lastSaveTime from first save
        progressData.CompletedLessons.Add(1);
        await _autoSaveService.PerformFinalSaveAsync();
        Assert.Equal(2, _progressService.SaveCallCount);

        // Act - Dispose (should NOT save again because LastUpdated hasn't changed since last save)
        await _autoSaveService.DisposeAsync();

        // Assert - SaveProgressAsync should be called exactly twice (no save on dispose because no changes)
        Assert.Equal(2, _progressService.SaveCallCount);

        // Assert - All lifecycle events logged
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Auto-save started")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("AutoSaveService disposed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    #endregion
}

/// <summary>
/// Testable wrapper for ProgressService that allows control over SaveProgressAsync behavior.
/// </summary>
public class TestableProgressService : ProgressService
{
    private bool _saveResult = true;
    private Exception? _saveException;
    public int SaveCallCount { get; private set; }

    public TestableProgressService(LocalStorageService storageService) : base(storageService)
    {
    }

    public void SetSaveResult(bool result)
    {
        _saveResult = result;
        _saveException = null;
    }

    public void SetSaveException(Exception exception)
    {
        _saveException = exception;
    }

    public override async Task<(bool success, ErrorInfo? error)> SaveProgressAsync(ProgressData data)
    {
        SaveCallCount++;

        if (_saveException != null)
        {
            return (false, new ErrorInfo
            {
                Type = ErrorType.Critical,
                Message = _saveException.Message
            });
        }

        // Simulate async operation
        await Task.Delay(1);

        if (_saveResult)
        {
            return (true, null);
        }
        else
        {
            return (false, new ErrorInfo
            {
                Type = ErrorType.Error,
                Message = "Test save failure"
            });
        }
    }
}
