# Premortal Textbook Conversion Guide

## Method 1: Pandoc with Custom Template (Recommended)

### Step 1: Install Pandoc
```powershell
winget install --id JohnMacFarlane.Pandoc
```

### Step 2: Create a Reference Document

1. Open Word, create a new blank document
2. Go to **Home → Styles** (click the dropdown arrow)
3. Modify these styles:

**Title Style:**
- Font: Garamond, 36pt, Bold
- Alignment: Center
- Spacing: 24pt after

**Heading 1 Style (Chapters):**
- Font: Garamond, 24pt, Bold
- Color: Dark Blue (#1F4E78)
- Spacing: 18pt before, 12pt after
- Page break before: YES

**Heading 2 Style (Major Sections):**
- Font: Garamond, 18pt, Bold
- Color: Medium Blue (#4472C4)
- Spacing: 12pt before, 6pt after

**Heading 3 Style (Subsections):**
- Font: Garamond, 14pt, Bold Italic
- Color: Dark Gray (#404040)
- Spacing: 6pt before, 3pt after

**Normal Style:**
- Font: Garamond, 11pt
- Line spacing: 1.15
- Alignment: Justified
- Spacing: 0pt before, 6pt after

**Table Style:**
- Auto-fit contents
- Border: All cells, 0.5pt
- Header row: Bold, Light Blue background
- Alternating rows: Light gray background

**Code/Premortal Example Style:**
- Font: Consolas, 10pt
- Background: Light gray (#F2F2F2)
- Border: Light gray, rounded corners
- Padding: 6pt all sides

4. Save this as: `C:\src\repos\github\SilverTongue\reference.docx`

### Step 3: Convert with Template

```powershell
cd "C:\src\repos\github\SilverTongue"

pandoc PREmortal_Language_Textbook_COMPLETE.md -o PREmortal_Language_Textbook.docx `
  --reference-doc=reference.docx `
  --toc `
  --toc-depth=3 `
  --number-sections
```

---

## Method 2: Word's Built-in Markdown Importer

1. Open Microsoft Word
2. **File → Open**
3. Select `PREmortal_Language_Textbook_COMPLETE.md`
4. Word will convert it automatically
5. Apply styles manually using Find & Replace:
   - Find: `^p# ` → Replace with Heading 1 style
   - Find: `^p## ` → Replace with Heading 2 style
   - Find: `^p### ` → Replace with Heading 3 style

---

## Method 3: Online Converter (Quick but Limited)

1. Go to: https://cloudconvert.com/md-to-docx
2. Upload: `PREmortal_Language_Textbook_COMPLETE.md`
3. Convert to DOCX
4. Download and manually format

---

## Method 4: Copy/Paste with Markdown Preview

1. Install **Markdown Preview Enhanced** (VS Code extension)
2. Open the .md file in VS Code
3. Right-click → Markdown Preview Enhanced → Open Preview
4. Copy all content from preview
5. Paste into Word (keeps basic formatting)
6. Apply book styles manually

---

## Final Book Formatting Checklist

After conversion, apply these professional touches:

### Page Layout
- [ ] Page size: 6x9 inches (or 8.5x11)
- [ ] Mirror margins for binding
- [ ] Inside margin: 1.25", Outside: 0.75"
- [ ] Gutter: 0.25" for binding

### Typography
- [ ] Body font: Garamond or Georgia, 11pt
- [ ] Headings: Consistent hierarchy
- [ ] Line spacing: 1.15-1.5 for readability
- [ ] Justified text alignment

### Structure
- [ ] Cover page with title
- [ ] Copyright/publication info page
- [ ] Table of contents (auto-generated)
- [ ] Front matter: Roman numerals (i, ii, iii)
- [ ] Main content: Arabic numerals (1, 2, 3)
- [ ] Page break before each chapter

### Headers/Footers
- [ ] Left pages: Book title | Page #
- [ ] Right pages: Chapter name | Page #
- [ ] No header/footer on chapter first pages

### Special Elements
- [ ] Tables: Consistent styling, borders
- [ ] Code blocks: Monospace font, gray background
- [ ] Quotes/callouts: Indented, italicized
- [ ] Exercises: Numbered consistently

### Final Touches
- [ ] Spell check and proofread
- [ ] Check page breaks (no orphans/widows)
- [ ] Verify table of contents links
- [ ] Export as PDF for final distribution

---

## Recommended Fonts for Language Textbooks

**Body Text:**
- Garamond (elegant, readable)
- Georgia (web-safe alternative)
- Minion Pro (professional)

**Headings:**
- Same as body (consistency) or
- Helvetica/Arial (modern contrast)

**Premortal Examples:**
- Consolas (monospace, clear)
- Courier New (traditional)
- Source Code Pro (modern)

**Pronunciation Guides:**
- Same as body but italic
- Ensure parentheses are clear

---

## Pro Tips

1. **Use Section Breaks** (not just page breaks) to control headers/footers per chapter
2. **Create a Master Style Set** - Save your styled document as a template (.dotx)
3. **Use Find & Replace** to batch-apply styles to markdown symbols
4. **Check Print Preview** before finalizing - screen looks different from print
5. **Create both PDF and DOCX versions** - PDF for distribution, DOCX for editing

---

## Troubleshooting

**Problem:** Tables don't fit on page
**Solution:** Right-click table → AutoFit → AutoFit to Window

**Problem:** Code blocks lose formatting
**Solution:** Apply "Code" style with monospace font and background

**Problem:** Page numbers wrong after TOC
**Solution:** Insert section break, restart page numbering at 1

**Problem:** Headers repeat on wrong pages
**Solution:** Unlink headers in each section, customize per chapter

---

## Final Command (Complete Setup)

```powershell
# Navigate to directory
cd "C:\src\repos\github\SilverTongue"

# Convert with full formatting
pandoc PREmortal_Language_Textbook_COMPLETE.md `
  -o "Premortal Language Textbook - FINAL.docx" `
  --reference-doc=reference.docx `
  --toc `
  --toc-depth=3 `
  --number-sections `
  --highlight-style=tango `
  --standalone

# This creates a complete, formatted document ready for final polishing
```

Your textbook is now ready to become a beautiful, professional book! 📖✨
