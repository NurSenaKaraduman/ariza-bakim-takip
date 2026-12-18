using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Application.Services;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using ArizaBakimTakip.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.KurulumKontrolu;

internal static class CrudKontrolu
{
    public static async Task CalistirAsync()
    {
        // Her çalıştırma yeni bir deneme dosyası kullanır; önceki kayıtları silmez.
        var dosyaYolu = Path.GetFullPath(Path.Combine("artifacts", "crud-kontrol", Guid.NewGuid().ToString("N"), "kontrol.db"));
        var secenekler = VeritabaniBaglantisi.SecenekleriOlustur(dosyaYolu);
        await using (var context = new ArizaBakimDbContext(secenekler))
            await context.Database.EnsureCreatedAsync();

        IMakineDeposu depo = new MakineDeposu(secenekler);
        IMakineServisi servis = new MakineServisi(depo);
        var kontrolSayisi = 0;
        Console.WriteLine();
        Console.WriteLine("MAKİNE CRUD VE İŞ KURALI KONTROLLERİ");
        Console.WriteLine($"Ayrı deneme dosyası: {dosyaYolu}");

        void Dogrula(bool kosul, string aciklama)
        {
            if (!kosul)
                throw new InvalidOperationException($"CRUD kontrolü başarısız: {aciklama}");
            Console.WriteLine($"[BAŞARILI {++kontrolSayisi}] {aciklama}");
        }

        async Task HataBekleAsync<T>(Func<Task> islem, string aciklama, string? mesajParcasi = null) where T : Exception
        {
            try { await islem(); }
            catch (T hata)
            {
                Dogrula(mesajParcasi is null || hata.Message.Contains(mesajParcasi, StringComparison.Ordinal), aciklama);
                return;
            }
            throw new InvalidOperationException($"Beklenen {typeof(T).Name} oluşmadı: {aciklama}");
        }

        Dogrula((await servis.ListeleAsync()).Count == 0, "Yeni deneme veritabanı boş.");
        var birinci = await servis.EkleAsync(" CRUD-002 ", " CNC Freze ", " Model A ");
        var geriOkunan = await new MakineServisi(new MakineDeposu(secenekler)).GetirAsync(birinci.Id);
        Dogrula(birinci.Id > 0 && geriOkunan.Kod == "CRUD-002" && geriOkunan.Ad == "CNC Freze" && geriOkunan.Model == "Model A",
            "Makine eklendi; boşluklar temizlendi ve yeni servisle dosyadan okundu.");

        var ikinci = await servis.EkleAsync("CRUD-001", "Torna", "Model B");
        var liste = await servis.ListeleAsync();
        Dogrula(liste.Count == 2 && liste[0].Kod == "CRUD-001" && liste[1].Kod == "CRUD-002", "Makineler kod sırasıyla listelendi.");

        await servis.GuncelleAsync(birinci.Id, "CRUD-002", "CNC Freze Güncel", "Model A2");
        Dogrula((await servis.GetirAsync(birinci.Id)).Ad == "CNC Freze Güncel", "Makine kendi kodunu koruyarak güncellendi.");
        await servis.GuncelleAsync(birinci.Id, "CRUD-003", "Yeni Ad", "Model A3");
        var guncel = await servis.GetirAsync(birinci.Id);
        Dogrula(guncel.Id == birinci.Id && guncel.Kod == "CRUD-003" && guncel.Ad == "Yeni Ad" && guncel.Model == "Model A3",
            "Kod, ad ve model güncellendi; makine kimliği korundu.");

        await HataBekleAsync<IsKuraliException>(() => servis.EkleAsync(" CRUD-003 ", "Tekrar", "Model"),
            "Aynı kodla ikinci makine eklenmesi engellendi.", "zaten kullanılıyor");
        await HataBekleAsync<IsKuraliException>(() => servis.GuncelleAsync(birinci.Id, ikinci.Kod, "Yanlış Ad", "Yanlış Model"),
            "Başka makinenin koduyla güncelleme engellendi.", "başka bir makinede");
        Dogrula((await servis.GetirAsync(birinci.Id)).Kod == "CRUD-003" && (await servis.GetirAsync(birinci.Id)).Ad == "Yeni Ad",
            "Reddedilen güncelleme veritabanındaki kaydı değiştirmedi.");

        await HataBekleAsync<ArgumentException>(() => servis.EkleAsync(" ", "Ad", "Model"), "Boş makine kodu reddedildi.");
        await HataBekleAsync<ArgumentException>(() => servis.EkleAsync(new string('X', 31), "Ad", "Model"), "30 karakteri aşan kod reddedildi.");
        await HataBekleAsync<ArgumentException>(() => servis.GuncelleAsync(birinci.Id, "DEGISMESIN", "Değişmesin", " "),
            "Geçersiz güncelleme reddedildi.");
        var atomikOrnek = new Makine("SABIT", "Sabit Ad", "Sabit Model");
        await HataBekleAsync<ArgumentException>(() => { atomikOrnek.BilgileriGuncelle("YENI", "Yeni Ad", ""); return Task.CompletedTask; },
            "Nesne üzerinde geçersiz son alan hata verdi.");
        Dogrula(atomikOrnek.Kod == "SABIT" && atomikOrnek.Ad == "Sabit Ad" && atomikOrnek.Model == "Sabit Model",
            "Hatalı güncellemede nesne yarım değişmedi.");

        await HataBekleAsync<IsKuraliException>(() => servis.GetirAsync(int.MaxValue), "Olmayan makineyi getirme açıklamalı hata verdi.", "bulunamadı");
        await HataBekleAsync<IsKuraliException>(() => servis.GuncelleAsync(int.MaxValue, "X", "Ad", "Model"), "Olmayan makineyi güncelleme reddedildi.", "bulunamadı");
        await HataBekleAsync<IsKuraliException>(() => servis.SilAsync(int.MaxValue), "Olmayan makineyi silme reddedildi.", "bulunamadı");
        await HataBekleAsync<ArgumentOutOfRangeException>(() => servis.GetirAsync(0), "Geçersiz kimlik reddedildi.");

        var bakimli = await servis.EkleAsync("BAKIM-001", "Bakımlı Makine", "Model C");
        await using (var context = new ArizaBakimDbContext(secenekler))
        {
            context.Olcumler.Add(new Olcum(birinci.Id, "M", 300, 310, 1500, 40, 20));
            context.BakimKayitlari.Add(new BakimKaydi(bakimli.Id, DateTime.Today, "CRUD deneme bakımı."));
            await context.SaveChangesAsync();
        }
        await HataBekleAsync<IsKuraliException>(() => servis.SilAsync(birinci.Id), "Ölçümü olan makinenin silinmesi engellendi.", "silinemez");
        await HataBekleAsync<IsKuraliException>(() => servis.SilAsync(bakimli.Id), "Bakımı olan makinenin silinmesi engellendi.", "silinemez");
        await servis.GuncelleAsync(birinci.Id, "CRUD-003", "Ölçümlü Makine", "Model A4");
        await using (var context = new ArizaBakimDbContext(secenekler))
            Dogrula(await context.Olcumler.CountAsync(o => o.MakineId == birinci.Id) == 1, "Güncelleme bağlı ölçüm kaydını korudu.");

        await servis.SilAsync(ikinci.Id);
        Dogrula(await depo.GetirAsync(ikinci.Id) is null && (await servis.ListeleAsync()).Count == 2, "Bağlı kaydı olmayan makine silindi.");

        // Ön kontrolden sonra veri değişse bile veritabanının son koruması sürer.
        await HataBekleAsync<IsKuraliException>(() => depo.EkleAsync(new Makine("CRUD-003", "Tekrar", "Model")),
            "Doğrudan depoda da benzersiz kod hatası anlaşılır mesaja çevrildi.", "zaten kullanılıyor");
        await HataBekleAsync<IsKuraliException>(() => depo.SilAsync(birinci),
            "Doğrudan depoda da bağlı kayıt silme hatası anlaşılır mesaja çevrildi.", "silinemez");
        await HataBekleAsync<IsKuraliException>(() => depo.GuncelleAsync(ikinci),
            "İşlem öncesi silinmiş kayıt için açıklamalı hata verildi.", "Listeyi yenileyin");

        using var iptal = new CancellationTokenSource();
        iptal.Cancel();
        await HataBekleAsync<OperationCanceledException>(() => servis.ListeleAsync(iptal.Token), "İptal isteği veri erişimine iletildi.");
        await using (var context = new ArizaBakimDbContext(secenekler))
            Dogrula(await context.Makineler.CountAsync() == 2 && await context.Olcumler.CountAsync() == 1
                && await context.BakimKayitlari.CountAsync() == 1 && await context.AnalizSonuclari.CountAsync() == 0,
                "Son durumda makineler ve ilişkiler tutarlı; henüz analiz üretilmedi.");

        Console.WriteLine($"Makine CRUD: {kontrolSayisi} kontrol başarılı.");
    }
}
