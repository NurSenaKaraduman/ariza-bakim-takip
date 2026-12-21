using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace ArizaBakimTakip.WinForms.Forms;

// Standart Form'un renk anahtarı, DevExpress form kaplamasından bağımsız çalışır.
internal sealed class HakkindaFormu : Form
{
    public HakkindaFormu()
    {
        Text = "Hakkında";
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        ClientSize = new Size(560, 360);
        Padding = new Padding(24);

        // Yalnızca kart dışında kalan magenta alanı görünmez yapar.
        BackColor = Color.Magenta;
        TransparencyKey = Color.Magenta;

        var kart = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(24, 18, 24, 18),
            ColumnCount = 1,
            RowCount = 6
        };
        kart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        kart.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        kart.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        kart.Controls.Add(Etiket("Makine Öğrenmesi Destekli",
            14, FontStyle.Bold, Color.FromArgb(25, 47, 77)), 0, 0);
        kart.Controls.Add(Etiket("Arıza Analizi ve Bakım Takip Sistemi",
            13, FontStyle.Bold, Color.FromArgb(25, 47, 77)), 0, 1);
        kart.Controls.Add(Etiket("Makine ölçümlerini analiz eder, arıza tahminlerini ve bakım kayıtlarını takip eder.",
            10, FontStyle.Regular, Color.FromArgb(45, 55, 68)), 0, 2);
        kart.Controls.Add(Etiket("Kullanılan teknolojiler", 10, FontStyle.Bold,
            Color.FromArgb(25, 47, 77)), 0, 3);
        kart.Controls.Add(Etiket("C# · .NET 10 · Windows Forms · DevExpress\nEF Core · SQLite · ML.NET (FastTree)",
            10, FontStyle.Regular, Color.FromArgb(45, 55, 68)), 0, 4);
        var kapat = new SimpleButton
        {
            Text = "Kapat",
            Dock = DockStyle.Right,
            Width = 104,
            DialogResult = DialogResult.Cancel
        };
        kapat.Click += (_, _) => Close();
        kart.Controls.Add(kapat, 0, 5);
        Controls.Add(kart);
        CancelButton = kapat;
        ActiveControl = kapat;
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape)
        {
            Close();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private static LabelControl Etiket(string metin, float boyut, FontStyle stil, Color renk)
    {
        var etiket = new LabelControl
        {
            Text = metin,
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Margin = new Padding(0)
        };
        etiket.Appearance.Font = new Font("Segoe UI", boyut, stil);
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        return etiket;
    }
}
