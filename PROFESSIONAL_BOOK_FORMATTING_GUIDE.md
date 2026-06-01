# Professional Book Formatting Guide
## Premortal Language Textbook - 5×8 Format

This guide will transform your Word document into a professional, print-ready fantasy language textbook.

---

## 📐 **PART 1: PAGE SETUP (Do This First!)**

### Step 1: Set Custom Page Size

1. **Open** your `Premortal_Language_Textbook.docx`
2. Go to **Layout** tab (or **Page Layout** in older Word)
3. Click **Size** → **More Paper Sizes** (at bottom)
4. In the dialog box:
   - **Width:** 5 inches
   - **Height:** 8 inches
   - **Apply to:** Whole document
5. Click **OK**

### Step 2: Set Mirror Margins for Binding

1. Still in **Layout** tab, click **Margins** → **Custom Margins**
2. In the Page Setup dialog:

   **Margins:**
   - **Top:** 0.75 inches
   - **Bottom:** 0.75 inches
   - **Inside:** 1.0 inches (extra space for binding)
   - **Outside:** 0.625 inches
   - **Gutter:** 0.125 inches (additional binding space)

   **Orientation:**
   - Portrait ✓

   **Multiple pages:**
   - Select **Mirror margins**

   **Apply to:**
   - Whole document

3. Click **OK**

**⚠️ IMPORTANT:** Your pages will now look narrower! This is correct - 5×8 is smaller than letter size.

---

## 🎨 **PART 2: TYPOGRAPHY & FONTS**

### Professional Font Choices for Fantasy Textbooks

**Option A: Classic & Elegant** (Recommended)
- **Body text:** Garamond, 10pt
- **Headings:** Garamond, Bold
- **Premortal examples:** Consolas, 9pt

**Option B: Modern & Clean**
- **Body text:** Georgia, 10pt
- **Headings:** Georgia, Bold
- **Premortal examples:** Source Code Pro, 9pt

**Option C: Traditional Textbook**
- **Body text:** Minion Pro, 10pt
- **Headings:** Myriad Pro, Bold
- **Premortal examples:** Courier New, 9pt

### Step 3: Apply Body Text Style

1. Press **Ctrl+A** to select all text
2. Go to **Home** tab
3. Set font: **Garamond** (or your choice)
4. Set size: **10pt**
5. Set line spacing:
   - Click **Line Spacing** button
   - Select **1.15** (good for readability in 5×8)
6. Set alignment: **Justified** (clean edges on both sides)

### Step 4: Style Your Headings

#### Title (Cover Page)
1. Find your title at the top
2. Select it
3. Right-click → **Styles** → **Modify Style** → **Heading 1**
   - Font: **Garamond**
   - Size: **24pt**
   - Bold: **Yes**
   - Color: **Dark Blue** (#1F4E78) or **Black**
   - Alignment: **Center**
   - Space after: **24pt**

#### Chapter Titles (# headers in markdown)
1. Find any chapter title (e.g., "Chapter 1: Sounds and Writing System")
2. Right-click on it → **Styles** → Select **Heading 1**
3. Right-click **Heading 1** in Styles pane → **Modify**
   - Font: **Garamond**
   - Size: **18pt**
   - Bold: **Yes**
   - Color: **Dark Blue** (#1F4E78) or **Black**
   - Spacing before: **18pt**
   - Spacing after: **12pt**
   - **Page break before:** ✓ CHECK THIS (each chapter starts new page)

#### Major Sections (## headers)
1. Find a section title (e.g., "Section 1.1: The Vowel System")
2. Apply **Heading 2** style
3. Modify Heading 2:
   - Font: **Garamond**
   - Size: **14pt**
   - Bold: **Yes**
   - Color: **Medium Blue** (#4472C4) or **Dark Gray**
   - Spacing before: **12pt**
   - Spacing after: **6pt**

#### Subsections (### headers)
1. Apply **Heading 3** style to subsections
2. Modify Heading 3:
   - Font: **Garamond**
   - Size: **12pt**
   - Bold: **Yes**, Italic: **Yes**
   - Color: **Dark Gray** (#404040)
   - Spacing before: **6pt**
   - Spacing after: **3pt**

### Step 5: Create "Premortal Example" Style

1. Go to **Home** → **Styles** → Click dropdown arrow → **Create a Style**
2. Name it: **Premortal Example**
3. Click **Modify**
   - Font: **Consolas** (monospace)
   - Size: **9pt**
   - Color: **Black**
   - Background: **Light Gray** (Shading → #F2F2F2)
   - Border: **Box, 0.5pt, Light Gray**
   - Paragraph spacing: 3pt before/after
   - Indent: 0.25" left and right

4. **Apply this style to all Premortal vocabulary examples**
   - Use Find & Replace (Ctrl+H) to find patterns like "**Mii e'**" and manually apply style
   - Or manually select each Premortal sentence and apply style

### Step 6: Create "Exercise" Style

1. Create another new style: **Exercise**
2. Modify:
   - Font: **Garamond**
   - Size: **10pt**
   - Background: **Very Light Blue** (#E7F3FF) or **Light Yellow** (#FFFACD)
   - Indent: 0.5" left, 0.25" right
   - Spacing: 6pt before/after
   - Border: Left border only, 3pt, Dark Blue

---

## 📄 **PART 3: SECTION BREAKS & PAGE LAYOUT**

### Step 7: Insert Section Breaks

**Why?** Section breaks let you have different headers/footers for different parts of the book.

1. **Before Chapter 1:** Place cursor before "# PART I: FOUNDATIONS"
   - Go to **Layout** → **Breaks** → **Next Page** (under Section Breaks)

2. **Before each chapter:** Place cursor before each "## Chapter X" heading
   - Actually, if you set "Page break before" in Heading 1 style, this is automatic! ✓

3. **Before Appendices:** Place cursor before "### APPENDICES"
   - Insert Section Break → Next Page

---

## 📑 **PART 4: HEADERS, FOOTERS & PAGE NUMBERS**

### Step 8: Set Up Page Numbering

**Front Matter (Title, TOC) - Roman numerals:**
1. Scroll to your Table of Contents page
2. Double-click in the **footer** area
3. **Insert** → **Page Number** → **Bottom of Page** → **Plain Number 2** (centered)
4. With footer still open, go to **Header & Footer Tools** → **Design** tab
5. Click **Page Number** → **Format Page Numbers**
   - Number format: **i, ii, iii** (Roman numerals)
   - Start at: **i**
6. Click OK

**Main Content (Chapters) - Arabic numerals:**
1. Scroll to Chapter 1 (first chapter)
2. Double-click in footer
3. On **Header & Footer Tools** tab, **UNCHECK** "Link to Previous"
4. Click **Page Number** → **Format Page Numbers**
   - Number format: **1, 2, 3** (Arabic)
   - Start at: **1**
5. Click OK

### Step 9: Create Running Headers

**Left Pages (Even pages):**
1. Double-click in **header** of an even-numbered page (left page when book is open)
2. Make sure "Link to Previous" is **UNCHECKED**
3. Type: `Page # | Premortal Language Textbook`
   - Replace "Page #" with actual page number field: **Insert** → **Page Number** → **Current Position** → **Plain Number**
4. Align: **Left**
5. Font: Garamond, 9pt, Italic

**Right Pages (Odd pages):**
1. Double-click in header of an odd-numbered page
2. Check "Different Odd & Even Pages" in Header & Footer Tools
3. Type: `Chapter Name | Page #`
   - For chapter name, you'll need to manually type it or use StyleRef (advanced)
   - Insert page number on the right
4. Align: **Right**
5. Font: Garamond, 9pt, Italic

**First Page of Each Chapter:**
1. Check **Different First Page** in Header & Footer Tools
2. Leave first page header/footer **BLANK** (cleaner look)

---

## 📊 **PART 5: TABLES & SPECIAL ELEMENTS**

### Step 10: Format All Tables

Your textbook has many vocabulary tables. Make them beautiful!

1. Click in any table
2. **Table Design** tab appears
3. Select a table style:
   - **Grid Table 1 Light - Accent 1** (clean, professional)
   - OR **Grid Table 4 - Accent 1** (alternating rows)

4. **Custom formatting for vocabulary tables:**
   - Select header row
   - Make **Bold**
   - Background: **Light Blue** (#D9E9F7)
   - Font: **10pt**

   - Body rows:
   - Font: **9.5pt** (slightly smaller to fit more)
   - Alternating row shading: Light gray (#F2F2F2)

5. **Auto-fit table:**
   - Right-click table → **AutoFit** → **AutoFit to Contents**
   - Then drag edges if needed to fit 5" width

### Step 11: Format Exercise Boxes

Find all exercise sections and:

1. Select the entire exercise block
2. Apply your **Exercise** style (created earlier)
3. Or manually:
   - Background: Light yellow (#FFFACD)
   - Border: Box, 1pt, Orange/Gold
   - Padding: 6pt all sides

### Step 12: Format Cultural Notes / Callouts

For "Cultural Note" or "Important" sections:

1. Select the text
2. **Home** → **Borders** → **Borders and Shading**
3. Set:
   - Border: **Box**, 2pt, Dark Blue
   - Shading: Very Light Blue (#EBF5FB)
   - Paragraph indent: 0.5" both sides
4. Add an icon or symbol:
   - Insert → Symbol → ⚠️ or 📖 or ✨ before "Cultural Note:"

---

## 🎯 **PART 6: TABLE OF CONTENTS**

### Step 13: Generate Professional TOC

1. Place cursor where you want TOC (after title page, before Introduction)
2. **References** tab → **Table of Contents** → **Custom Table of Contents**
3. Settings:
   - **Show levels:** 3 (Chapter, Section, Subsection)
   - **Show page numbers:** ✓ Yes
   - **Right align page numbers:** ✓ Yes
   - **Tab leader:** Dots (........)
   - **Format:** From template (will use your heading styles)
4. Click **OK**

**Make it beautiful:**
- Title "Table of Contents" → Font: Garamond 16pt Bold, Centered
- Entries → Font: Garamond 10pt
- Add "Table of Contents" to its own page with page break after

---

## 📖 **PART 7: FRONT MATTER**

### Step 14: Create Title Page

Create a beautiful title page (this will be page i):

```
[Center everything, lots of space]

[Large decorative symbol or small image]

PREMORTAL LANGUAGE
A Comprehensive Textbook

The Language of the Heavens
from The Vault of Kings

[decorative line]

Matt Taylor

[Year]
```

Format:
- Title: 26pt, Bold, All Caps
- Subtitle: 14pt, Italic
- Author: 12pt
- Spacing: Add 12-24pt between elements

### Step 15: Create Copyright Page (page ii)

```
Copyright © 2026 Matt Taylor
All rights reserved.

Based on the world of The Vault of Kings series

This textbook is a fan-created educational resource.
Premortal is a constructed language (conlang) created
for The Vault of Kings fantasy universe.

First Edition, 2026

ISBN: [if you get one]

Printed in [Country]

For more information: [your website/contact]
```

Format: 9pt, single-spaced, left-aligned

---

## 🎨 **PART 8: ADVANCED POLISH**

### Step 16: Typography Fine-Tuning

**Orphans & Widows:**
1. Select all text (Ctrl+A)
2. **Home** → Paragraph dialog box (click arrow in bottom right)
3. **Line and Page Breaks** tab
4. Check:
   - ✓ **Widow/Orphan control**
   - ✓ **Keep lines together** (for important blocks)

**Hyphenation:**
1. **Layout** tab → **Hyphenation** → **Automatic**
2. This prevents awkward line breaks

**Smart Quotes:**
1. **File** → **Options** → **Proofing**
2. **AutoCorrect Options** → **AutoFormat As You Type**
3. Check: ✓ **"Straight quotes" with "smart quotes"**

### Step 17: Special Typography for Premortal

**Glottal Stop (Apostrophe):**
Make sure all apostrophes in Premortal words are consistent:
- Use actual apostrophe: ' (not `)
- Font: Should match (Consolas or Garamond)
- Make slightly larger/bolder if needed for clarity

**Pronunciation Guides:**
- Always in parentheses: (mee), (rahst)
- Italic font
- 9pt size

### Step 18: Chapter Opening Treatments

Make chapter openings special:

**Option 1: Drop Cap**
1. Click in first paragraph of each chapter
2. **Insert** → **Drop Cap** → **Dropped**
3. Font: Garamond, 3 lines tall

**Option 2: Chapter Number Graphic**
1. Before each chapter title, add large chapter number
2. Format: 36pt, Very light gray (#E0E0E0), behind text

**Option 3: Decorative Line**
1. After each chapter title
2. Insert → Shapes → Line
3. Style: 2pt, Dark Blue, centered, 2" wide

---

## ✅ **PART 9: QUALITY CONTROL CHECKLIST**

Go through your entire document and check:

### Page Layout:
- [ ] All pages are 5×8 inches
- [ ] Mirror margins correct (wider on inside)
- [ ] No text cut off at edges
- [ ] Gutter space adequate for binding

### Typography:
- [ ] Body text: 10pt, readable font
- [ ] Headings: Consistent hierarchy (H1 > H2 > H3)
- [ ] Line spacing: 1.15 (not too cramped)
- [ ] Text justified (straight edges)
- [ ] No orphans/widows

### Headers & Footers:
- [ ] Page numbers on all pages (except title, chapter firsts)
- [ ] Roman numerals for front matter (i, ii, iii)
- [ ] Arabic numerals for main content (1, 2, 3)
- [ ] Running headers show chapter name
- [ ] Different odd/even pages
- [ ] First page of chapters has no header

### Special Elements:
- [ ] All tables formatted with borders/shading
- [ ] Exercise boxes have background color
- [ ] Cultural notes have callout styling
- [ ] Premortal examples in monospace font with background
- [ ] Pronunciation guides in italic
- [ ] Table of Contents generated and accurate

### Content:
- [ ] All 12 chapters present
- [ ] All 7 appendices present
- [ ] No missing sections
- [ ] All page breaks in correct places
- [ ] No extra blank pages

### Final Polish:
- [ ] Spell check complete (F7)
- [ ] Manual proofread of key sections
- [ ] All images/symbols display correctly
- [ ] Print preview looks good (Ctrl+P)

---

## 📤 **PART 10: EXPORT FOR PRINT**

### Step 19: Save Master Word File

1. **File** → **Save As**
2. Name: `Premortal_Language_Textbook_MASTER.docx`
3. Keep this as your editable master

### Step 20: Export Print-Ready PDF

1. **File** → **Save As**
2. File type: **PDF**
3. Name: `Premortal_Language_Textbook_PRINT_READY.pdf`
4. Click **Options**:
   - ✓ ISO 19005-1 compliant (PDF/A)
   - ✓ Create bookmarks using: Headings
   - ✓ Document properties
5. Click **OK** → **Save**

### Step 21: Final PDF Check

1. Open your PDF in Adobe Reader or browser
2. Check:
   - [ ] All pages render correctly
   - [ ] Fonts embedded properly
   - [ ] Colors look good
   - [ ] Page size is 5×8
   - [ ] Bookmarks work in PDF navigation pane
   - [ ] TOC page numbers clickable

---

## 🖨️ **PRINTING TIPS**

### For Print-on-Demand (KDP, IngramSpark, Lulu):

1. **Trim size:** 5×8 inches ✓ (standard trade book)
2. **Page count:** Check your final page count
3. **Binding:** Perfect binding (recommended for 200+ pages)
4. **Paper:** Cream or white (cream easier on eyes for textbooks)
5. **Cover:** Upload separately (5.25×8.25 with bleed for 5×8 book)
6. **ISBN:** Get one if publishing commercially

### For Home/Office Printing:

1. Print on 8.5×11 paper
2. In print dialog: **Scale to fit** OR **Actual size**
3. Print double-sided (duplex)
4. Bind at local print shop or use:
   - Spiral binding
   - Perfect binding machine
   - Ring binder with punched holes

---

## 🎨 **BONUS: COVER DESIGN TIPS**

Since you're designing a cover, here are specs:

**Cover Size for 5×8 book:**
- **Width:** 5.25" (trim) + 0.125" (bleed) = 5.5" per side
- **Height:** 8" (trim) + 0.125" (bleed top) + 0.125" (bleed bottom) = 8.25"
- **Spine width:** Depends on page count
  - Formula: (# pages ÷ 2) × 0.002252 = spine width in inches
  - Example: 400 pages = 0.45" spine
- **Total cover width:** Front (5.5") + Spine (0.45") + Back (5.5") = 11.45"

**Cover Elements:**
- **Front:** Title, subtitle, author, mystical/fantasy imagery
- **Spine:** Title, author (readable when on shelf)
- **Back:** Description, testimonials, barcode area (bottom right)
- **Bleed:** Extend backgrounds 0.125" beyond trim on all sides

**Recommended Tools:**
- Canva Pro (templates available)
- Adobe InDesign (professional)
- GIMP + Scribus (free alternatives)
- BookBrush (designed for book covers)

---

## ⏱️ **TIME ESTIMATE**

**Basic formatting:** 1-2 hours
**Advanced polish:** Additional 1-2 hours
**Total:** 2-4 hours for professional result

**Pro tip:** Work in focused 30-minute sessions with breaks!

---

## 🆘 **TROUBLESHOOTING**

**Q: Text looks too small/cramped**
A: Increase font to 10.5pt or line spacing to 1.25

**Q: Tables don't fit on page**
A: Reduce font in tables to 9pt, or set table to "AutoFit to Window"

**Q: Page numbers wrong after TOC**
A: Make sure you inserted Section Break and unchecked "Link to Previous"

**Q: Headers show wrong chapter name**
A: Manually type chapter name in each section's header (or use StyleRef field)

**Q: Word crashes / file too large**
A: Save frequently, compress images, work in smaller sections

**Q: Print looks different than screen**
A: Use Print Preview (Ctrl+P) and check "Actual Size" view

---

## 📚 **FINAL RESULT**

When finished, you'll have:

✅ Professional 5×8 textbook
✅ Beautiful typography
✅ Consistent formatting
✅ Print-ready PDF
✅ Master Word file for edits
✅ Matching cover (that you're designing)

**Your Premortal Language Textbook will look like a professionally published fantasy language guide that fans will treasure!**

---

## 🌟 **QUICK START CHECKLIST**

Priority order for maximum impact:

1. ✅ Set page size to 5×8
2. ✅ Set mirror margins
3. ✅ Apply fonts (Garamond 10pt body)
4. ✅ Style headings (H1, H2, H3)
5. ✅ Add page numbers
6. ✅ Format tables
7. ✅ Create TOC
8. ✅ Add headers/footers
9. ✅ Polish exercises and callouts
10. ✅ Export print-ready PDF

**Start with items 1-5 for biggest visual impact in 30 minutes!**

---

Le'et lue set! (Light be with you!)

Happy formatting! 📖✨
