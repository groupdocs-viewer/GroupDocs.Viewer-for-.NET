namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using System.IO;
using System;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfToPng
{
    public static void Run()
    {
        // ...
        string nsfFilePath = "your.nsf";
        if(!System.IO.File.Exists(nsfFilePath)){ return;}

        using (var viewer = new Viewer(nsfFilePath))
        {
            // Convert the NSF file to PNG.
            // {0} is replaced with the page numbers in the output image names.
            var viewOptions = new PngViewOptions("output_{0}.png");
            //  Set width and height.
            viewOptions.Width = 800;
            viewOptions.Height = 1000;
            viewer.View(viewOptions);
        }
    }
}
