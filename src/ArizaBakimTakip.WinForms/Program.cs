using System.Globalization;
using ArizaBakimTakip.WinForms.Forms;

namespace ArizaBakimTakip.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
