#r "C:\src\repos\github\SilverTongue\SilverTongue\bin\Debug\net10.0\SilverTongue.dll"

using SilverTongue.Data;
using System;
using System.Linq;

Console.WriteLine("=== Premortal Language Implementation Verification ===\n");

// Check vocabulary count
var vocabulary = VocabularyData.GetAllVocabulary();
var vocabCount = vocabulary.Count;
Console.WriteLine($"1. Vocabulary Count: {vocabCount}");
Console.WriteLine($"   Expected: 300");
Console.WriteLine($"   Status: {(vocabCount == 300 ? "✓ PASS" : "✗ FAIL")}\n");

// Check lesson count
var lessons = LessonData.GetAllLessons();
var lessonCount = lessons.Count;
Console.WriteLine($"2. Lesson Count: {lessonCount}");
Console.WriteLine($"   Expected: 65");
Console.WriteLine($"   Status: {(lessonCount == 65 ? "✓ PASS" : "✗ FAIL")}\n");

// Check OrderIndex is sequential
var orderIndices = lessons.Select(l => l.OrderIndex).OrderBy(x => x).ToList();
var expectedSequence = Enumerable.Range(1, lessonCount).ToList();
var isSequential = orderIndices.SequenceEqual(expectedSequence);
Console.WriteLine($"3. Lesson OrderIndex Sequential (1-{lessonCount}): {isSequential}");
Console.WriteLine($"   Status: {(isSequential ? "✓ PASS" : "✗ FAIL")}\n");

// Check for gaps or duplicates in OrderIndex
if (!isSequential)
{
    var gaps = expectedSequence.Except(orderIndices).ToList();
    var duplicates = orderIndices.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();

    if (gaps.Any())
        Console.WriteLine($"   Gaps found: {string.Join(", ", gaps)}");
    if (duplicates.Any())
        Console.WriteLine($"   Duplicates found: {string.Join(", ", duplicates)}\n");
}

// Check new vocabulary IDs (284-300)
var newVocabIds = vocabulary.Where(v => v.Id >= 284 && v.Id <= 300).OrderBy(v => v.Id).ToList();
Console.WriteLine($"4. New Vocabulary Words (IDs 284-300): {newVocabIds.Count}");
Console.WriteLine($"   Expected: 17");
Console.WriteLine($"   Status: {(newVocabIds.Count == 17 ? "✓ PASS" : "✗ FAIL")}");

if (newVocabIds.Count == 17)
{
    Console.WriteLine("\n   New Words:");
    foreach (var word in newVocabIds)
    {
        Console.WriteLine($"   - ID {word.Id}: {word.PremortalWord} ({word.Meanings[0]})");
    }
}
Console.WriteLine();

// Check new lesson IDs (61-65)
var newLessonIds = lessons.Where(l => l.Id >= 61 && l.Id <= 65).OrderBy(l => l.OrderIndex).ToList();
Console.WriteLine($"5. New Composition Lessons (IDs 61-65): {newLessonIds.Count}");
Console.WriteLine($"   Expected: 5");
Console.WriteLine($"   Status: {(newLessonIds.Count == 5 ? "✓ PASS" : "✗ FAIL")}");

if (newLessonIds.Count == 5)
{
    Console.WriteLine("\n   New Lessons:");
    foreach (var lesson in newLessonIds)
    {
        Console.WriteLine($"   - Lesson {lesson.Id} (Order {lesson.OrderIndex}): {lesson.Title}");
    }
}
Console.WriteLine();

// Summary
var allTestsPassed = vocabCount == 300 && lessonCount == 65 && isSequential &&
                     newVocabIds.Count == 17 && newLessonIds.Count == 5;

Console.WriteLine("=== VERIFICATION SUMMARY ===");
Console.WriteLine($"Overall Status: {(allTestsPassed ? "✓ ALL TESTS PASSED" : "✗ SOME TESTS FAILED")}");
Console.WriteLine($"\nImplementation complete!");
