namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderSpreadsheets.SpecifyRenderingOptions;

using System;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderingGridLines
{
    public static void Run()
    {
        // ...

        using (var viewer = new Viewer("invoice.xlsx"))
        {
            // Convert the spreadsheet to PDF.
            var viewOptions = new PdfViewOptions("render-grid-lines.pdf");
            // Render grid lines.
            viewOptions.SpreadsheetOptions.RenderGridLines = true;
            viewer.View(viewOptions);
        }
    }
}
