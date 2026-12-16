namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfToHtml
{
    public static void Run()
    {
        // ...
        string nsfFilePath = "your.nsf";
        if(!System.IO.File.Exists(nsfFilePath)){ return;}

        using (var viewer = new Viewer(nsfFilePath))
        {
           // Create an HTML file.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("output.html");
            viewer.View(viewOptions);
        }
    }
}
