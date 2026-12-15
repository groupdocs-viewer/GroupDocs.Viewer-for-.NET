namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfToPdf
{
    public static void Run()
    {
        // ...
        string nfsFilePath = "your.nsf";
        if(!System.IO.File.Exists(nfsFilePath)){ return;}

        using (var viewer = new Viewer(nfsFilePath))
        {
            // Create a PDF file.
            var viewOptions = new PdfViewOptions("output.pdf");
            viewer.View(viewOptions);
        }
    }
}
