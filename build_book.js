const fs = require('fs');
const path = require('path');

// File paths
const LESSON_FILE = 'C:\\src\\repos\\github\\SilverTongue\\SilverTongue\\Data\\LessonData.cs';
const EXERCISE_FILE = 'C:\\src\\repos\\github\\SilverTongue\\SilverTongue\\Data\\ExerciseData.cs';
const ORIGINAL_BOOK = 'C:\\src\\repos\\github\\SilverTongue\\RememberingPremortaltxt.txt';
const OUTPUT_FILE = 'C:\\src\\repos\\github\\SilverTongue\\RememberingPremortal_COMPLETE.txt';

console.log('Building comprehensive Premortal book...');

// Read files
const lessonData = fs.readFileSync(LESSON_FILE, 'utf8');
const exerciseData = fs.readFileSync(EXERCISE_FILE, 'utf8');
const originalBook = fs.readFileSync(ORIGINAL_BOOK, 'utf8');

// Extract intro and chapters 1-4 (everything before Chapter 5)
const chapter5Match = originalBook.match(/([\s\S]*?)(Chapter 5:[\s\S]*?)(Chapter 6:|Appendix:)/);
let introAndChapters1to4 = '';
let dictionaryAndAhriSong = '';
let chapter6Plus = '';

// Find key positions
const ch5Index = originalBook.indexOf('Chapter 5:');
const dictIndex = originalBook.indexOf('Appendix II: Complete Premortal Dictionary');
const ch6Index = originalBook.indexOf('Chapter 6:');

if (ch5Index !== -1) {
    // Everything before Chapter 5
    introAndChapters1to4 = originalBook.substring(0, ch5Index);
}

if (dictIndex !== -1 && ch6Index !== -1) {
    // Dictionary and Ahri's Song (between dictionary and Chapter 6)
    dictionaryAndAhriSong = originalBook.substring(dictIndex, ch6Index);
}

if (ch6Index !== -1) {
    // Chapter 6 onwards (to end of file)
    chapter6Plus = originalBook.substring(ch6Index);
}

console.log(`Extracted intro and chapters 1-4: ${introAndChapters1to4.length} characters`);
console.log(`Extracted dictionary and Ahri's Song: ${dictionaryAndAhriSong.length} characters`);
console.log(`Extracted chapter 6+: ${chapter6Plus.length} characters`);

// Function to parse C# verbatim strings
function parseCSharpString(str) {
    if (!str) return '';

    // Handle verbatim strings (@"...")
    if (str.startsWith('@"')) {
        str = str.substring(2);
        if (str.endsWith('"')) {
            str = str.substring(0, str.length - 1);
        }
        // Replace escaped quotes
        str = str.replace(/""/g, '"');
        return str;
    }

    // Handle regular strings
    if (str.startsWith('"') && str.endsWith('"')) {
        str = str.substring(1, str.length - 1);
        // Handle escape sequences
        str = str.replace(/\\n/g, '\n');
        str = str.replace(/\\t/g, '\t');
        str = str.replace(/\\"/g, '"');
        str = str.replace(/\\\\/g, '\\');
        return str;
    }

    return str;
}

// Extract lessons
function extractLessons(data) {
    const lessons = [];

    // Find all lesson blocks
    const lessonRegex = /new Lesson\s*\{([^}]+(?:\{[^}]*\}[^}]*)*)\}/g;
    let match;

    // Simpler approach: split by "new Lesson"
    const lessonBlocks = data.split(/new Lesson\s*\{/);

    for (let i = 1; i < lessonBlocks.length; i++) {
        const block = lessonBlocks[i];

        // Extract lesson properties
        const lesson = {};

        // ID
        const idMatch = block.match(/Id = (\d+)/);
        if (idMatch) lesson.id = parseInt(idMatch[1]);

        // Title
        const titleMatch = block.match(/Title = @?"([^"]+)"/);
        if (titleMatch) lesson.title = titleMatch[1];

        // Content (verbatim string, can be multiline)
        const contentMatch = block.match(/Content = @"([\s\S]*?)"\s*,\s*Vocabulary/);
        if (contentMatch) {
            lesson.content = contentMatch[1].replace(/""/g, '"');
        }

        // Vocabulary
        const vocabMatch = block.match(/VocabularyWords = new List<string>\s*\{([^}]+)\}/);
        if (vocabMatch) {
            const vocabStr = vocabMatch[1];
            lesson.vocabulary = vocabStr.split('"').filter((_, i) => i % 2 === 1);
        }

        // Grammar Rules
        const grammarMatch = block.match(/GrammarRules = new List<string>\s*\{([^}]+)\}/);
        if (grammarMatch) {
            const grammarStr = grammarMatch[1];
            lesson.grammar = grammarStr.split('"').filter((_, i) => i % 2 === 1);
        }

        // Cultural Context
        const culturalMatch = block.match(/CulturalContext = "([^"]+)"/);
        if (culturalMatch) {
            lesson.cultural = culturalMatch[1];
        }

        if (lesson.id) {
            lessons.push(lesson);
        }
    }

    return lessons.sort((a, b) => a.id - b.id);
}

// Extract exercises
function extractExercises(data) {
    const exercises = [];

    // Split by "new Exercise"
    const exerciseBlocks = data.split(/new Exercise\s*\{/);

    for (let i = 1; i < exerciseBlocks.length; i++) {
        const block = exerciseBlocks[i];

        const exercise = {};

        // ID
        const idMatch = block.match(/Id = (\d+)/);
        if (idMatch) exercise.id = parseInt(idMatch[1]);

        // LessonId
        const lessonMatch = block.match(/LessonId = (\d+)/);
        if (lessonMatch) exercise.lessonId = parseInt(lessonMatch[1]);

        // Type
        const typeMatch = block.match(/Type = ExerciseType\.(\w+)/);
        if (typeMatch) exercise.type = typeMatch[1];

        // Prompt
        const promptMatch = block.match(/Prompt = "([^"]+)"/);
        if (promptMatch) exercise.prompt = promptMatch[1];

        // CorrectAnswer
        const answerMatch = block.match(/CorrectAnswer = "([^"]+)"/);
        if (answerMatch) exercise.answer = answerMatch[1];

        // Explanation
        const explainMatch = block.match(/Explanation = "([^"]+)"/);
        if (explainMatch) exercise.explanation = explainMatch[1];

        // Hints
        const hintsMatch = block.match(/Hints = new List<string>\s*\{([^}]+)\}/);
        if (hintsMatch) {
            const hintsStr = hintsMatch[1];
            exercise.hints = hintsStr.split('"').filter((_, i) => i % 2 === 1);
        }

        // Variations
        const varMatch = block.match(/Variations = new List<string>\s*\{([^}]+)\}/);
        if (varMatch) {
            const varStr = varMatch[1];
            exercise.variations = varStr.split('"').filter((_, i) => i % 2 === 1).filter(v => v.length > 0);
        }

        // Grammar Options
        const optMatch = block.match(/GrammarOptions = new List<string>\s*\{([^}]*)\}/s);
        if (optMatch) {
            const optStr = optMatch[1];
            exercise.grammarOptions = optStr.split('"').filter((_, i) => i % 2 === 1).filter(v => v.length > 0);
        }

        if (exercise.id && exercise.lessonId) {
            exercises.push(exercise);
        }
    }

    return exercises.sort((a, b) => {
        if (a.lessonId !== b.lessonId) return a.lessonId - b.lessonId;
        return a.id - b.id;
    });
}

console.log('Parsing lessons...');
const lessons = extractLessons(lessonData);
console.log(`Found ${lessons.length} lessons`);

console.log('Parsing exercises...');
const exercises = extractExercises(exerciseData);
console.log(`Found ${exercises.length} exercises`);

// Group exercises by lesson
const exercisesByLesson = {};
exercises.forEach(ex => {
    if (!exercisesByLesson[ex.lessonId]) {
        exercisesByLesson[ex.lessonId] = [];
    }
    exercisesByLesson[ex.lessonId].push(ex);
});

// Build the new book
let newBook = introAndChapters1to4;

// Add comprehensive Chapter 5
newBook += `\n\nChapter 5: Comprehensive Lessons and Exercises

This chapter contains all ${lessons.length} structured lessons from the SilverTongue language learning curriculum. Each lesson builds upon the previous ones, introducing new vocabulary, grammar concepts, and cultural context. Practice exercises follow each lesson to reinforce your understanding.

`;

// Add each lesson with its exercises
lessons.forEach((lesson, index) => {
    newBook += `\n${'='.repeat(80)}\n`;
    newBook += `LESSON ${lesson.id}: ${lesson.title}\n`;
    newBook += `${'='.repeat(80)}\n\n`;

    // Content
    if (lesson.content) {
        newBook += lesson.content + '\n\n';
    }

    // Vocabulary
    if (lesson.vocabulary && lesson.vocabulary.length > 0) {
        newBook += `**Vocabulary Words:**\n`;
        lesson.vocabulary.forEach(word => {
            newBook += `- ${word}\n`;
        });
        newBook += '\n';
    }

    // Grammar Rules
    if (lesson.grammar && lesson.grammar.length > 0) {
        newBook += `**Grammar Rules:**\n`;
        lesson.grammar.forEach(rule => {
            newBook += `- ${rule}\n`;
        });
        newBook += '\n';
    }

    // Cultural Context
    if (lesson.cultural) {
        newBook += `**Cultural Context:**\n${lesson.cultural}\n\n`;
    }

    // Add exercises for this lesson
    const lessonExercises = exercisesByLesson[lesson.id] || [];
    if (lessonExercises.length > 0) {
        newBook += `\n${'~'.repeat(80)}\n`;
        newBook += `PRACTICE EXERCISES FOR LESSON ${lesson.id}\n`;
        newBook += `${'~'.repeat(80)}\n\n`;

        lessonExercises.forEach((ex, exIndex) => {
            newBook += `Exercise ${exIndex + 1} (Type: ${ex.type}):\n`;
            newBook += `Q: ${ex.prompt}\n`;
            newBook += `A: ${ex.answer}\n`;

            if (ex.explanation) {
                newBook += `Explanation: ${ex.explanation}\n`;
            }

            if (ex.variations && ex.variations.length > 0) {
                newBook += `Also acceptable: ${ex.variations.join(', ')}\n`;
            }

            if (ex.grammarOptions && ex.grammarOptions.length > 0) {
                newBook += `Options:\n`;
                ex.grammarOptions.forEach(opt => {
                    newBook += `  - ${opt}\n`;
                });
            }

            if (ex.hints && ex.hints.length > 0) {
                newBook += `Hints:\n`;
                ex.hints.forEach(hint => {
                    newBook += `  - ${hint}\n`;
                });
            }

            newBook += '\n';
        });
    }
});

// Add Dictionary and Ahri's Song
newBook += '\n\n' + dictionaryAndAhriSong;

// Add Chapter 6 and remaining content
newBook += '\n\n' + chapter6Plus;

// Write the new book
console.log('Writing new book...');
fs.writeFileSync(OUTPUT_FILE, newBook, 'utf8');

console.log(`\nComplete! New book created at: ${OUTPUT_FILE}`);
console.log(`Total size: ${newBook.length} characters`);
console.log(`Lessons included: ${lessons.length}`);
console.log(`Exercises included: ${exercises.length}`);
