// Example with prerequisites. Excluded from compilation.
#if RUN_EXAMPLES_WITH_PREREQUISITES

namespace GroupDocs.Viewer.Examples.CSharp.GettingStarted.LicensingAndSubscription;

using GroupDocs.Viewer;

public static class LicensingApplyFromEmbeddedResource
{
    public static void Run()
    {
        // ...

        License license = new License();
        license.SetLicense("GroupDocs.Viewer.lic");
    }
}
#endif
