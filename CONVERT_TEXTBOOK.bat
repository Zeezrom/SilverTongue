@echo off
echo =========================================
echo Premortal Textbook Converter
echo =========================================
echo.
echo This will convert your markdown textbook to Word format.
echo.
pause

cd /d "%~dp0"

echo.
echo Converting... Please wait...
echo.

pandoc PREmortal_Language_Textbook_COMPLETE.md -o Premortal_Language_Textbook.docx --toc --toc-depth=3 --standalone

if %ERRORLEVEL% EQU 0 (
    echo.
    echo =========================================
    echo SUCCESS!
    echo =========================================
    echo.
    echo Created: Premortal_Language_Textbook.docx
    echo.
    echo NEXT STEPS:
    echo 1. Open the Word document
    echo 2. Apply book formatting (see book_conversion_guide.md)
    echo 3. Adjust fonts, margins, and page layout
    echo.
    echo Would you like to open the Word document now? (Y/N)
    choice /c YN /n
    if errorlevel 2 goto end
    if errorlevel 1 start Premortal_Language_Textbook.docx
) else (
    echo.
    echo =========================================
    echo ERROR
    echo =========================================
    echo.
    echo Conversion failed. Please make sure:
    echo 1. Pandoc is installed (it was just installed)
    echo 2. Close this window and open a NEW Command Prompt
    echo 3. The PATH environment variable needs to refresh
    echo.
    echo Or run: convert_textbook.ps1 in a new PowerShell window
)

:end
echo.
pause
