import re

# Read VocabularyData.cs and extract all PremortalWord values
with open(r'C:\src\repos\github\SilverTongue\SilverTongue\Data\VocabularyData.cs', 'r', encoding='utf-8') as f:
    cs_content = f.read()

app_words = set()
for match in re.finditer(r'PremortalWord = "([^"]+)"', cs_content):
    app_words.add(match.group(1))

# Read user's document
with open(r'C:\src\repos\github\SilverTongue\Remembering-Premortal-Missing-extracted.txt', 'r', encoding='utf-8') as f:
    user_content = f.read()

# Extract words from the dictionary section (between "Words - Meaning" and "Chapter 6")
dict_section = re.search(r'Words - Meaning.*?(?=Chapter 6)', user_content, re.DOTALL)
if dict_section:
    dict_text = dict_section.group(0)
    # Look for lines that start with a word (capital letter followed by lowercase/apostrophes/numbers)
    # and are followed by descriptions
    user_words = set()
    for line in dict_text.split('\n'):
        # Match lines that look like: "Wordname" followed by description
        match = re.match(r'^([A-Z][a-z\'0-9]+)(?=[a-z,\s])', line)
        if match:
            word = match.group(1)
            # Filter out common false positives
            if word not in ['Chapter', 'Complete', 'Words', 'Meaning', 'Notes']:
                user_words.add(word)

# Also extract from the number system
numbers_section = re.search(r'Complete Number System.*?(?=Words - Meaning)', user_content, re.DOTALL)
if numbers_section:
    for match in re.finditer(r'([A-Z][a-z\']+)\s+\(\d+\)', numbers_section.group(0)):
        user_words.add(match.group(1))

print(f"Words in app (VocabularyData.cs): {len(app_words)}")
print(f"Words in user's document: {len(user_words)}")
print(f"\nMissing from user's document: {len(app_words - user_words)}")

# Find missing words
missing_words = sorted(app_words - user_words, key=str.lower)

print(f"\n{'='*80}")
print("MISSING WORDS (alphabetically):")
print(f"{'='*80}\n")

for word in missing_words:
    print(word)

# Also show words in user doc but not in app (should be minimal)
extra_words = sorted(user_words - app_words, key=str.lower)
if extra_words:
    print(f"\n{'='*80}")
    print("Words in user's doc but NOT in app (typos or old versions?):")
    print(f"{'='*80}\n")
    for word in extra_words:
        print(word)
