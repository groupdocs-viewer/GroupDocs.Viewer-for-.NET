namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderArchives.OldArchiveRendering;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class LegacyArchiveSpecificFolder
{
    public static void Run()
    {
        // ...
        string zipPath = "documents.zip";
        if (!System.IO.File.Exists(zipPath)){ return; }

        using (var viewer = new Viewer(zipPath))
        {
            // Create an HTML file.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("legacy-archive-specific-folder.html");
            // Specify a folder to render items from.
            viewOptions.ArchiveOptions.Folder = "Documents/CAD files";
            viewer.View(viewOptions);
        }
    }
}
