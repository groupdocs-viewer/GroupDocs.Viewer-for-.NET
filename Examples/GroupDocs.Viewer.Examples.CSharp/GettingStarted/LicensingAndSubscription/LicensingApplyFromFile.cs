// Example with prerequisites. Excluded from compilation.
#if RUN_EXAMPLES_WITH_PREREQUISITES

namespace GroupDocs.Viewer.Examples.CSharp.GettingStarted.LicensingAndSubscription;

using GroupDocs.Viewer;

public static class LicensingApplyFromFile
{
    public static void Run()
    {
        // ...

        string licensePath = "GroupDocs.Viewer.lic";
        License license = new License();
        license.SetLicense(licensePath);
    }
}
#endif
