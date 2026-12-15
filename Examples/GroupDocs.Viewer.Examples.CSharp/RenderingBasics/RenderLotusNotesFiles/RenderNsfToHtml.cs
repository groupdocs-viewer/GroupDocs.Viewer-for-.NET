namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfToHtml
{
    public static void Run()
    {
        // ...
        string nfsFilePath = "your.nsf";
        if(!System.IO.File.Exists(nfsFilePath)){ return;}

        using (var viewer = new Viewer(nfsFilePath))
        {
           // Create an HTML file.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("output.html");
            viewer.View(viewOptions);
        }
    }
}
