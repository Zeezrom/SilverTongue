# Premortal Textbook Conversion Script
# This script converts the markdown textbook to a Word document

Write-Host "=======================================" -ForegroundColor Cyan
Write-Host "Premortal Textbook Converter" -ForegroundColor Cyan
Write-Host "=======================================" -ForegroundColor Cyan
Write-Host ""

# Set location
Set-Location "C:\src\repos\github\SilverTongue"

# Check if Pandoc is available
Write-Host "Checking for Pandoc..." -ForegroundColor Yellow
try {
    $pandocVersion = & pandoc --version 2>&1 | Select-Object -First 1
    Write-Host "✓ Found: $pandocVersion" -ForegroundColor Green
    Write-Host ""
} catch {
    Write-Host "✗ Pandoc not found. Please close this window and open a NEW PowerShell window." -ForegroundColor Red
    Write-Host "  The PATH needs to be refreshed after installation." -ForegroundColor Red
    Write-Host ""
    pause
    exit 1
}

# Check if source file exists
$sourceFile = "PREmortal_Language_Textbook_COMPLETE.md"
if (-not (Test-Path $sourceFile)) {
    Write-Host "✗ Source file not found: $sourceFile" -ForegroundColor Red
    pause
    exit 1
}

Write-Host "✓ Source file found: $sourceFile" -ForegroundColor Green
$fileSize = (Get-Item $sourceFile).Length / 1KB
Write-Host "  File size: $([math]::Round($fileSize, 2)) KB" -ForegroundColor Gray
Write-Host ""

# Convert with basic formatting
Write-Host "Converting to Word document..." -ForegroundColor Yellow
Write-Host "  Output: Premortal_Language_Textbook.docx" -ForegroundColor Gray
Write-Host ""

$outputFile = "Premortal_Language_Textbook.docx"

& pandoc $sourceFile `
    -o $outputFile `
    --toc `
    --toc-depth=3 `
    --standalone

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Conversion successful!" -ForegroundColor Green
    Write-Host ""

    if (Test-Path $outputFile) {
        $outputSize = (Get-Item $outputFile).Length / 1MB
        Write-Host "✓ Created: $outputFile" -ForegroundColor Green
        Write-Host "  File size: $([math]::Round($outputSize, 2)) MB" -ForegroundColor Gray
        Write-Host ""

        Write-Host "=======================================" -ForegroundColor Cyan
        Write-Host "NEXT STEPS:" -ForegroundColor Cyan
        Write-Host "=======================================" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "1. Open the Word document:" -ForegroundColor White
        Write-Host "   $outputFile" -ForegroundColor Gray
        Write-Host ""
        Write-Host "2. Apply professional book formatting:" -ForegroundColor White
        Write-Host "   - Page size: 6x9 inches or 8.5x11" -ForegroundColor Gray
        Write-Host "   - Margins: Mirror margins for binding" -ForegroundColor Gray
        Write-Host "   - Font: Garamond or Georgia, 11pt" -ForegroundColor Gray
        Write-Host "   - Headers/Footers: Chapter name + page numbers" -ForegroundColor Gray
        Write-Host ""
        Write-Host "3. See the formatting guide:" -ForegroundColor White
        Write-Host "   book_conversion_guide.md" -ForegroundColor Gray
        Write-Host ""
    }
} else {
    Write-Host "✗ Conversion failed with exit code: $LASTEXITCODE" -ForegroundColor Red
}

Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
