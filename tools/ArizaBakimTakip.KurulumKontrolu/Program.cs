using System.Text;
using ArizaBakimTakip.KurulumKontrolu;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;
if (args.Length > 1)
{
    Console.Error.WriteLine("Kullanım: KurulumKontrolu [veritabaniDosyasi]");
    return 1;
}

var dosyaYolu = Path.GetFullPath(args.Length == 1
    ? args[0]
    : Path.Combine("artifacts", "oturum18-1", "kontrol.db"));

try
{
    var secenekler = VeritabaniBaglantisi.SecenekleriOlustur(dosyaYolu);

    await using (var yazmaContext = new ArizaBakimDbContext(secenekler))
    {
        // Bu oturumun bağlantı denemesinde ilk şema oluşturulur.
        // EnsureCreated, mevcut bir veritabanının şemasını güncellemez.
        await yazmaContext.Database.EnsureCreatedAsync();

        if (!await yazmaContext.Makineler.AnyAsync(m => m.Kod == "KONTROL-001"))
        {
            var makine = new Makine("KONTROL-001", "Bağlantı Kontrol Makinesi", "Örnek Model");
            yazmaContext.Makineler.Add(makine);
            await yazmaContext.SaveChangesAsync();

            yazmaContext.Olcumler.Add(new Olcum(makine.Id, "M", 300, 310, 1500, 40, 20));
            yazmaContext.BakimKayitlari.Add(new BakimKaydi(
                makine.Id, DateTime.Today, "Bağlantı denemesi için temsili bakım kaydı."));
            await yazmaContext.SaveChangesAsync();
            Console.WriteLine("Örnek makine, ölçüm ve bakım veritabanına kaydedildi.");
        }
        else
        {
            Console.WriteLine("Daha önce kaydedilen örnek kayıt bulundu; tekrar eklenmedi.");
        }
    }

    // Önceki context kapandı. Yeni context, aynı SQLite dosyasından okuyor.
    await using var okumaContext = new ArizaBakimDbContext(secenekler);
    var kayit = await okumaContext.Makineler.AsNoTracking()
        .Include(m => m.Olcumler)
        .Include(m => m.BakimKayitlari)
        .AsSplitQuery()
        .SingleAsync(m => m.Kod == "KONTROL-001");

    if (kayit.Id <= 0 || kayit.Olcumler.Count == 0 || kayit.BakimKayitlari.Count == 0)
        throw new InvalidOperationException("İlişkili örnek kayıtlar geri okunamadı.");

    var tablolar = await okumaContext.Database.SqlQueryRaw<string>(
        "SELECT name AS Value FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name")
        .ToListAsync();
    var beklenenTablolar = new[] { "AnalizSonuclari", "BakimKayitlari", "Makineler", "Olcumler" };
    if (!beklenenTablolar.All(t => tablolar.Contains(t)))
        throw new InvalidOperationException("Beklenen dört tablo oluşturulamadı.");

    Console.WriteLine($"Tablolar: {string.Join(", ", tablolar)}");
    Console.WriteLine($"Geri okunan makine: {kayit.Id} | {kayit.Kod} | {kayit.Ad}");
    Console.WriteLine($"Makineye bağlı ölçüm: {kayit.Olcumler.Count}; bakım: {kayit.BakimKayitlari.Count}");
    Console.WriteLine($"Bu bağlantı denemesinde tahmin çalıştırılmaz. Analiz sayısı: {await okumaContext.AnalizSonuclari.CountAsync()}");
    Console.WriteLine($"Veritabanı dosyası: {dosyaYolu}");
    Console.WriteLine("SQLite bağlantısı, kayıt ve geri okuma başarılı.");
    await CrudKontrolu.CalistirAsync();
    await OlcumBakimKontrolu.CalistirAsync();
    Console.WriteLine("SONUÇ: SQLite, makine, ölçüm ve bakım kontrolleri başarılı.");
    return 0;
}
catch (Exception hata)
{
    Console.Error.WriteLine($"Kurulum kontrolü başarısız: {hata.Message}");
    return 1;
}
