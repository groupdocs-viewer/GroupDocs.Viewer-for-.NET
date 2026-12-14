namespace GroupDocs.Viewer.Examples.CSharp.GettingStarted.LicensingAndSubscription;

using System.IO;
using GroupDocs.Viewer;

public static class LicensingApplyFromFile
{
    public static void Run()
    {
        // ...

        string licensePath = "GroupDocs.Viewer.lic";
        if (File.Exists(licensePath))
        {
            License license = new License();
            license.SetLicense(licensePath);
        }
    }
}
