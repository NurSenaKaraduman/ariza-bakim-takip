using System.Diagnostics;
using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace ArizaBakimTakip.WinForms.Forms;

// Ölçüm ve bakım ekranları aynı makine seçimini ve hata yönetimini kullanır.
internal abstract class MakineKayitPaneli : XtraUserControl
{
    private readonly IMakineServisi makineler;
    private readonly ComboBoxEdit makineSecimi = new() { Width = 300 };
    private readonly FlowLayoutPanel secimSatiri = new() { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(4) };
    private readonly FlowLayoutPanel komutlar = new() { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(4) };
    private readonly LabelControl durumLabel = new() { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, Padding = new Padding(10, 0, 0, 0) };
    protected readonly Panel Govde = new() { Dock = DockStyle.Fill };
    public bool IslemSuruyor { get; private set; }

    protected int? SeciliMakineId => (makineSecimi.SelectedItem as MakineSecenegi)?.Id;
    protected string SeciliMakineAdi => (makineSecimi.SelectedItem as MakineSecenegi)?.ToString() ?? "";
    protected string Durum { set => durumLabel.Text = value; }

    protected MakineKayitPaneli(IMakineServisi makineler)
    {
        this.makineler = makineler;
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(8) };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        makineSecimi.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        makineSecimi.Margin = new Padding(6, 6, 10, 0);
        secimSatiri.Controls.Add(new LabelControl { Text = "Makine", Margin = new Padding(8, 10, 2, 0) });
        secimSatiri.Controls.Add(makineSecimi);
        var yenile = new SimpleButton { Text = "Yenile", Size = new Size(100, 32) };
        yenile.Click += async (_, _) => await AktiflesAsync();
        secimSatiri.Controls.Add(yenile);
        duzen.Controls.Add(secimSatiri, 0, 0);
        duzen.Controls.Add(komutlar, 0, 1);
        duzen.Controls.Add(Govde, 0, 2);
        duzen.Controls.Add(durumLabel, 0, 3);
        Controls.Add(duzen);

        makineSecimi.SelectedIndexChanged += async (_, _) =>
            await CalistirAsync(() => KayitlariYukleAsync(SeciliMakineId));
    }

    protected void DugmeEkle(string yazi, Func<Task> islem, int genislik = 130)
    {
        var dugme = new SimpleButton { Text = yazi, Size = new Size(genislik, 34) };
        dugme.Click += async (_, _) => await CalistirAsync(islem);
        komutlar.Controls.Add(dugme);
    }

    public async Task AktiflesAsync()
    {
        await CalistirAsync(async () =>
        {
            var onceki = SeciliMakineId;
            var liste = await makineler.ListeleAsync();
            makineSecimi.Properties.Items.Clear();
            foreach (var m in liste)
                makineSecimi.Properties.Items.Add(new MakineSecenegi(m.Id, m.Kod, m.Ad));

            var index = onceki.HasValue
                ? liste.ToList().FindIndex(m => m.Id == onceki.Value) : -1;
            makineSecimi.SelectedIndex = liste.Count == 0 ? -1 : Math.Max(0, index);
            await KayitlariYukleAsync(SeciliMakineId);
        });
    }

    protected abstract Task KayitlariYukleAsync(int? makineId);

    protected int MakineIdAl() => SeciliMakineId
        ?? throw new IsKuraliException("Önce Makine yönetiminde bir makine oluşturun ve burada seçin.");

    protected async Task CalistirAsync(Func<Task> islem)
    {
        if (IslemSuruyor) return;
        IslemSuruyor = true;
        secimSatiri.Enabled = komutlar.Enabled = Govde.Enabled = false;
        try { await islem(); }
        catch (IsKuraliException hata)
        {
            XtraMessageBox.Show(FindForm(), hata.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException hata)
        {
            XtraMessageBox.Show(FindForm(), hata.Message, "Geçersiz giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception hata)
        {
            Debug.WriteLine(hata);
            Durum = "İşlem tamamlanamadı. Listeyi yenileyin.";
            XtraMessageBox.Show(FindForm(), "İşlem tamamlanamadı. Veritabanı bağlantısını kontrol edin.", "Uygulama hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            secimSatiri.Enabled = komutlar.Enabled = Govde.Enabled = true;
            IslemSuruyor = false;
        }
    }

    protected bool Onayla(string mesaj) =>
        XtraMessageBox.Show(FindForm(), mesaj, "İşlem onayı", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    protected static (GridControl Grid, GridView View) GridOlustur(params (string Alan, string Baslik, int Genislik)[] sutunlar)
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView { GridControl = grid };
        grid.ViewCollection.Add(view);
        grid.MainView = view;
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowAutoFilterRow = true;
        view.OptionsView.ColumnAutoWidth = false;
        view.RowHeight = 30;
        int index = 0;
        foreach (var s in sutunlar)
            view.Columns.Add(new GridColumn { FieldName = s.Alan, Caption = s.Baslik, Visible = true,
                VisibleIndex = index++, Width = s.Genislik });
        return (grid, view);
    }

    protected static void TarihBicimi(GridView view, string alan, string bicim = "dd.MM.yyyy HH:mm")
    {
        var sutun = view.Columns[alan];
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = bicim;
    }

    private sealed record MakineSecenegi(int Id, string Kod, string Ad)
    {
        public override string ToString() => $"{Kod} - {Ad}";
    }
}
