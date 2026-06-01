using SilverTongue.Data;
using SilverTongue.Models;

namespace SilverTongue.Services;

/// <summary>
/// Service for calculating progress statistics and achievements.
/// </summary>
public class ProgressStatsService
{
    public ProgressStats CalculateStats(ProgressData progress)
    {
        var stats = new ProgressStats();

        // Overview Statistics
        var allLessons = LessonData.GetAllLessons();
        stats.TotalLessons = allLessons.Count;
        stats.CompletedLessonsCount = progress.CompletedLessons.Count;
        stats.CurrentLessonNumber = progress.CurrentLesson;
        stats.CompletionPercentage = stats.TotalLessons > 0
            ? Math.Round((double)stats.CompletedLessonsCount / stats.TotalLessons * 100, 1)
            : 0;
        stats.IsFluent = progress.Fluent;

        // Lesson Progress
        stats.LessonsCompleted = progress.CompletedLessons.Count;
        stats.LessonsInProgress = progress.CurrentLesson > 0 && !progress.CompletedLessons.Contains(progress.CurrentLesson) ? 1 : 0;
        stats.LessonsLocked = stats.TotalLessons - stats.LessonsCompleted - stats.LessonsInProgress;

        // Vocabulary Mastery
        var allVocab = VocabularyData.GetAllVocabulary();
        stats.TotalVocabularyWords = allVocab.Count;

        // Group vocabulary by category
        stats.WordsByCategory = allVocab
            .GroupBy(v => v.ThematicCategory)
            .ToDictionary(g => g.Key, g => g.Count());

        // Count mastered words (introduced in completed lessons)
        var completedLessonIds = progress.CompletedLessons.ToHashSet();
        var masteredWords = allVocab.Where(v =>
            v.IntroducedInLesson.HasValue &&
            completedLessonIds.Contains(v.IntroducedInLesson.Value)
        ).ToList();

        stats.MasteredByCategory = masteredWords
            .GroupBy(v => v.ThematicCategory)
            .ToDictionary(g => g.Key, g => g.Count());

        // Ensure all categories exist in MasteredByCategory
        foreach (var category in stats.WordsByCategory.Keys)
        {
            if (!stats.MasteredByCategory.ContainsKey(category))
            {
                stats.MasteredByCategory[category] = 0;
            }
        }

        // Assessment History
        var quizResults = progress.QuizResults.Values.Where(q => q.CompletedDate.HasValue).ToList();
        stats.QuizzesPassed = quizResults.Count(q => q.Passed);
        stats.QuizzesFailed = quizResults.Count(q => !q.Passed);
        stats.AverageQuizScore = quizResults.Any()
            ? Math.Round(quizResults.Average(q => q.Score), 1)
            : 0;

        // Recent quizzes (last 10)
        stats.RecentQuizzes = progress.QuizResults
            .Where(kvp => kvp.Value.CompletedDate.HasValue)
            .OrderByDescending(kvp => kvp.Value.CompletedDate)
            .Take(10)
            .Select(kvp =>
            {
                var lesson = LessonData.GetLesson(kvp.Key);
                return new QuizAttempt
                {
                    LessonId = kvp.Key,
                    LessonTitle = lesson?.Title ?? $"Lesson {kvp.Key}",
                    Score = kvp.Value.Score,
                    Passed = kvp.Value.Passed,
                    CompletedDate = kvp.Value.CompletedDate!.Value
                };
            })
            .ToList();

        // Final assessments
        if (progress.Assessments.TryGetValue("vocabulary", out var vocabAssessment))
        {
            stats.VocabularyAssessmentCompleted = vocabAssessment.Completed;
            stats.VocabularyAssessmentScore = vocabAssessment.Score;
        }

        if (progress.Assessments.TryGetValue("grammar", out var grammarAssessment))
        {
            stats.GrammarAssessmentCompleted = grammarAssessment.Completed;
            stats.GrammarAssessmentScore = grammarAssessment.Score;
        }

        // Learning Stats
        stats.TotalMinutesSpent = progress.TotalMinutesSpent;

        if (progress.SessionStartTime.HasValue)
        {
            stats.CurrentSessionMinutes = (int)(DateTime.UtcNow - progress.SessionStartTime.Value).TotalMinutes;
        }

        if (progress.FirstAccessDate.HasValue)
        {
            stats.DaysSinceStart = (int)(DateTime.UtcNow - progress.FirstAccessDate.Value).TotalDays;
        }

        // Estimate average session minutes (rough calculation)
        if (stats.DaysSinceStart > 0 && stats.TotalMinutesSpent > 0)
        {
            var estimatedSessions = Math.Max(1, progress.CompletedLessons.Count + quizResults.Count);
            stats.AverageMinutesPerSession = Math.Round((double)stats.TotalMinutesSpent / estimatedSessions, 1);
        }

        // Achievements
        var allAchievements = GetAllAchievements();
        var unlockedIds = progress.UnlockedAchievements.ToHashSet();

        stats.UnlockedAchievements = allAchievements
            .Where(a => unlockedIds.Contains(a.Id))
            .Select(a => new Achievement
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                Icon = a.Icon,
                IsUnlocked = true,
                Category = a.Category
            })
            .ToList();

        stats.LockedAchievements = allAchievements
            .Where(a => !unlockedIds.Contains(a.Id))
            .Select(a => new Achievement
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                Icon = a.Icon,
                IsUnlocked = false,
                Category = a.Category
            })
            .ToList();

        stats.TotalAchievements = allAchievements.Count;

        // Passages Read
        stats.PassagesRead = progress.PassagesRead.Count;
        stats.TotalPassages = PassageData.GetAllPassages().Count;

        return stats;
    }

    public List<Achievement> CheckAndUnlockAchievements(ProgressData progress)
    {
        var newlyUnlocked = new List<Achievement>();
        var allAchievements = GetAllAchievements();
        var unlockedIds = progress.UnlockedAchievements.ToHashSet();

        foreach (var achievement in allAchievements)
        {
            if (unlockedIds.Contains(achievement.Id))
                continue; // Already unlocked

            bool shouldUnlock = achievement.Id switch
            {
                "first_lesson" => progress.CompletedLessons.Count >= 1,
                "five_lessons" => progress.CompletedLessons.Count >= 5,
                "ten_lessons" => progress.CompletedLessons.Count >= 10,
                "twenty_lessons" => progress.CompletedLessons.Count >= 20,
                "all_lessons" => progress.CompletedLessons.Count >= 45,
                "first_quiz_pass" => progress.QuizResults.Values.Any(q => q.Passed),
                "ten_quizzes" => progress.QuizResults.Values.Count(q => q.Passed) >= 10,
                "perfect_quiz" => progress.QuizResults.Values.Any(q => q.Score == 100),
                "vocab_master" => progress.Assessments.TryGetValue("vocabulary", out var v) && v.Completed && v.Score >= 90,
                "grammar_master" => progress.Assessments.TryGetValue("grammar", out var g) && g.Completed && g.Score >= 90,
                "fluency_achieved" => progress.Fluent,
                "fast_learner" => progress.CompletedLessons.Count >= 10 && progress.TotalMinutesSpent < 300, // 10 lessons in under 5 hours
                "dedicated_student" => progress.TotalMinutesSpent >= 600, // 10+ hours spent
                "passage_reader" => progress.PassagesRead.Count >= 5,
                "all_passages" => progress.PassagesRead.Count >= 20,
                _ => false
            };

            if (shouldUnlock)
            {
                progress.UnlockedAchievements.Add(achievement.Id);
                achievement.IsUnlocked = true;
                achievement.UnlockedDate = DateTime.UtcNow;
                newlyUnlocked.Add(achievement);
            }
        }

        return newlyUnlocked;
    }

    private List<Achievement> GetAllAchievements()
    {
        return new List<Achievement>
        {
            new Achievement
            {
                Id = "first_lesson",
                Title = "First Steps",
                Description = "Complete your first lesson",
                Icon = "🌱",
                Category = "Lessons"
            },
            new Achievement
            {
                Id = "five_lessons",
                Title = "Early Progress",
                Description = "Complete 5 lessons",
                Icon = "📚",
                Category = "Lessons"
            },
            new Achievement
            {
                Id = "ten_lessons",
                Title = "Committed Learner",
                Description = "Complete 10 lessons",
                Icon = "🎓",
                Category = "Lessons"
            },
            new Achievement
            {
                Id = "twenty_lessons",
                Title = "Halfway There",
                Description = "Complete 20 lessons",
                Icon = "⚡",
                Category = "Lessons"
            },
            new Achievement
            {
                Id = "all_lessons",
                Title = "Lesson Master",
                Description = "Complete all 45 lessons",
                Icon = "👑",
                Category = "Lessons"
            },
            new Achievement
            {
                Id = "first_quiz_pass",
                Title = "Quiz Champion",
                Description = "Pass your first quiz",
                Icon = "✓",
                Category = "Quizzes"
            },
            new Achievement
            {
                Id = "ten_quizzes",
                Title = "Quiz Veteran",
                Description = "Pass 10 quizzes",
                Icon = "💯",
                Category = "Quizzes"
            },
            new Achievement
            {
                Id = "perfect_quiz",
                Title = "Perfect Score",
                Description = "Get 100% on any quiz",
                Icon = "🌟",
                Category = "Quizzes"
            },
            new Achievement
            {
                Id = "vocab_master",
                Title = "Vocabulary Master",
                Description = "Score 90%+ on vocabulary assessment",
                Icon = "📖",
                Category = "Assessments"
            },
            new Achievement
            {
                Id = "grammar_master",
                Title = "Grammar Master",
                Description = "Score 90%+ on grammar assessment",
                Icon = "✍️",
                Category = "Assessments"
            },
            new Achievement
            {
                Id = "fluency_achieved",
                Title = "Fluency Achieved!",
                Description = "Pass both final assessments and achieve fluency",
                Icon = "🏆",
                Category = "Certification"
            },
            new Achievement
            {
                Id = "fast_learner",
                Title = "Fast Learner",
                Description = "Complete 10 lessons in under 5 hours",
                Icon = "⚡",
                Category = "Special"
            },
            new Achievement
            {
                Id = "dedicated_student",
                Title = "Dedicated Student",
                Description = "Spend 10+ hours learning",
                Icon = "⏰",
                Category = "Special"
            },
            new Achievement
            {
                Id = "passage_reader",
                Title = "Passage Reader",
                Description = "Read 5 passages from the books",
                Icon = "📜",
                Category = "Reading"
            },
            new Achievement
            {
                Id = "all_passages",
                Title = "Master Reader",
                Description = "Read all 20 passages",
                Icon = "📚",
                Category = "Reading"
            }
        };
    }
}
