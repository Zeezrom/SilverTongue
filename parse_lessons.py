import re
import json

def parse_csharp_string(text):
    """Parse C# string literal, handling @-strings and escape sequences"""
    if text.startswith('@"') and text.endswith('"'):
        # Verbatim string - remove @" and trailing "
        content = text[2:-1]
        # Replace "" with "
        content = content.replace('""', '"')
        return content
    elif text.startswith('"') and text.endswith('"'):
        # Regular string
        content = text[1:-1]
        # Handle escape sequences
        content = content.replace('\\n', '\n')
        content = content.replace('\\t', '\t')
        content = content.replace('\\"', '"')
        content = content.replace('\\\\', '\\')
        return content
    return text

def extract_list_items(content, start_idx):
    """Extract items from a C# list"""
    items = []
    in_string = False
    current_item = ""
    depth = 0
    i = start_idx

    while i < len(content):
        char = content[i]

        if char == '{':
            depth += 1
        elif char == '}':
            depth -= 1
            if depth == 0:
                if current_item.strip():
                    items.append(parse_csharp_string(current_item.strip()))
                break
        elif char == '"':
            if i > 0 and content[i-1] == '@':
                # Start of verbatim string
                in_string = True
                current_item += char
            elif in_string and i + 1 < len(content) and content[i+1] == '"':
                # Escaped quote in verbatim string
                current_item += '""'
                i += 1
            elif in_string:
                # End of verbatim string
                in_string = False
                current_item += char
                if current_item.strip().startswith('@"'):
                    items.append(parse_csharp_string(current_item.strip()))
                    current_item = ""
            else:
                # Regular string
                current_item += char
                if not in_string:
                    in_string = True
                else:
                    in_string = False
                    if current_item.strip().startswith('"'):
                        items.append(parse_csharp_string(current_item.strip()))
                        current_item = ""
        elif char == ',' and not in_string:
            if current_item.strip():
                items.append(parse_csharp_string(current_item.strip()))
            current_item = ""
        elif not in_string or in_string:
            current_item += char

        i += 1

    return items

def parse_lessons(filename):
    """Parse LessonData.cs file"""
    with open(filename, 'r', encoding='utf-8') as f:
        content = f.read()

    lessons = []

    # Find all lesson blocks
    lesson_pattern = r'{\s*Id = (\d+),.*?RequiredForCompletion = (true|false)\s*}'
    matches = re.finditer(r'new Lesson\s*{', content, re.DOTALL)

    for match in matches:
        start = match.start()
        # Find the matching closing brace
        depth = 0
        i = match.end()
        while i < len(content):
            if content[i] == '{':
                depth += 1
            elif content[i] == '}':
                if depth == 0:
                    break
                depth -= 1
            i += 1

        lesson_text = content[start:i+1]

        # Extract fields
        lesson = {}

        # ID
        id_match = re.search(r'Id = (\d+)', lesson_text)
        if id_match:
            lesson['id'] = int(id_match.group(1))

        # Title
        title_match = re.search(r'Title = (@?"[^"]*")', lesson_text)
        if title_match:
            lesson['title'] = parse_csharp_string(title_match.group(1))

        # Content
        content_match = re.search(r'Content = (@?"(?:[^"\\]|\\.)*"(?:\s*\+\s*@?"(?:[^"\\]|\\.)*")*)', lesson_text, re.DOTALL)
        if not content_match:
            # Try multiline verbatim string
            content_match = re.search(r'Content = @"(.*?)"(?=,\s*Vocabulary|\s*VocabularyWords)', lesson_text, re.DOTALL)
            if content_match:
                lesson['content'] = content_match.group(1).replace('""', '"')
        else:
            lesson['content'] = parse_csharp_string(content_match.group(1))

        # VocabularyWords
        vocab_match = re.search(r'VocabularyWords = new List<string>\s*{', lesson_text)
        if vocab_match:
            vocab_items = extract_list_items(lesson_text, vocab_match.end())
            lesson['vocabulary'] = vocab_items

        # GrammarRules
        grammar_match = re.search(r'GrammarRules = new List<string>\s*{', lesson_text)
        if grammar_match:
            grammar_items = extract_list_items(lesson_text, grammar_match.end())
            lesson['grammar'] = grammar_items

        # CulturalContext
        cultural_match = re.search(r'CulturalContext = (@?"[^"]*")', lesson_text)
        if cultural_match:
            lesson['cultural'] = parse_csharp_string(cultural_match.group(1))

        lessons.append(lesson)

    return sorted(lessons, key=lambda x: x.get('id', 0))

def parse_exercises(filename):
    """Parse ExerciseData.cs file"""
    with open(filename, 'r', encoding='utf-8') as f:
        content = f.read()

    exercises = []

    # Find all exercise blocks
    matches = re.finditer(r'new Exercise\s*{', content, re.DOTALL)

    for match in matches:
        start = match.start()
        # Find the matching closing brace
        depth = 0
        i = match.end()
        while i < len(content):
            if content[i] == '{':
                depth += 1
            elif content[i] == '}':
                if depth == 0:
                    break
                depth -= 1
            i += 1

        exercise_text = content[start:i+1]

        # Extract fields
        exercise = {}

        # ID
        id_match = re.search(r'Id = (\d+)', exercise_text)
        if id_match:
            exercise['id'] = int(id_match.group(1))

        # LessonId
        lesson_match = re.search(r'LessonId = (\d+)', exercise_text)
        if lesson_match:
            exercise['lesson_id'] = int(lesson_match.group(1))

        # Type
        type_match = re.search(r'Type = ExerciseType\.(\w+)', exercise_text)
        if type_match:
            exercise['type'] = type_match.group(1)

        # Prompt
        prompt_match = re.search(r'Prompt = (@?"[^"]*")', exercise_text)
        if prompt_match:
            exercise['prompt'] = parse_csharp_string(prompt_match.group(1))

        # CorrectAnswer
        answer_match = re.search(r'CorrectAnswer = (@?"[^"]*")', exercise_text)
        if answer_match:
            exercise['answer'] = parse_csharp_string(answer_match.group(1))

        # Hints
        hints_match = re.search(r'Hints = new List<string>\s*{', exercise_text)
        if hints_match:
            hints_items = extract_list_items(exercise_text, hints_match.end())
            exercise['hints'] = hints_items

        # Variations
        variations_match = re.search(r'Variations = new List<string>\s*{', exercise_text)
        if variations_match:
            var_items = extract_list_items(exercise_text, variations_match.end())
            exercise['variations'] = var_items

        # GrammarOptions
        options_match = re.search(r'GrammarOptions = new List<string>\s*{', exercise_text)
        if options_match:
            option_items = extract_list_items(exercise_text, options_match.end())
            exercise['grammar_options'] = option_items

        # Explanation
        explanation_match = re.search(r'Explanation = (@?"[^"]*")', exercise_text)
        if explanation_match:
            exercise['explanation'] = parse_csharp_string(explanation_match.group(1))

        exercises.append(exercise)

    return sorted(exercises, key=lambda x: (x.get('lesson_id', 0), x.get('id', 0)))

# Parse the files
print("Parsing lessons...")
lessons = parse_lessons(r'C:\src\repos\github\SilverTongue\SilverTongue\Data\LessonData.cs')
print(f"Found {len(lessons)} lessons")

print("Parsing exercises...")
exercises = parse_exercises(r'C:\src\repos\github\SilverTongue\SilverTongue\Data\ExerciseData.cs')
print(f"Found {len(exercises)} exercises")

# Group exercises by lesson
exercises_by_lesson = {}
for ex in exercises:
    lesson_id = ex.get('lesson_id', 0)
    if lesson_id not in exercises_by_lesson:
        exercises_by_lesson[lesson_id] = []
    exercises_by_lesson[lesson_id].append(ex)

# Save to JSON for easier processing
with open(r'C:\src\repos\github\SilverTongue\lessons_parsed.json', 'w', encoding='utf-8') as f:
    json.dump({'lessons': lessons, 'exercises_by_lesson': exercises_by_lesson}, f, indent=2, ensure_ascii=False)

print(f"Saved parsed data to lessons_parsed.json")
