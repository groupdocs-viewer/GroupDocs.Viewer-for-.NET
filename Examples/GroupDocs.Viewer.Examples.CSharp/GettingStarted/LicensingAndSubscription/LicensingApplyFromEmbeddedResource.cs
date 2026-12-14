namespace GroupDocs.Viewer.Examples.CSharp.GettingStarted.LicensingAndSubscription;

using System;
using GroupDocs.Viewer;

public static class LicensingApplyFromEmbeddedResource
{
    public static void Run()
    {
        // ...

        string embedded = ""; //Your embedded resource
        if (!String.IsNullOrEmpty(embedded))
        {
            License license = new License();
            license.SetLicense(embedded);
        }
    }
}
