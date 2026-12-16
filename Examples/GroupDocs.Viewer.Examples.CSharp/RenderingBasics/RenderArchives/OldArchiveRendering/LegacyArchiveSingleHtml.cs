namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderArchives.OldArchiveRendering;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class LegacyArchiveSingleHtml
{
    public static void Run()
    {
        // ...
        string zipPath = "documents.zip";
        if (!System.IO.File.Exists(zipPath)){ return; }

        using (var viewer = new Viewer(zipPath))
        {
            // Create an HTML file.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("legacy-archive-single-html.html");
            // Render the archive file to a single page.
            viewOptions.RenderToSinglePage = true;
            viewer.View(viewOptions);
        }
    }
}
