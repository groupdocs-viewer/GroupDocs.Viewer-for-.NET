// Example with prerequisites. Excluded from compilation.
#if RUN_EXAMPLES_WITH_PREREQUISITES

namespace GroupDocs.Viewer.Examples.CSharp.RenderingBasics.RenderLotusNotesFiles;

using GroupDocs.Viewer.Options;
using GroupDocs.Viewer;

public static class RenderNsfWithMaxItems
{
    public static void Run()
    {
        // ...

        using (var viewer = new Viewer("your.nsf"))
        {
            // Create an HTML file.
            var viewOptions = HtmlViewOptions.ForEmbeddedResources("render-nsf-with-max-items_{0}.html");
            // Specify the maximum items to render.
            viewOptions.MailStorageOptions.MaxItems = 20;
            viewer.View(viewOptions);
        }
    }
}
#endif
