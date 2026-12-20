using System.Globalization;
using System.Diagnostics;
using ArizaBakimTakip.Application.Services;
using ArizaBakimTakip.Infrastructure.Data;
using ArizaBakimTakip.Infrastructure.Repositories;
using ArizaBakimTakip.WinForms.Forms;
using DevExpress.XtraEditors;

namespace ArizaBakimTakip.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
        ApplicationConfiguration.Initialize();
        try
        {
            // Çalışma klasörü değişse bile kullanıcı aynı veritabanını kullanır.
            var dosyaYolu = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ArizaBakimTakip", "ariza-bakim.db");
            var secenekler = VeritabaniBaglantisi.SecenekleriOlustur(dosyaYolu);
            using (var context = new ArizaBakimDbContext(secenekler))
                context.Database.EnsureCreated();

            var makineDeposu = new MakineDeposu(secenekler);
            var olcumDeposu = new OlcumDeposu(secenekler);
            var makineServisi = new MakineServisi(makineDeposu);
            var olcumServisi = new OlcumServisi(olcumDeposu, makineDeposu);
            var bakimServisi = new BakimServisi(new BakimDeposu(secenekler), makineDeposu);
            var tahminci = new KayitliModelTahmincisi(Path.Combine(AppContext.BaseDirectory, "models", "ariza-model.zip"));
            var analizServisi = new AnalizServisi(olcumDeposu, new AnalizDeposu(secenekler), tahminci);
            System.Windows.Forms.Application.Run(new MainForm(makineServisi, olcumServisi, bakimServisi, analizServisi));
        }
        catch (Exception hata)
        {
            Debug.WriteLine(hata);
            XtraMessageBox.Show("Uygulama başlatılamadı. Veritabanına erişimi kontrol edin.",
                "Başlatma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
