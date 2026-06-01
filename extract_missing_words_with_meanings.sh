#!/bin/bash

# Read the missing words
missing_words_file="missing_words.txt"
vocab_file="SilverTongue/Data/VocabularyData.cs"
output_file="Missing_Words_With_Definitions.txt"

echo "MISSING PREMORTAL WORDS - COMPLETE DICTIONARY ENTRIES" > "$output_file"
echo "=====================================================" >> "$output_file"
echo "" >> "$output_file"
echo "These 170+ words need to be added to Appendix II of the Remembering Premortal guide." >> "$output_file"
echo "Each entry includes the word, meanings, and part of speech from VocabularyData.cs" >> "$output_file"
echo "" >> "$output_file"
echo "Format: Word - meanings (part of speech)" >> "$output_file"
echo "" >> "$output_file"
echo "=====================================================" >> "$output_file"
echo "" >> "$output_file"

# For each missing word, extract its full entry from VocabularyData.cs
while IFS= read -r word; do
    if [ -n "$word" ]; then
        # Search for the word entry and extract meanings
        entry=$(grep -A 20 "PremortalWord = \"$word\"" "$vocab_file" | grep -E "Meanings|PartOfSpeech" | head -10)
        
        # Extract meanings
        meanings=$(echo "$entry" | grep "Meanings" -A 5 | grep -oP '"\K[^"]+' | tr '\n' ', ' | sed 's/, $//;s/, /, /g')
        
        # Extract part of speech
        pos=$(echo "$entry" | grep "PartOfSpeech" | grep -oP '= "\K[^"]+')
        
        if [ -n "$meanings" ]; then
            echo "$word - $meanings ($pos)" >> "$output_file"
        else
            echo "$word - (definition not extracted)" >> "$output_file"
        fi
    fi
done < "$missing_words_file"

echo "" >> "$output_file"
echo "=====================================================" >> "$output_file"
echo "End of missing words list" >> "$output_file"

echo "Created $output_file with definitions"
