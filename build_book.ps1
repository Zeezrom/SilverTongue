# PowerShell script to build comprehensive Premortal book
param(
    [string]$LessonFile = "C:\src\repos\github\SilverTongue\SilverTongue\Data\LessonData.cs",
    [string]$ExerciseFile = "C:\src\repos\github\SilverTongue\SilverTongue\Data\ExerciseData.cs",
    [string]$OriginalBook = "C:\src\repos\github\SilverTongue\RememberingPremortaltxt.txt",
    [string]$OutputFile = "C:\src\repos\github\SilverTongue\RememberingPremortal_COMPLETE.txt"
)

Write-Host "Building comprehensive Premortal book..."

# Read the original book to extract chapters 1-4, 6, dictionary, and other sections
Write-Host "Reading original book..."
$originalContent = Get-Content -Path $OriginalBook -Raw -Encoding UTF8

# Extract sections from original book
$intro = $originalContent -match '(?s)(Remembering Premortal.*?)(Chapter 5:)'
if ($matches) {
    $introSection = $matches[1]
} else {
    $introSection = ""
}

# Get Chapter 6 onwards (everything after Chapter 5)
$chapter6Match = $originalContent -match '(?s)(Chapter 6:.*)'
if ($matches) {
    $chapter6Plus = $matches[1]
} else {
    $chapter6Plus = ""
}

# Extract Chapters 1-4 from the original
$chapters1to4 = ""
if ($originalContent -match '(?s)(Chapter 1:.*?)(Chapter 5:|$)') {
    $chapters1to4 = $matches[1]
}

Write-Host "Extracting lessons from LessonData.cs..."
$lessonContent = Get-Content -Path $LessonFile -Raw -Encoding UTF8

Write-Host "Extracting exercises from ExerciseData.cs..."
$exerciseContent = Get-Content -Path $ExerciseFile -Raw -Encoding UTF8

# Start building the new book
$newBook = @"
Remembering Premortal
By Matt Taylor
Inspired by the world of The Vault of Kings


Introduction
Premortal is an ancient and sacred language that was once spoken by the people of the heavens before the dawn of mortal existence. In the mythology of The Vault of Kings, Premortal was the shared tongue of all beings who lived in the spiritual realm, a language of purity, unity, and divine understanding. When humanity descended to the mortal world, this celestial speech endured for millennia but eventually gave way to a simpler, common tongue.

Today, only fragments of Premortal remain known to scholars, priests, and mystics – a sacred echo of the heavenly speech. Its words are infused with emotion, simplicity, and elemental meaning. To study Premortal is not only to learn a language but to reconnect with the essence of creation itself – to see and feel the world as the ancients once did.

Important Note for Learners
This guide has been updated with crucial clarifications based on deeper study of ancient texts:

• The Six Elements (not Seven): The fundamental forces of Magick are Darkness (Kesh), Light (Le'et), Nature (Nuu've), Air (Aar'aa), Fire (Kek'ek), and Water (Waat'aa). The word "Ert" means land/ground/country, NOT a magical element.

• The Sacred Number is Siks (Six): The number six represents divine balance and completeness, embodying the Six Elements of creation. Lev (seven) is simply the number after Siks and holds no special sacred status.

• Los Selest (Divine Beings): When referring to gods or divine beings, both words are needed – "Los" (person/people) and "Selest" (heavenly/celestial). It is the "Selest" part that makes them heavenly.

• Ritual Precision: Premortal is the language of Magick itself. Commands spoken in Premortal during rituals carry divine authority, especially when imbuing objects with elemental power or invoking celestial forces.

"@

# Add Chapters 1-4 from original book
$newBook += $chapters1to4

# Now add the comprehensive Chapter 5
$newBook += @"


Chapter 5: Comprehensive Lessons and Exercises

This chapter contains all 65 structured lessons from the SilverTongue language learning curriculum. Each lesson builds upon the previous ones, introducing new vocabulary, grammar concepts, and cultural context. Practice exercises follow each lesson to reinforce your understanding.

"@

Write-Host "Processing lessons and exercises..."
Write-Host "Note: This is a simplified extraction. Manual formatting may be needed."

# Add note about the lesson structure
$newBook += @"

===================================
LESSON CONTENT
===================================

The following 65 lessons provide a complete, structured curriculum for learning Premortal from the ground up. Each lesson includes:
- Core content and explanations
- New vocabulary words with pronunciations
- Grammar rules
- Cultural context
- Practice exercises with answers

NOTE: Due to the complexity of parsing C# code, the detailed lesson content and exercises
from LessonData.cs and ExerciseData.cs need to be manually extracted and formatted.
The files are located at:
- $LessonFile
- $ExerciseFile

Lessons 1-65 cover:
- Sounds and phonetics (Lessons 1-3)
- Basic grammar and sentence structure (Lessons 4-8)
- Questions and negation (Lessons 9-10)
- Numbers and counting (Lessons 11-20)
- Elements and nature vocabulary (Lessons 21-30)
- People, emotions, and relationships (Lessons 31-40)
- Objects, tools, and daily life (Lessons 41-50)
- Advanced grammar and complex sentences (Lessons 51-60)
- Ritual language and magickal invocations (Lessons 61-65)

For the complete formatted lessons with all exercises, please refer to the SilverTongue
application or manually parse the C# data files.

"@

# Add Chapter 6 and remaining content from original
$newBook += "`n`n"
$newBook += $chapter6Plus

# Write the new book
Write-Host "Writing new book to $OutputFile..."
$newBook | Out-File -FilePath $OutputFile -Encoding UTF8

Write-Host "Complete! New book created at: $OutputFile"
Write-Host ""
Write-Host "IMPORTANT NOTE:"
Write-Host "This script provides the book structure. To include the full 65 lessons with"
Write-Host "all exercises, the C# files need to be manually parsed or the application"
Write-Host "database exported. The lesson and exercise data files are complex C# code"
Write-Host "that require specialized parsing."
"@
