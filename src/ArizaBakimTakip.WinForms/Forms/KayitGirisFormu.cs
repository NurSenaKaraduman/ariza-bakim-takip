using System.Diagnostics;
using ArizaBakimTakip.Application.Exceptions;
using DevExpress.XtraEditors;

namespace ArizaBakimTakip.WinForms.Forms;

// Ölçüm ve bakım formlarında ortak Kaydet/İptal ve hata yönetimi.
internal sealed class KayitGirisFormu : XtraForm
{
    private readonly TableLayoutPanel tablo = new() { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 0 };
    private readonly SimpleButton kaydetButton = new() { Text = "Kaydet", Size = new Size(110, 36) };
    private readonly SimpleButton iptalButton = new() { Text = "İptal", Size = new Size(110, 36), DialogResult = DialogResult.Cancel };
    private readonly Func<Task> kaydet;
    private bool kaydediliyor;

    public KayitGirisFormu(string baslik, int yukseklik, Func<Task> kaydet)
    {
        this.kaydet = kaydet;
        Text = baslik;
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(520, yukseklik);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(tablo);
        AcceptButton = kaydetButton;
        CancelButton = iptalButton;
        kaydetButton.Click += KaydetButton_Click;
        FormClosing += (_, e) => { if (kaydediliyor) e.Cancel = true; };
    }

    public void AlanEkle(string etiket, Control kontrol, int yukseklik = 40)
    {
        int satir = tablo.RowCount++;
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        tablo.Controls.Add(new LabelControl { Text = etiket, Anchor = AnchorStyles.Left }, 0, satir);
        kontrol.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        tablo.Controls.Add(kontrol, 1, satir);
    }

    public DialogResult Goster(IWin32Window? sahip)
    {
        int satir = tablo.RowCount++;
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        dugmeler.Controls.Add(iptalButton);
        dugmeler.Controls.Add(kaydetButton);
        tablo.Controls.Add(dugmeler, 0, satir);
        tablo.SetColumnSpan(dugmeler, 2);
        return ShowDialog(sahip);
    }

    private async void KaydetButton_Click(object? sender, EventArgs e)
    {
        if (kaydediliyor) return;
        kaydediliyor = true;
        tablo.Enabled = false;
        bool basarili = false;
        try { await kaydet(); basarili = true; }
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
            XtraMessageBox.Show(this, "Kayıt tamamlanamadı. Tekrar deneyin.", "Kayıt hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { kaydediliyor = false; tablo.Enabled = true; }
        if (basarili) DialogResult = DialogResult.OK;
    }
}
