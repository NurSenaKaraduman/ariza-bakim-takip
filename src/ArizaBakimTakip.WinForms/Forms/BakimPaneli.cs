using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace ArizaBakimTakip.WinForms.Forms;

internal sealed class BakimPaneli : MakineKayitPaneli
{
    private readonly IBakimServisi bakimlar;
    private readonly GridControl grid;
    private readonly GridView view;

    public BakimPaneli(IMakineServisi makineler, IBakimServisi bakimlar) : base(makineler)
    {
        this.bakimlar = bakimlar;
        (grid, view) = GridOlustur(("Id", "No", 60), ("Tarih", "Bakım tarihi", 150),
            ("Aciklama", "Bakım açıklaması", 550), ("Durum", "Durum", 150));
        view.OptionsView.ColumnAutoWidth = true;
        TarihBicimi(view, "Tarih", "dd.MM.yyyy");
        Govde.Controls.Add(grid);
        DugmeEkle("Bakım ekle", () => DuzenleAsync(null));
        DugmeEkle("Düzenle", () => DuzenleAsync(SeciliBakim()));
        DugmeEkle("Durumu değiştir", DurumDegistirAsync, 155);
        DugmeEkle("Sil", SilAsync, 100);
    }

    protected override async Task KayitlariYukleAsync(int? makineId)
    {
        var liste = makineId.HasValue ? await bakimlar.ListeleAsync(makineId.Value) : Array.Empty<BakimKaydi>();
        grid.DataSource = liste.Select(b => new BakimSatiri(b.Id, b.BakimTarihi, b.Aciklama,
            b.Tamamlandi ? "Tamamlandı" : "Bekliyor")).ToList();
        Durum = makineId.HasValue ? $"{liste.Count} bakım kaydı  |  {liste.Count(b => b.Tamamlandi)} tamamlandı"
            : "Bakım kaydı eklemek için bir makine oluşturun.";
    }

    private BakimSatiri SeciliBakim() => view.GetFocusedRow() as BakimSatiri
        ?? throw new IsKuraliException("Önce listeden bir bakım kaydı seçin.");

    private async Task DuzenleAsync(BakimSatiri? secim)
    {
        int id = MakineIdAl();
        var mevcut = secim is null ? null : await bakimlar.GetirAsync(secim.Id);
        var tarih = new DateEdit { EditValue = mevcut?.BakimTarihi ?? DateTime.Today };
        tarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        var aciklama = new MemoEdit { Text = mevcut?.Aciklama ?? "", Height = 100 };
        aciklama.Properties.MaxLength = 1000;
        var tamamlandi = new CheckEdit { Text = "Tamamlandı", Checked = mevcut?.Tamamlandi ?? false };

        using var form = new KayitGirisFormu(mevcut is null ? "Bakım ekle" : "Bakımı düzenle", 305, async () =>
        {
            if (tarih.EditValue is not DateTime deger) throw new IsKuraliException("Bakım tarihini girin.");
            if (string.IsNullOrWhiteSpace(aciklama.Text)) throw new IsKuraliException("Bakım açıklaması boş olamaz.");
            if (mevcut is null) await bakimlar.EkleAsync(id, deger.Date, aciklama.Text, tamamlandi.Checked);
            else await bakimlar.GuncelleAsync(mevcut.Id, deger.Date, aciklama.Text, tamamlandi.Checked);
        });
        form.AlanEkle("Bakım tarihi", tarih);
        form.AlanEkle("Açıklama", aciklama, 116);
        form.AlanEkle("Durum", tamamlandi);
        if (form.Goster(FindForm()) == DialogResult.OK)
            await KayitlariYukleAsync(id);
    }

    private async Task DurumDegistirAsync()
    {
        var bakim = await bakimlar.GetirAsync(SeciliBakim().Id);
        await bakimlar.GuncelleAsync(bakim.Id, bakim.BakimTarihi, bakim.Aciklama, !bakim.Tamamlandi);
        await KayitlariYukleAsync(SeciliMakineId);
    }

    private async Task SilAsync()
    {
        var bakim = SeciliBakim();
        if (!Onayla($"#{bakim.Id} numaralı bakım kaydı silinsin mi?")) return;
        await bakimlar.SilAsync(bakim.Id);
        await KayitlariYukleAsync(SeciliMakineId);
    }

    private sealed record BakimSatiri(int Id, DateTime Tarih, string Aciklama, string Durum);
}
