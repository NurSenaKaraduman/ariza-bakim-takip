using System.Globalization;
using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Infrastructure.MachineLearning;

public static class Ai4iVeriOkuyucu
{
    private const string Baslik = "UDI,Product ID,Type,Air temperature [K],Process temperature [K],Rotational speed [rpm],Torque [Nm],Tool wear [min],Machine failure,TWF,HDF,PWF,OSF,RNF";

    public static ModelGirdisi[] Oku(string dosyaYolu)
    {
        using var reader = new StreamReader(dosyaYolu);
        if (reader.ReadLine() != Baslik)
            throw new InvalidDataException("AI4I CSV sütunları beklenen sırayla eşleşmiyor.");
        var sonuc = new List<ModelGirdisi>();
        var kimlikler = new HashSet<int>();
        string? satir;
        while ((satir = reader.ReadLine()) is not null)
        {
            var alanlar = satir.Split(','); // Kaynağın bu CSV dosyasında virgül içeren alan yok.
            if (alanlar.Length != 14 || alanlar[8] is not ("0" or "1"))
                throw new InvalidDataException($"CSV satırı veya hedef değeri geçersiz: {sonuc.Count + 2}");
            var kimlik = int.Parse(alanlar[0], CultureInfo.InvariantCulture);
            if (kimlik <= 0 || !kimlikler.Add(kimlik))
                throw new InvalidDataException("Veri kümesinde geçersiz veya tekrarlanan UDI var.");
            float Sayi(int index) => float.Parse(alanlar[index], NumberStyles.Float, CultureInfo.InvariantCulture);
            var olcum = new Olcum(1, alanlar[2], Sayi(3), Sayi(4), Sayi(5), Sayi(6), Sayi(7));
            var girdi = ModelGirdisi.Olcumden(olcum);
            girdi.KayitNo = kimlik;
            girdi.Label = alanlar[8] == "1";
            // Product ID ve TWF/HDF/PWF/OSF/RNF bilinçli olarak modele alınmaz.
            sonuc.Add(girdi);
        }
        if (sonuc.Count < 100 || sonuc.Count(x => x.Label) < 5 || sonuc.Count(x => !x.Label) < 5)
            throw new InvalidDataException("Eğitim ve test için iki sınıfta da yeterli kayıt yok.");
        return sonuc.ToArray();
    }

    public static (ModelGirdisi[] Egitim, ModelGirdisi[] Test) Bol(ModelGirdisi[] veriler)
    {
        var random = new Random(42);
        var egitim = new List<ModelGirdisi>();
        var test = new List<ModelGirdisi>();
        foreach (var grup in veriler.GroupBy(x => x.Label).OrderBy(x => x.Key))
        {
            var sinif = grup.ToArray();
            random.Shuffle(sinif);
            var testSayisi = (int)Math.Round(sinif.Length * 0.2, MidpointRounding.AwayFromZero);
            test.AddRange(sinif.Take(testSayisi));
            egitim.AddRange(sinif.Skip(testSayisi));
        }
        var egitimDizi = egitim.ToArray();
        var testDizi = test.ToArray();
        random.Shuffle(egitimDizi);
        random.Shuffle(testDizi);
        return (egitimDizi, testDizi);
    }
}
