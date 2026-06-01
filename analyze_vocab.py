import re
from collections import defaultdict

# Parse ExerciseData.cs to extract tested words per lesson
def parse_exercise_data(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    tested_words = defaultdict(set)
    current_lesson = None

    # Find all Translation exercises with "Translate to English:" prompts
    # These test Premortal words
    pattern = r'LessonId = (\d+),\s*Type = ExerciseType\.Translation,\s*Prompt = "Translate to English: ([^"]+)"'
    matches = re.findall(pattern, content, re.MULTILINE | re.DOTALL)

    for lesson_id, word in matches:
        lesson_num = int(lesson_id)
        if lesson_num <= 20:
            # Extract just the word, not the whole phrase
            word = word.strip()
            tested_words[lesson_num].add(word)

    return tested_words

# Parse LessonData.cs to extract vocabulary words per lesson
def parse_lesson_data(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    lesson_vocab = {}

    # Find each lesson block
    lesson_pattern = r'\{\s*(\d+),\s*new Lesson\s*\{.*?VocabularyWords = new List<string>\s*\{(.*?)\},'
    matches = re.findall(lesson_pattern, content, re.MULTILINE | re.DOTALL)

    for lesson_id, vocab_block in matches:
        lesson_num = int(lesson_id)
        if lesson_num <= 20:
            # Extract vocabulary words - they're in format: "Word (pronunciation) - meaning"
            vocab_lines = re.findall(r'"([^"]+)"', vocab_block)
            words = set()
            for line in vocab_lines:
                # Extract just the word (before the pronunciation)
                match = re.match(r'([^\s(]+)', line)
                if match:
                    words.add(match.group(1))
            lesson_vocab[lesson_num] = words

    return lesson_vocab

# Main analysis
exercise_file = r'C:\src\repos\github\SilverTongue\SilverTongue\Data\ExerciseData.cs'
lesson_file = r'C:\src\repos\github\SilverTongue\SilverTongue\Data\LessonData.cs'

tested_words = parse_exercise_data(exercise_file)
lesson_vocab = parse_lesson_data(lesson_file)

print("=" * 80)
print("VOCABULARY ANALYSIS: Words Tested but NOT in Lesson VocabularyWords")
print("=" * 80)
print()

found_issues = False

for lesson in range(1, 21):
    if lesson in tested_words and lesson in lesson_vocab:
        tested = tested_words[lesson]
        vocab = lesson_vocab[lesson]

        # Find words tested but not in vocabulary
        missing = tested - vocab

        # Filter out particles and multi-word phrases
        missing_words = [w for w in missing if not w.startswith("e'") and not w.startswith("i ") and " " in w == False]

        if missing_words:
            found_issues = True
            print(f"LESSON {lesson}:")
            print(f"  Words in VocabularyWords: {sorted(vocab)}")
            print(f"  Words tested in exercises: {sorted(tested)}")
            print(f"  MISSING from VocabularyWords: {sorted(missing_words)}")
            print()

if not found_issues:
    print("No issues found! All tested words are in the vocabulary lists.")
else:
    print("=" * 80)
    print("Analysis complete.")
