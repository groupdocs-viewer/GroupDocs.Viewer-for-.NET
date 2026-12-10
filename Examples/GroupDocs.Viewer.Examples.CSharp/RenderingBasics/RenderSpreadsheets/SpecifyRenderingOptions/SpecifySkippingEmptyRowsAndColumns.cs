namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderSpreadsheets.SpecifyRenderingOptions;

using System;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class SpecifySkippingEmptyRowsAndColumns
{
    public static void Run()
    {
        // ...

        using (var viewer = new Viewer("invoice.xlsx"))
        {
            // Convert the spreadsheet to PDF.
            var viewOptions = new PdfViewOptions("skip-empty-rows-and-columns.pdf");
            // Enable skipping blank rows and columns.
            viewOptions.SpreadsheetOptions.SkipEmptyRows = true;
            viewOptions.SpreadsheetOptions.SkipEmptyColumns = true;
            viewer.View(viewOptions);
        }
    }
}
