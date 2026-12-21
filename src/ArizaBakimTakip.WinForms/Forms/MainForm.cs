using System.ComponentModel;
using System.Diagnostics;
using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;

namespace ArizaBakimTakip.WinForms.Forms;

public partial class MainForm : XtraForm
{
    private readonly IMakineServisi? makineServisi;
    private bool islemSuruyor;
    private Func<bool>? digerSekmelerMesgul;
    private bool HerhangiBirIslemSuruyor => islemSuruyor || (digerSekmelerMesgul?.Invoke() ?? false);

    // Tasarımcı formu veritabanına bağlanmadan açabilir.
    public MainForm() => InitializeComponent();

    public MainForm(IMakineServisi makineServisi, IOlcumServisi olcumServisi,
        IBakimServisi bakimServisi, IAnalizServisi analizServisi) : this()
    {
        this.makineServisi = makineServisi ?? throw new ArgumentNullException(nameof(makineServisi));
        SekmeleriOlustur(olcumServisi, bakimServisi, analizServisi);
        Shown += async (_, _) => await IslemYapAsync(() => ListeleAsync());
        FormClosing += (_, e) => { if (islemSuruyor) e.Cancel = true; };
    }

    private void SekmeleriOlustur(IOlcumServisi olcumServisi, IBakimServisi bakimServisi, IAnalizServisi analizServisi)
    {
        var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };
        var makineler = new XtraTabPage { Text = "Makine yönetimi" };
        var olcumler = new XtraTabPage { Text = "Ölçüm ve analiz" };
        var bakimlar = new XtraTabPage { Text = "Bakım kayıtları" };
        var olcumPanel = new OlcumPaneli(Servis, olcumServisi, analizServisi) { Dock = DockStyle.Fill };
        var bakimPanel = new BakimPaneli(Servis, bakimServisi) { Dock = DockStyle.Fill };

        // İlk ekranın mevcut DevExpress kontrollerini makine sekmesinde koruyoruz.
        makineler.Controls.Add(makinelerGrid);
        makineler.Controls.Add(durumLabel);
        makineler.Controls.Add(baslikPanel);
        olcumler.Controls.Add(olcumPanel);
        bakimlar.Controls.Add(bakimPanel);
        sekmeler.TabPages.AddRange(new[] { makineler, olcumler, bakimlar });
        Controls.Add(sekmeler);
        sekmeler.SelectedTabPage = makineler;
        digerSekmelerMesgul = () => olcumPanel.IslemSuruyor || bakimPanel.IslemSuruyor;
        // Menü, kısayol ve normal sekme tıklaması aynı geçiş korumasını kullanır.
        sekmeler.SelectedPageChanging += (_, e) => e.Cancel = HerhangiBirIslemSuruyor;
        sekmeler.SelectedPageChanged += async (_, _) =>
        {
            if (sekmeler.SelectedTabPage == olcumler) await olcumPanel.AktiflesAsync();
            else if (sekmeler.SelectedTabPage == bakimlar) await bakimPanel.AktiflesAsync();
            else await IslemYapAsync(() => ListeleAsync());
        };
        FormClosing += (_, e) => { if (olcumPanel.IslemSuruyor || bakimPanel.IslemSuruyor) e.Cancel = true; };
        MenuOlustur(sekmeler, makineler, olcumler, bakimlar);
    }

    private IMakineServisi Servis => makineServisi
        ?? throw new InvalidOperationException("Makine servisi başlatılmadı.");

    private async Task ListeleAsync(int? secilecekId = null)
    {
        var makineler = await Servis.ListeleAsync();
        makinelerGrid.DataSource = new BindingList<Makine>(makineler.ToList());
        if (secilecekId.HasValue)
        {
            var satir = makinelerView.LocateByValue(nameof(Makine.Id), secilecekId.Value);
            if (makinelerView.IsDataRow(satir))
                makinelerView.FocusedRowHandle = satir;
        }
        durumLabel.Text = $"{makineler.Count} kayıt  |  SQLite veritabanı";
    }

    private async void YenileButton_Click(object? sender, EventArgs e)
        => await IslemYapAsync(() => ListeleAsync());

    private async void EkleButton_Click(object? sender, EventArgs e)
    {
        await IslemYapAsync(async () =>
        {
            using var form = new MakineDuzenlemeForm("Makine ekle", null,
                (kod, ad, model) => Servis.EkleAsync(kod, ad, model));
            if (form.ShowDialog(this) == DialogResult.OK)
                await ListeleAsync(form.KaydedilenId);
        });
    }

    private async void GuncelleButton_Click(object? sender, EventArgs e)
    {
        if (SeciliMakine() is not Makine makine) return;
        await IslemYapAsync(async () =>
        {
            using var form = new MakineDuzenlemeForm("Makineyi düzenle", makine,
                (kod, ad, model) => Servis.GuncelleAsync(makine.Id, kod, ad, model));
            if (form.ShowDialog(this) == DialogResult.OK)
                await ListeleAsync(form.KaydedilenId);
        });
    }

    private async void SilButton_Click(object? sender, EventArgs e)
    {
        if (SeciliMakine() is not Makine makine) return;
        if (XtraMessageBox.Show(this, $"'{makine.Kod} - {makine.Ad}' kaydı silinsin mi?",
            "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        await IslemYapAsync(async () =>
        {
            await Servis.SilAsync(makine.Id);
            await ListeleAsync();
        });
    }

    private Makine? SeciliMakine()
    {
        if (makinelerView.GetFocusedRow() is Makine makine) return makine;
        XtraMessageBox.Show(this, "Önce listeden bir makine seçin.", "Makine seçimi",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private async Task IslemYapAsync(Func<Task> islem)
    {
        if (islemSuruyor) return;
        islemSuruyor = true;
        baslikPanel.Enabled = makinelerGrid.Enabled = false;
        try { await islem(); }
        catch (IsKuraliException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Geçersiz giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception hata)
        {
            Debug.WriteLine(hata);
            durumLabel.Text = "İşlem tamamlanamadı. Listeyi yenileyin.";
            XtraMessageBox.Show(this, "Veritabanı işlemi tamamlanamadı. Listeyi yenileyip yeniden deneyin.",
                "Uygulama hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            baslikPanel.Enabled = makinelerGrid.Enabled = true;
            islemSuruyor = false;
        }
    }
}
