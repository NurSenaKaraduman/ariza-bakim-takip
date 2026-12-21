using ArizaBakimTakip.Infrastructure.Reporting;
using DevExpress.XtraEditors;

namespace ArizaBakimTakip.WinForms.Forms;

public partial class MainForm
{
    private async Task MakinePdfKaydetAsync()
    {
        if (HerhangiBirIslemSuruyor) return;
        using var secim = new SaveFileDialog
        {
            Title = "Tüm makinelerin envanter raporunu kaydet",
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            DefaultExt = "pdf", AddExtension = true, OverwritePrompt = true,
            FileName = $"Makine_Envanteri_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
        };
        if (secim.ShowDialog(this) != DialogResult.OK) return;
        await IslemYapAsync(async () =>
        {
            var liste = await Servis.ListeleAsync();
            await Task.Run(() => MakinePdfRaporu.Kaydet(secim.FileName, liste));
            XtraMessageBox.Show(this, "PDF raporu kaydedildi:\n" + secim.FileName,
                "Rapor hazır", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }
}
