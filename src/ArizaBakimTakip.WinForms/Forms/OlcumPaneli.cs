using System.Globalization;
using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace ArizaBakimTakip.WinForms.Forms;

internal sealed class OlcumPaneli : MakineKayitPaneli
{
    private readonly IOlcumServisi olcumler;
    private readonly IAnalizServisi analizler;
    private readonly GridControl olcumGrid;
    private readonly GridView olcumView;
    private readonly GridControl analizGrid;
    private readonly GridView analizView;
    private readonly LabelControl analizBaslik;

    public OlcumPaneli(IMakineServisi makineler, IOlcumServisi olcumler, IAnalizServisi analizler) : base(makineler)
    {
        this.olcumler = olcumler;
        this.analizler = analizler;

        (olcumGrid, olcumView) = GridOlustur(
            ("Id", "No", 50), ("KayitZamaniUtc", "Kayıt zamanı (UTC)", 150), ("UrunTipi", "Ürün tipi", 75),
            ("HavaSicakligiKelvin", "Hava (K)", 95), ("IslemSicakligiKelvin", "İşlem (K)", 95),
            ("DonusHiziRpm", "Devir (rpm)", 110), ("TorkNm", "Tork (Nm)", 100), ("TakimAsinmasiDakika", "Aşınma (dk)", 110));
        TarihBicimi(olcumView, "KayitZamaniUtc");
        (analizGrid, analizView) = GridOlustur(
            ("Id", "No", 48), ("AnalizZamaniUtc", "Analiz zamanı (UTC)", 150), ("Karar", "Model kararı", 135),
            ("Skor", "Ham skor", 100), ("ModelSurumu", "Model sürümü", 245));
        TarihBicimi(analizView, "AnalizZamaniUtc");
        analizView.OptionsView.ShowAutoFilterRow = false;
        analizView.Columns["Skor"].DisplayFormat.FormatType = FormatType.Numeric;
        analizView.Columns["Skor"].DisplayFormat.FormatString = "0.0000";

        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        analizBaslik = new LabelControl { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None,
            Text = "Analiz geçmişi – ölçüm seçin.\nHam skor güven yüzdesi değildir; sentetik veri testi gerçek fabrika başarısını kanıtlamaz." };
        analizBaslik.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        duzen.Controls.Add(olcumGrid, 0, 0);
        duzen.Controls.Add(analizBaslik, 0, 1);
        duzen.Controls.Add(analizGrid, 0, 2);
        Govde.Controls.Add(duzen);
        DugmeEkle("Ölçüm ekle", OlcumEkleAsync);
        DugmeEkle("Modelle analiz et", AnalizEtAsync, 155);
        DugmeEkle("Ölçümü sil", SilAsync);
        olcumView.FocusedRowChanged += async (_, _) => await CalistirAsync(AnalizGecmisiAsync);
    }

    protected override async Task KayitlariYukleAsync(int? makineId)
    {
        var liste = makineId.HasValue ? await olcumler.ListeleAsync(makineId.Value) : Array.Empty<Olcum>();
        olcumGrid.DataSource = liste.ToList();
        Durum = makineId.HasValue ? $"{liste.Count} ölçüm kaydı  |  SQLite" : "Ölçüm eklemek için bir makine oluşturun.";
        await AnalizGecmisiAsync();
    }

    private Olcum SeciliOlcum() => olcumView.GetFocusedRow() as Olcum
        ?? throw new IsKuraliException("Önce listeden bir ölçüm seçin.");

    private async Task AnalizGecmisiAsync()
    {
        if (olcumView.GetFocusedRow() is not Olcum olcum)
        {
            analizGrid.DataSource = Array.Empty<AnalizSatiri>();
            analizBaslik.Text = "Analiz geçmişi – ölçüm seçin.\nHam skor güven yüzdesi değildir; sentetik veri testi gerçek fabrika başarısını kanıtlamaz.";
            return;
        }

        var sonuc = await analizler.ListeleAsync(olcum.Id);
        analizGrid.DataSource = sonuc.Select(a => new AnalizSatiri(a.Id, a.AnalizZamaniUtc,
            a.ArizaVar ? "Arıza var" : "Arıza yok", a.Skor, a.ModelSurumu)).ToList();
        analizBaslik.Text = $"Ölçüm #{olcum.Id} – {sonuc.Count} analiz kaydı.\nHam skor güven yüzdesi değildir; sentetik veri testi gerçek fabrika başarısını kanıtlamaz.";
    }

    private async Task OlcumEkleAsync()
    {
        int id = MakineIdAl();
        var tip = new ComboBoxEdit();
        tip.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        foreach (string deger in new[] { "L", "M", "H" }) tip.Properties.Items.Add(deger);
        tip.SelectedIndex = -1;
        var hava = new TextEdit();
        var islem = new TextEdit();
        var devir = new TextEdit();
        var tork = new TextEdit();
        var asinma = new TextEdit();
        int kayitId = 0;

        using var form = new KayitGirisFormu("Ölçüm ekle", 360, async () =>
        {
            if (tip.SelectedItem is not string urunTipi) throw new IsKuraliException("Ürün tipi seçin (L, M veya H).");
            var kayit = await olcumler.EkleAsync(id, urunTipi, SayiAl(hava.Text, "Hava sıcaklığı"),
                SayiAl(islem.Text, "İşlem sıcaklığı"), SayiAl(devir.Text, "Devir"),
                SayiAl(tork.Text, "Tork"), SayiAl(asinma.Text, "Takım aşınması"));
            kayitId = kayit.Id;
        });
        form.AlanEkle("Ürün tipi (L/M/H)", tip);
        form.AlanEkle("Hava sıcaklığı (K)", hava);
        form.AlanEkle("İşlem sıcaklığı (K)", islem);
        form.AlanEkle("Dönüş hızı (rpm)", devir);
        form.AlanEkle("Tork (Nm)", tork);
        form.AlanEkle("Takım aşınması (dk)", asinma);
        if (form.Goster(FindForm()) != DialogResult.OK) return;
        await KayitlariYukleAsync(id);
        int satir = olcumView.LocateByValue(nameof(Olcum.Id), kayitId);
        if (olcumView.IsDataRow(satir)) olcumView.FocusedRowHandle = satir;
        await AnalizGecmisiAsync();
    }

    private async Task AnalizEtAsync()
    {
        var olcum = SeciliOlcum();
        Durum = "Kayıtlı modelle analiz yapılıyor...";
        var sonuc = await Task.Run(() => analizler.AnalizEtAsync(olcum.Id));
        await AnalizGecmisiAsync();
        Durum = $"Analiz kaydedildi  |  Model kararı: {(sonuc.ArizaVar ? "Arıza var" : "Arıza yok")}";
    }

    private async Task SilAsync()
    {
        var kayit = SeciliOlcum();
        if (!Onayla($"#{kayit.Id} numaralı ölçüm silinsin mi?")) return;
        await olcumler.SilAsync(kayit.Id);
        await KayitlariYukleAsync(SeciliMakineId);
    }

    private static float SayiAl(string metin, string ad)
    {
        if ((!float.TryParse(metin, NumberStyles.Float, CultureInfo.CurrentCulture, out float deger)
             && !float.TryParse(metin, NumberStyles.Float, CultureInfo.InvariantCulture, out deger))
            || !float.IsFinite(deger))
            throw new IsKuraliException($"{ad} için geçerli bir sayı girin.");
        return deger;
    }

    private sealed record AnalizSatiri(int Id, DateTime AnalizZamaniUtc, string Karar, float Skor, string ModelSurumu);
}
