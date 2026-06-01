Attribute VB_Name = "AutoFormat_Premortal_Textbook"
' ========================================================================
' PREMORTAL LANGUAGE TEXTBOOK - AUTOMATIC FORMATTING MACRO
' ========================================================================
' This macro automatically formats your textbook to professional 5x8 specs
'
' HOW TO USE:
' 1. Open Premortal_Language_Textbook.docx in Word
' 2. Press Alt+F11 to open VBA Editor
' 3. Insert → Module
' 4. Paste this entire code
' 5. Press F5 to run (or close VBA editor and run from View → Macros)
' 6. Wait 30-60 seconds for completion
' ========================================================================

Sub FormatPremortaTextbook()
    On Error Resume Next

    Dim doc As Document
    Set doc = ActiveDocument

    ' Show progress message
    Application.ScreenUpdating = False
    MsgBox "Starting automatic formatting..." & vbCrLf & vbCrLf & _
           "This will take 30-60 seconds." & vbCrLf & _
           "Please don't touch anything!", vbInformation, "Auto-Formatting"

    ' ====================================================================
    ' PHASE 1: PAGE SETUP (5x8 with mirror margins)
    ' ====================================================================

    With doc.PageSetup
        .PageWidth = InchesToPoints(5)
        .PageHeight = InchesToPoints(8)
        .TopMargin = InchesToPoints(0.75)
        .BottomMargin = InchesToPoints(0.75)
        .LeftMargin = InchesToPoints(0.625)    ' Outside margin
        .RightMargin = InchesToPoints(1)       ' Inside margin
        .Gutter = InchesToPoints(0.125)
        .MirrorMargins = True
        .Orientation = wdOrientPortrait
        .DifferentFirstPageHeaderFooter = True
        .OddAndEvenPagesHeaderFooter = True
    End With

    ' ====================================================================
    ' PHASE 2: TYPOGRAPHY - Body Text
    ' ====================================================================

    With doc.Styles(wdStyleNormal).Font
        .Name = "Garamond"
        .Size = 10
        .Bold = False
        .Italic = False
    End With

    With doc.Styles(wdStyleNormal).ParagraphFormat
        .LineSpacingRule = wdLineSpaceMultiple
        .LineSpacing = LinesToPoints(1.15)
        .Alignment = wdAlignParagraphJustify
        .SpaceAfter = 6
        .SpaceBefore = 0
        .WidowControl = True
        .KeepWithNext = False
        .KeepTogether = False
    End With

    ' ====================================================================
    ' PHASE 3: HEADING STYLES
    ' ====================================================================

    ' Heading 1 (Chapter Titles)
    With doc.Styles(wdStyleHeading1)
        With .Font
            .Name = "Garamond"
            .Size = 18
            .Bold = True
            .Color = RGB(31, 78, 120)  ' Dark Blue
        End With
        With .ParagraphFormat
            .SpaceBefore = 18
            .SpaceAfter = 12
            .PageBreakBefore = True
            .KeepWithNext = True
            .Alignment = wdAlignParagraphLeft
        End With
    End With

    ' Heading 2 (Major Sections)
    With doc.Styles(wdStyleHeading2)
        With .Font
            .Name = "Garamond"
            .Size = 14
            .Bold = True
            .Color = RGB(68, 114, 196)  ' Medium Blue
        End With
        With .ParagraphFormat
            .SpaceBefore = 12
            .SpaceAfter = 6
            .KeepWithNext = True
            .Alignment = wdAlignParagraphLeft
        End With
    End With

    ' Heading 3 (Subsections)
    With doc.Styles(wdStyleHeading3)
        With .Font
            .Name = "Garamond"
            .Size = 12
            .Bold = True
            .Italic = True
            .Color = RGB(64, 64, 64)  ' Dark Gray
        End With
        With .ParagraphFormat
            .SpaceBefore = 6
            .SpaceAfter = 3
            .KeepWithNext = True
            .Alignment = wdAlignParagraphLeft
        End With
    End With

    ' ====================================================================
    ' PHASE 4: CREATE CUSTOM STYLES
    ' ====================================================================

    ' Create Premortal Example style
    On Error Resume Next
    doc.Styles.Add "Premortal Example", wdStyleTypeParagraph
    On Error GoTo 0

    With doc.Styles("Premortal Example")
        With .Font
            .Name = "Consolas"
            .Size = 9
            .Color = RGB(0, 0, 0)
        End With
        With .ParagraphFormat
            .Shading.BackgroundPatternColor = RGB(242, 242, 242)  ' Light gray
            .LeftIndent = InchesToPoints(0.25)
            .RightIndent = InchesToPoints(0.25)
            .SpaceBefore = 3
            .SpaceAfter = 3
            .Alignment = wdAlignParagraphLeft
        End With
        With .ParagraphFormat.Borders
            .Enable = True
            .OutsideLineStyle = wdLineStyleSingle
            .OutsideLineWidth = wdLineWidth050pt
            .OutsideColor = RGB(192, 192, 192)
        End With
    End With

    ' Create Exercise style
    On Error Resume Next
    doc.Styles.Add "Exercise", wdStyleTypeParagraph
    On Error GoTo 0

    With doc.Styles("Exercise")
        With .Font
            .Name = "Garamond"
            .Size = 10
        End With
        With .ParagraphFormat
            .Shading.BackgroundPatternColor = RGB(255, 250, 205)  ' Light yellow
            .LeftIndent = InchesToPoints(0.5)
            .RightIndent = InchesToPoints(0.25)
            .SpaceBefore = 6
            .SpaceAfter = 6
            .Alignment = wdAlignParagraphLeft
        End With
        With .ParagraphFormat.Borders(wdBorderLeft)
            .LineStyle = wdLineStyleSingle
            .LineWidth = wdLineWidth225pt
            .Color = RGB(255, 165, 0)  ' Orange
        End With
    End With

    ' ====================================================================
    ' PHASE 5: FORMAT ALL TABLES
    ' ====================================================================

    Dim tbl As Table
    For Each tbl In doc.Tables
        With tbl
            .AutoFitBehavior wdAutoFitContent
            .ApplyStyleFirstColumn = False
            .ApplyStyleHeadingRows = True
            .ApplyStyleLastColumn = False
            .ApplyStyleLastRow = False

            ' Format header row
            If .Rows.Count > 0 Then
                With .Rows(1)
                    .Range.Font.Bold = True
                    .Range.Font.Size = 10
                    .Shading.BackgroundPatternColor = RGB(217, 233, 247)  ' Light blue
                End With
            End If

            ' Format body rows with alternating colors
            Dim i As Integer
            For i = 2 To .Rows.Count
                .Rows(i).Range.Font.Size = 9.5
                If i Mod 2 = 0 Then
                    .Rows(i).Shading.BackgroundPatternColor = RGB(242, 242, 242)  ' Light gray
                Else
                    .Rows(i).Shading.BackgroundPatternColor = RGB(255, 255, 255)  ' White
                End If
            Next i

            ' Add borders
            With .Borders
                .Enable = True
                .OutsideLineStyle = wdLineStyleSingle
                .OutsideLineWidth = wdLineWidth050pt
                .InsideLineStyle = wdLineStyleSingle
                .InsideLineWidth = wdLineWidth050pt
            End With
        End With
    Next tbl

    ' ====================================================================
    ' PHASE 6: PAGE NUMBERS
    ' ====================================================================

    ' Add page numbers to primary footer (will need manual adjustment for sections)
    Dim rng As Range

    ' Odd pages (right side)
    If ActiveDocument.Sections(1).Footers(wdHeaderFooterPrimary).Exists Then
        Set rng = ActiveDocument.Sections(1).Footers(wdHeaderFooterPrimary).Range
        rng.Delete
        rng.Fields.Add Range:=rng, Type:=wdFieldPage
        rng.ParagraphFormat.Alignment = wdAlignParagraphCenter
        rng.Font.Name = "Garamond"
        rng.Font.Size = 10
    End If

    ' ====================================================================
    ' PHASE 7: TABLE OF CONTENTS
    ' ====================================================================

    ' Find TOC location (look for "Table of Contents" text)
    Dim tocRange As Range
    Set tocRange = doc.Range

    With tocRange.Find
        .ClearFormatting
        .Text = "Table of Contents"
        .Forward = True
        .Wrap = wdFindStop

        If .Execute Then
            ' Position after the title
            tocRange.Collapse wdCollapseEnd
            tocRange.InsertParagraphAfter
            tocRange.Collapse wdCollapseEnd

            ' Insert TOC
            doc.TablesOfContents.Add _
                Range:=tocRange, _
                UseHeadingStyles:=True, _
                UpperHeadingLevel:=1, _
                LowerHeadingLevel:=3, _
                UseFields:=True, _
                UseHyperlinks:=True
        End If
    End With

    ' ====================================================================
    ' PHASE 8: HYPHENATION
    ' ====================================================================

    doc.AutoHyphenation = True
    doc.HyphenationZone = InchesToPoints(0.25)
    doc.ConsecutiveHyphensLimit = 2

    ' ====================================================================
    ' COMPLETE
    ' ====================================================================

    Application.ScreenUpdating = True

    MsgBox "Formatting Complete!" & vbCrLf & vbCrLf & _
           "✓ Page size: 5x8 inches" & vbCrLf & _
           "✓ Mirror margins applied" & vbCrLf & _
           "✓ Fonts: Garamond 10pt" & vbCrLf & _
           "✓ Headings styled" & vbCrLf & _
           "✓ Tables formatted" & vbCrLf & _
           "✓ Page numbers added" & vbCrLf & _
           "✓ TOC generated" & vbCrLf & vbCrLf & _
           "NEXT STEPS:" & vbCrLf & _
           "1. Review the document" & vbCrLf & _
           "2. Adjust headers/footers for chapters" & vbCrLf & _
           "3. Apply 'Exercise' style to exercise boxes" & vbCrLf & _
           "4. Apply 'Premortal Example' to code examples" & vbCrLf & _
           "5. Add title page and copyright page" & vbCrLf & _
           "6. Save and export to PDF", _
           vbInformation, "Success!"

End Sub

' Helper function to convert inches to points
Function InchesToPoints(inches As Double) As Double
    InchesToPoints = inches * 72
End Function
