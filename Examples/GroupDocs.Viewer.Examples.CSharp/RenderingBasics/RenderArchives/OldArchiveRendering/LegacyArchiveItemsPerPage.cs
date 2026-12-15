// Example with prerequisites. Excluded from compilation.
#if RUN_EXAMPLES_WITH_PREREQUISITES

namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderArchives.OldArchiveRendering;

using System.IO;
using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class LegacyArchiveItemsPerPage
{
    public static void Run()
    {
        // ...
        string zipPath = "documents.zip";
        if (!System.IO.File.Exists(zipPath)){ return; }

        using (var viewer = new Viewer(zipPath))
        {
            // Create an HTML file for the top folder and each subfolder in the archive.
            // {0} is replaced with the current page number in the output file name.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("legacy-archive-items-per-page_{0}.html");
            // Specify the number of items to display on each HTML page.
            viewOptions.ArchiveOptions.ItemsPerPage = 10;
            viewer.View(viewOptions);
        }
    }
}
#endif
