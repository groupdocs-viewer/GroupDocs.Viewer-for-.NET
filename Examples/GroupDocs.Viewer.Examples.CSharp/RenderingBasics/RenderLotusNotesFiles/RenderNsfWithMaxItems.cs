namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfWithMaxItems
{
    public static void Run()
    {
        // ...
        string nsfFilePath = "your.nsf";
        if(!System.IO.File.Exists(nsfFilePath)){ return;}

        using (var viewer = new Viewer(nsfFilePath))
        {
            // Create an HTML file.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("render-nsf-with-max-items_{0}.html");
            // Specify the maximum items to render.
            viewOptions.MailStorageOptions.MaxItems = 20;
            viewer.View(viewOptions);
        }
    }
}
