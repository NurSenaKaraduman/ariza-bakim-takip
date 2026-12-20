using ArizaBakimTakip.Application.Services;
using ArizaBakimTakip.Infrastructure.Data;
using ArizaBakimTakip.Infrastructure.MachineLearning;
using ArizaBakimTakip.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.ModelEgitimi;

internal static class AnalizKontrolu
{
    public static async Task CalistirAsync(string kok, string modelDosyasi, ModelGirdisi[] test)
    {
        var dosya = Path.Combine(kok, "artifacts", "model-analiz-kontrol", Guid.NewGuid().ToString("N"), "kontrol.db");
        var secenekler = VeritabaniBaglantisi.SecenekleriOlustur(dosya);
        await using (var context = new ArizaBakimDbContext(secenekler))
            await context.Database.EnsureCreatedAsync();

        var makineler = new MakineDeposu(secenekler);
        var olcumDeposu = new OlcumDeposu(secenekler);
        var olcumServisi = new OlcumServisi(olcumDeposu, makineler);
        var tahminci = new MlNetArizaTahmincisi(modelDosyasi);
        var servis = new AnalizServisi(olcumDeposu, new AnalizDeposu(secenekler), tahminci);
        var makine = await new MakineServisi(makineler).EkleAsync("ML-KONTROL", "Model Deneme Makinesi", "Temsili");
        foreach (var satir in new[] { test.First(x => x.Label), test.First(x => !x.Label) })
        {
            var olcum = await olcumServisi.EkleAsync(makine.Id, satir.UrunTipi, satir.HavaSicakligiKelvin,
                satir.IslemSicakligiKelvin, satir.DonusHiziRpm, satir.TorkNm, satir.TakimAsinmasiDakika);
            var sonuc = await servis.AnalizEtAsync(olcum.Id);
            var kayitlar = await new AnalizDeposu(secenekler).ListeleAsync(olcum.Id);
            if (sonuc.Id <= 0 || kayitlar.Count != 1 || kayitlar[0].Id != sonuc.Id
                || kayitlar[0].Skor != sonuc.Skor || kayitlar[0].ArizaVar != sonuc.ArizaVar
                || kayitlar[0].ModelSurumu != sonuc.ModelSurumu)
                throw new InvalidOperationException("Analiz sonucu dosyadan doğru okunamadı.");
            Console.WriteLine($"Test UDI {satir.KayitNo}: veri etiketi={(satir.Label ? "arıza var" : "arıza yok")}; model={(sonuc.ArizaVar ? "arıza var" : "arıza yok")}; ham skor={sonuc.Skor:F4}");
            Console.WriteLine($"Analiz {sonuc.Id} kaydedildi ve yeni bağlantıyla okundu. Sürüm: {sonuc.ModelSurumu}");
        }
        Console.WriteLine($"Analiz deneme dosyası: {dosya}");
    }
}
