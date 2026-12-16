namespace GroupDocs.Viewer.Examples.CSharp.DeveloperGuide.RenderingDocuments.RenderingToPdf.OptimizationPdf.OptimizationPdfForWeb;

using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class OptimizePdfForWeb
{
    public static void Run()
    {
        // ...

        using (var viewer = new Viewer("sample.docx"))
        {
            PdfViewOptions viewOptions = new PdfViewOptions();
            viewOptions.PdfOptimizationOptions = new PdfOptimizationOptions
            {
                Lineriaze = true
            };

            viewer.View(viewOptions);
        }
    }
}
