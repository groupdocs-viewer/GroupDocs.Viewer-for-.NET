namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfToPdf
{
    public static void Run()
    {
        // ...
        string nsfFilePath = "your.nsf";
        if(!System.IO.File.Exists(nsfFilePath)){ return;}

        using (var viewer = new Viewer(nsfFilePath))
        {
            // Create a PDF file.
            var viewOptions = new PdfViewOptions("output.pdf");
            viewer.View(viewOptions);
        }
    }
}
