using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using MudBlazor;
using MudBlazor.Services;
using SilverTongue.Models;
using SilverTongue.Services;
using Xunit;

namespace SilverTongue.Tests.Components;

/// <summary>
/// Unit tests for App.razor session restoration functionality covering:
/// - Returning user detection
/// - Welcome back messaging
/// - Elapsed time formatting
/// - Navigation to current lesson
/// - New user handling
/// </summary>
public class AppSessionRestorationTests : TestContext
{
    private readonly Mock<IJSRuntime> _mockJSRuntime;
    private readonly Mock<ISnackbar> _mockSnackbar;
    private readonly TestableProgressService _progressService;
    private readonly AutoSaveService _autoSaveService;

    public AppSessionRestorationTests()
    {
        _mockJSRuntime = new Mock<IJSRuntime>();
        _mockSnackbar = new Mock<ISnackbar>();

        var localStorageService = new LocalStorageService(_mockJSRuntime.Object);
        _progressService = new TestableProgressService(localStorageService);
        _autoSaveService = new AutoSaveService(Mock.Of<Microsoft.Extensions.Logging.ILogger<AutoSaveService>>(), _progressService);

        // Register services in TestContext
        Services.AddSingleton(_progressService);
        Services.AddSingleton(localStorageService);
        Services.AddSingleton(_autoSaveService);
        Services.AddSingleton(_mockSnackbar.Object);
        Services.AddSingleton(_mockJSRuntime.Object);
        Services.AddMudServices();
    }

    #region Returning User Detection Tests

    [Fact]
    public async Task OnInitializedAsync_WithReturningUser_DetectsCorrectly()
    {
        // Arrange
        var returningUserProgress = new ProgressData
        {
            CurrentLesson = 3,
            CompletedLessons = new List<int> { 1, 2 },
            LastUpdated = DateTime.UtcNow.AddHours(-2)
        };

        _progressService.SetSaveSuccess(true);
        _progressService.SetLoadResult((true, returningUserProgress));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Snackbar should have been called with welcome message
        _mockSnackbar.Verify(s => s.Add(
            It.Is<string>(msg => msg.Contains("Welcome back")),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Once);
    }

    [Fact]
    public async Task OnInitializedAsync_WithNewUser_NoWelcomeMessage()
    {
        // Arrange
        var newUserProgress = new ProgressData
        {
            CurrentLesson = 1,
            CompletedLessons = new List<int>(),
            LastUpdated = DateTime.UtcNow
        };

        _progressService.SetLoadResult((true, newUserProgress));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Snackbar should NOT have been called
        _mockSnackbar.Verify(s => s.Add(
            It.IsAny<string>(),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Never);
    }

    [Fact]
    public async Task OnInitializedAsync_WithCompletedLessonsButCurrentLessonOne_IsReturningUser()
    {
        // Arrange - Edge case: CurrentLesson is 1 but user has completed lessons
        var progressData = new ProgressData
        {
            CurrentLesson = 1,
            CompletedLessons = new List<int> { 1 },  // Has completed lesson 1
            LastUpdated = DateTime.UtcNow.AddDays(-1)
        };

        _progressService.SetLoadResult((true, progressData));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Should show welcome message because CompletedLessons.Count > 0
        _mockSnackbar.Verify(s => s.Add(
            It.Is<string>(msg => msg.Contains("Welcome back")),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Once);
    }

    #endregion

    #region Elapsed Time Formatting Tests

    [Theory]
    [InlineData(0, 30, "moments ago")]       // 30 seconds
    [InlineData(0, 59, "moments ago")]       // 59 seconds
    [InlineData(1, 0, "1 minute ago")]       // 1 minute
    [InlineData(5, 0, "5 minutes ago")]      // 5 minutes
    [InlineData(59, 0, "59 minutes ago")]    // 59 minutes
    [InlineData(60, 0, "1 hour ago")]        // 1 hour
    [InlineData(120, 0, "2 hours ago")]      // 2 hours
    [InlineData(1440, 0, "1 day ago")]       // 1 day (1440 minutes)
    [InlineData(2880, 0, "2 days ago")]      // 2 days
    public async Task RestoreSession_FormatsElapsedTimeCorrectly(int totalMinutes, int additionalSeconds, string expected)
    {
        // Arrange
        var lastUpdated = DateTime.UtcNow.AddMinutes(-totalMinutes).AddSeconds(-additionalSeconds);
        var progressData = new ProgressData
        {
            CurrentLesson = 2,
            CompletedLessons = new List<int> { 1 },
            LastUpdated = lastUpdated
        };

        _progressService.SetLoadResult((true, progressData));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Snackbar message should contain the expected time format
        _mockSnackbar.Verify(s => s.Add(
            It.Is<string>(msg => msg.Contains(expected)),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Once);
    }

    [Fact]
    public async Task RestoreSession_WithFutureTimestamp_ShowsMomentsAgo()
    {
        // Arrange - LastUpdated is in the future (clock skew scenario)
        var progressData = new ProgressData
        {
            CurrentLesson = 2,
            CompletedLessons = new List<int> { 1 },
            LastUpdated = DateTime.UtcNow.AddHours(1)  // Future timestamp
        };

        _progressService.SetLoadResult((true, progressData));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Should show "moments ago" (clamped to prevent negative time)
        _mockSnackbar.Verify(s => s.Add(
            It.Is<string>(msg => msg.Contains("moments ago")),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Once);
    }

    #endregion

    #region Welcome Message Content Tests

    [Fact]
    public async Task RestoreSession_IncludesLessonName()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 2,  // "Basic Sentence Construction"
            CompletedLessons = new List<int> { 1 },
            LastUpdated = DateTime.UtcNow.AddHours(-1)
        };

        _progressService.SetLoadResult((true, progressData));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Should include lesson name from LessonData
        _mockSnackbar.Verify(s => s.Add(
            It.Is<string>(msg => msg.Contains("Basic Sentence Construction")),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Once);
    }

    [Fact]
    public async Task RestoreSession_WithInvalidLessonId_UsesGenericLessonName()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 999,  // Invalid lesson ID
            CompletedLessons = new List<int> { 1 },
            LastUpdated = DateTime.UtcNow.AddHours(-1)
        };

        _progressService.SetLoadResult((true, progressData));

        // Act
        var cut = RenderComponent<App>();

        // Allow async initialization to complete
        await Task.Delay(100);

        // Assert - Should use fallback "Lesson 999"
        _mockSnackbar.Verify(s => s.Add(
            It.Is<string>(msg => msg.Contains("Lesson 999")),
            Severity.Info,
            It.IsAny<Action<SnackbarOptions>>()),
            Times.Once);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task RestoreSession_WhenExceptionThrown_DoesNotCrashApp()
    {
        // Arrange
        var progressData = new ProgressData
        {
            CurrentLesson = 2,
            CompletedLessons = new List<int> { 1 },
            LastUpdated = DateTime.UtcNow.AddHours(-1)
        };

        _progressService.SetLoadResult((true, progressData));

        // Setup Snackbar to throw exception
        _mockSnackbar.Setup(s => s.Add(
                It.IsAny<string>(),
                Severity.Info,
                It.IsAny<Action<SnackbarOptions>>()))
            .Throws(new InvalidOperationException("Snackbar error"));

        // Act & Assert - Should not throw, app should still load
        var exception = await Record.ExceptionAsync(async () =>
        {
            var cut = RenderComponent<App>();
            await Task.Delay(100);
        });

        Assert.Null(exception);
    }

    #endregion
}

/// <summary>
/// Testable wrapper for ProgressService that allows controlling save/load behavior.
/// </summary>
public class TestableProgressService : ProgressService
{
    private bool _saveSuccess = true;
    private (bool success, ProgressData? data) _loadResult = (true, null);

    public TestableProgressService(LocalStorageService storageService) : base(storageService)
    {
    }

    public void SetSaveSuccess(bool success)
    {
        _saveSuccess = success;
    }

    public void SetLoadResult((bool success, ProgressData? data) result)
    {
        _loadResult = result;
    }

    public override async Task<(bool success, ErrorInfo? error)> SaveProgressAsync(ProgressData data)
    {
        if (_saveSuccess)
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

    public new async Task<(bool success, ProgressData data)> LoadProgressAsync()
    {
        if (_loadResult.data != null)
        {
            return (_loadResult.success, _loadResult.data);
        }
        else
        {
            return (true, new ProgressData
            {
                Version = 1,
                CurrentLesson = 1,
                CompletedLessons = new List<int>(),
                QuizResults = new Dictionary<int, QuizResult>(),
                Assessments = new Dictionary<string, Assessment>(),
                Fluent = false,
                LastUpdated = DateTime.UtcNow
            });
        }
    }
}
