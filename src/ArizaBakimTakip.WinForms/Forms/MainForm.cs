using System.ComponentModel;
using ArizaBakimTakip.Domain.Entities;
using DevExpress.XtraEditors;

namespace ArizaBakimTakip.WinForms.Forms;

public partial class MainForm : XtraForm
{
    public MainForm()
    {
        InitializeComponent();

        // Tasarım ekranında örnek veriyi veya çalışma zamanı işlemlerini çalıştırma.
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            OrnekleriYukle();
        }
    }

    private void OrnekleriYukle()
    {
        // İlk gün yalnızca form ve DevExpress bağlantısını doğruluyoruz.
        // Bu örnekler bellektedir; henüz veritabanına kayıt yapılmaz.
        var makineler = new BindingList<Makine>
        {
            new(1, "CNC-001", "CNC Freze", "Örnek Model A"),
            new(2, "TOR-002", "Torna Tezgâhı", "Örnek Model B"),
            new(3, "PRS-003", "Hidrolik Pres", "Örnek Model C")
        };

        makinelerGrid.DataSource = makineler;
        durumLabel.Text = $"Kurulum denemesi  |  {makineler.Count} örnek kayıt  |  Veritabanına kaydedilmez";
    }

    private void OrnekleriYenileButton_Click(object? sender, EventArgs e)
    {
        OrnekleriYukle();
    }
}
