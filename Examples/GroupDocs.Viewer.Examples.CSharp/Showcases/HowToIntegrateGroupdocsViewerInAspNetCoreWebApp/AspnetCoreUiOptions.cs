// Example with prerequisites. Excluded from compilation.
#if RUN_EXAMPLES_WITH_PREREQUISITES

namespace GroupDocs.Viewer.Examples.CSharp.Showcases.HowToIntegrateGroupdocsViewerInAspNetCoreWebApp;

public static class AspnetCoreUiOptions
{
    public static void Run()
    {
        builder.Services
            .AddGroupDocsViewerUI(config =>
            {
                config.EnableRotate = false;
                config.EnableThemeSwitcher = false;
            });
    }
}
#endif
