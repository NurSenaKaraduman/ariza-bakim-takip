using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Application.Services;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using ArizaBakimTakip.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.KurulumKontrolu;

internal static class OlcumBakimKontrolu
{
    public static async Task CalistirAsync()
    {
        var dosya = Path.GetFullPath(Path.Combine("artifacts", "olcum-bakim-kontrol", Guid.NewGuid().ToString("N"), "kontrol.db"));
        var secenekler = VeritabaniBaglantisi.SecenekleriOlustur(dosya);
        await using (var context = new ArizaBakimDbContext(secenekler))
            await context.Database.EnsureCreatedAsync();

        var makineler = new MakineDeposu(secenekler);
        var makineServisi = new MakineServisi(makineler);
        var olcumDeposu = new OlcumDeposu(secenekler);
        var bakimDeposu = new BakimDeposu(secenekler);
        IOlcumServisi olcumler = new OlcumServisi(olcumDeposu, makineler);
        IBakimServisi bakimlar = new BakimServisi(bakimDeposu, makineler);
        var sayi = 0;
        Console.WriteLine();
        Console.WriteLine("ÖLÇÜM VE BAKIM SERVİS KONTROLLERİ");
        Console.WriteLine($"Ayrı deneme dosyası: {dosya}");

        void Dogrula(bool kosul, string aciklama)
        {
            if (!kosul) throw new InvalidOperationException($"Ölçüm/bakım kontrolü başarısız: {aciklama}");
            Console.WriteLine($"[BAŞARILI Ö/B {++sayi}] {aciklama}");
        }
        async Task HataBekleAsync<T>(Func<Task> islem, string aciklama, string? mesaj = null) where T : Exception
        {
            try { await islem(); }
            catch (T hata)
            {
                Dogrula(mesaj is null || hata.Message.Contains(mesaj, StringComparison.Ordinal), aciklama);
                return;
            }
            throw new InvalidOperationException($"Beklenen {typeof(T).Name} oluşmadı: {aciklama}");
        }

        Dogrula((await olcumler.ListeleAsync()).Count == 0 && (await bakimlar.ListeleAsync()).Count == 0, "Yeni deneme dosyası boş.");
        var a = await makineServisi.EkleAsync("OB-001", "CNC", "Model A");
        var b = await makineServisi.EkleAsync("OB-002", "Torna", "Model B");
        var bos = await makineServisi.EkleAsync("OB-003", "Pres", "Model C");
        var o1 = await olcumler.EkleAsync(a.Id, " m ", 300, 310, 1500, 0, 0);
        var o2 = await olcumler.EkleAsync(a.Id, "H", 301, 311, 1600, 40, 20);
        await olcumler.EkleAsync(b.Id, "L", 302, 312, 1700, 45, 30);
        var okunan = await new OlcumServisi(new OlcumDeposu(secenekler), makineler).GetirAsync(o1.Id);
        Dogrula(okunan.Id > 0 && okunan.MakineId == a.Id && okunan.UrunTipi == "M" && okunan.HavaSicakligiKelvin == 300
            && okunan.IslemSicakligiKelvin == 310 && okunan.DonusHiziRpm == 1500 && okunan.TorkNm == 0 && okunan.TakimAsinmasiDakika == 0,
            "Ölçüm dosyadan okundu; kategori normalize edildi, sıfır tork/aşınma kabul edildi.");
        var filtre = await olcumler.ListeleAsync(a.Id);
        Dogrula((await olcumler.ListeleAsync()).Count == 3 && filtre.Count == 2 && filtre.All(o => o.MakineId == a.Id)
            && filtre[0].Id == o2.Id && (await olcumler.ListeleAsync(bos.Id)).Count == 0, "Ölçümler makineye göre filtrelendi; en yeni kayıt önce geldi.");
        await HataBekleAsync<IsKuraliException>(() => olcumler.EkleAsync(int.MaxValue, "M", 300, 310, 1500, 40, 20), "Olmayan makineye ölçüm eklenmedi.", "makine bulunamadı");
        await HataBekleAsync<ArgumentException>(() => olcumler.EkleAsync(a.Id, "X", 300, 310, 1500, 40, 20), "Geçersiz ürün tipi reddedildi.");
        await HataBekleAsync<ArgumentOutOfRangeException>(() => olcumler.EkleAsync(a.Id, "M", float.NaN, 310, 1500, 40, 20), "NaN sıcaklık reddedildi.");
        await HataBekleAsync<ArgumentOutOfRangeException>(() => olcumler.EkleAsync(a.Id, "M", 300, 310, 0, 40, 20), "Sıfır devir reddedildi.");
        await HataBekleAsync<ArgumentOutOfRangeException>(() => olcumler.EkleAsync(a.Id, "M", 300, 310, 1500, -1, 20), "Negatif tork reddedildi.");
        await HataBekleAsync<IsKuraliException>(() => olcumler.ListeleAsync(int.MaxValue), "Olmayan makineyle ölçüm filtreleme açıklamalı hata verdi.", "makine bulunamadı");

        var b1 = await bakimlar.EkleAsync(a.Id, DateTime.Today, " Yağ kontrolü ");
        await bakimlar.EkleAsync(a.Id, DateTime.Today.AddDays(2), "Filtre kontrolü");
        await bakimlar.EkleAsync(b.Id, DateTime.Today, "Kayış kontrolü", true);
        Dogrula(b1.Id > 0 && !b1.Tamamlandi && b1.Aciklama == "Yağ kontrolü", "Bakım eklendi; açıklama temizlendi ve başlangıç durumu tamamlanmadı.");
        var bakimFiltre = await bakimlar.ListeleAsync(a.Id);
        Dogrula((await bakimlar.ListeleAsync()).Count == 3 && bakimFiltre.Count == 2 && bakimFiltre.All(x => x.MakineId == a.Id)
            && bakimFiltre[0].BakimTarihi > bakimFiltre[1].BakimTarihi && (await bakimlar.ListeleAsync(bos.Id)).Count == 0,
            "Bakımlar makineye göre filtrelendi ve tarihe göre sıralandı.");
        await bakimlar.GuncelleAsync(b1.Id, DateTime.Today.AddDays(1), "Yağ değiştirildi", true);
        var guncel = await new BakimServisi(new BakimDeposu(secenekler), makineler).GetirAsync(b1.Id);
        Dogrula(guncel.Id == b1.Id && guncel.MakineId == a.Id && guncel.Tamamlandi && guncel.Aciklama == "Yağ değiştirildi"
            && guncel.BakimTarihi == DateTime.Today.AddDays(1), "Bakım tamamlandı; tarih/açıklama güncellendi, kimlik ve makine korundu.");
        await HataBekleAsync<IsKuraliException>(() => bakimlar.EkleAsync(int.MaxValue, DateTime.Today, "Bakım"), "Olmayan makineye bakım eklenmedi.", "makine bulunamadı");
        await HataBekleAsync<ArgumentException>(() => bakimlar.EkleAsync(a.Id, default, "Bakım"), "Eksik bakım tarihi reddedildi.");
        await HataBekleAsync<ArgumentException>(() => bakimlar.EkleAsync(a.Id, DateTime.Today, new string('X', 1001)), "Aşırı uzun bakım açıklaması reddedildi.");
        await HataBekleAsync<ArgumentException>(() => bakimlar.GuncelleAsync(b1.Id, DateTime.Today.AddDays(10), " ", false), "Geçersiz bakım güncellemesi reddedildi.");
        Dogrula((await bakimlar.GetirAsync(b1.Id)).Tamamlandi && (await bakimlar.GetirAsync(b1.Id)).Aciklama == "Yağ değiştirildi", "Reddedilen bakım güncellemesi dosyayı değiştirmedi.");
        var nesne = new BakimKaydi(a.Id, DateTime.Today, "Sabit");
        await HataBekleAsync<ArgumentException>(() => { nesne.BilgileriGuncelle(DateTime.Today.AddDays(5), "", true); return Task.CompletedTask; }, "Geçersiz son alan nesne güncellemesini durdurdu.");
        Dogrula(nesne.BakimTarihi == DateTime.Today && nesne.Aciklama == "Sabit" && !nesne.Tamamlandi, "Bakım nesnesi yarım değişmedi.");

        await HataBekleAsync<IsKuraliException>(() => olcumler.GetirAsync(int.MaxValue), "Olmayan ölçümü getirme açıklamalı hata verdi.", "Ölçüm bulunamadı");
        await HataBekleAsync<IsKuraliException>(() => olcumler.SilAsync(int.MaxValue), "Olmayan ölçümü silme reddedildi.", "Ölçüm bulunamadı");
        await HataBekleAsync<IsKuraliException>(() => bakimlar.GuncelleAsync(int.MaxValue, DateTime.Today, "Bakım", true), "Olmayan bakım güncellenmedi.", "Bakım kaydı bulunamadı");
        await HataBekleAsync<ArgumentOutOfRangeException>(() => bakimlar.ListeleAsync(0), "Geçersiz makine kimliğiyle filtreleme reddedildi.");
        await bakimlar.SilAsync(b1.Id);
        Dogrula(await bakimDeposu.GetirAsync(b1.Id) is null, "Bakım kaydı silindi.");
        await HataBekleAsync<IsKuraliException>(() => bakimDeposu.GuncelleAsync(b1), "Önceden silinmiş bakım için açıklamalı hata verildi.", "artık bulunamıyor");
        await olcumler.SilAsync(o2.Id);
        Dogrula(await olcumDeposu.GetirAsync(o2.Id) is null, "Analizi olmayan ölçüm silindi.");

        // Yalnızca bu ayrı test dosyasında FK koruması için temsili sonuç oluşturulur.
        // Eğitilmiş model veya gerçek tahmin değildir.
        await using (var context = new ArizaBakimDbContext(secenekler))
        {
            context.AnalizSonuclari.Add(new AnalizSonucu(o1.Id, false, 0, "Yalnızca ilişki testi"));
            await context.SaveChangesAsync();
        }
        await HataBekleAsync<IsKuraliException>(() => olcumler.SilAsync(o1.Id), "Analizli ölçümü silme servis tarafından engellendi.", "silinemez");
        await HataBekleAsync<IsKuraliException>(() => olcumDeposu.SilAsync(o1), "Analizli ölçümü silme veritabanında da engellendi.", "silinemez");
        await HataBekleAsync<IsKuraliException>(() => olcumDeposu.EkleAsync(new Olcum(int.MaxValue, "M", 300, 310, 1500, 40, 20)), "Ölçümde yabancı anahtar hatası anlaşılır mesaja çevrildi.", "makine bulunamadı");
        await HataBekleAsync<IsKuraliException>(() => bakimDeposu.EkleAsync(new BakimKaydi(int.MaxValue, DateTime.Today, "Bakım")), "Bakımda yabancı anahtar hatası anlaşılır mesaja çevrildi.", "makine bulunamadı");
        using var iptal = new CancellationTokenSource();
        iptal.Cancel();
        await HataBekleAsync<OperationCanceledException>(() => olcumler.ListeleAsync(iptal: iptal.Token), "Ölçüm sorgusu iptal isteğini iletti.");
        await HataBekleAsync<OperationCanceledException>(() => bakimlar.ListeleAsync(iptal: iptal.Token), "Bakım sorgusu iptal isteğini iletti.");
        await using (var context = new ArizaBakimDbContext(secenekler))
            Dogrula(await context.Olcumler.CountAsync() == 2 && await context.BakimKayitlari.CountAsync() == 2
                && await context.AnalizSonuclari.CountAsync() == 1, "İlişkiler ve test kayıtları son durumda tutarlı.");
        Console.WriteLine($"Ölçüm/bakım: {sayi} kontrol başarılı.");
    }
}
