using System.Diagnostics;
using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Domain.Entities;
using DevExpress.XtraEditors;

namespace ArizaBakimTakip.WinForms.Forms;

// Ekleme ve düzenleme aynı formu kullanır; iş kuralları servis katmanındadır.
internal sealed class MakineDuzenlemeForm : XtraForm
{
    private readonly TextEdit kodEdit = new();
    private readonly TextEdit adEdit = new();
    private readonly TextEdit modelEdit = new();
    private readonly SimpleButton kaydetButton = new() { Text = "Kaydet", Size = new Size(110, 36) };
    private readonly SimpleButton iptalButton = new() { Text = "İptal", Size = new Size(110, 36), DialogResult = DialogResult.Cancel };
    private readonly Func<string, string, string, Task<Makine>> kaydet;
    private bool kaydediliyor;
    public int KaydedilenId { get; private set; }

    public MakineDuzenlemeForm(string baslik, Makine? makine, Func<string, string, string, Task<Makine>> kaydet)
    {
        this.kaydet = kaydet;
        Text = baslik;
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 230);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        kodEdit.Properties.MaxLength = 30;
        adEdit.Properties.MaxLength = modelEdit.Properties.MaxLength = 100;
        kodEdit.Text = makine?.Kod ?? "";
        adEdit.Text = makine?.Ad ?? "";
        modelEdit.Text = makine?.Model ?? "";

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 4 };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 3; i++) tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AlanEkle(tablo, "Makine kodu", kodEdit, 0);
        AlanEkle(tablo, "Makine adı", adEdit, 1);
        AlanEkle(tablo, "Model", modelEdit, 2);

        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        dugmeler.Controls.Add(iptalButton);
        dugmeler.Controls.Add(kaydetButton);
        tablo.Controls.Add(dugmeler, 0, 3);
        tablo.SetColumnSpan(dugmeler, 2);
        Controls.Add(tablo);
        AcceptButton = kaydetButton;
        CancelButton = iptalButton;
        kaydetButton.Click += KaydetButton_Click;
        FormClosing += (_, e) => { if (kaydediliyor) e.Cancel = true; };
    }

    private static void AlanEkle(TableLayoutPanel tablo, string ad, TextEdit editor, int satir)
    {
        tablo.Controls.Add(new LabelControl { Text = ad, Anchor = AnchorStyles.Left }, 0, satir);
        editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        tablo.Controls.Add(editor, 1, satir);
    }

    private async void KaydetButton_Click(object? sender, EventArgs e)
    {
        if (kaydediliyor) return;
        if (string.IsNullOrWhiteSpace(kodEdit.Text) || string.IsNullOrWhiteSpace(adEdit.Text) || string.IsNullOrWhiteSpace(modelEdit.Text))
        {
            XtraMessageBox.Show(this, "Makine kodu, adı ve modeli boş bırakılamaz.", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        kaydediliyor = true;
        kaydetButton.Enabled = iptalButton.Enabled = false;
        try { KaydedilenId = (await kaydet(kodEdit.Text, adEdit.Text, modelEdit.Text)).Id; }
        catch (IsKuraliException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Kayıt yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Geçersiz giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception hata)
        {
            Debug.WriteLine(hata);
            XtraMessageBox.Show(this, "Kayıt tamamlanamadı. Veritabanı bağlantısını kontrol edip yeniden deneyin.",
                "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            kaydediliyor = false;
            kaydetButton.Enabled = iptalButton.Enabled = true;
        }

        if (KaydedilenId > 0) DialogResult = DialogResult.OK;
    }
}
