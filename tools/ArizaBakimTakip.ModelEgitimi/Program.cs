using System.Globalization;
using System.Text;
using ArizaBakimTakip.Infrastructure.MachineLearning;
using ArizaBakimTakip.ModelEgitimi;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
if (args.Length > 1 || (args.Length == 1 && args[0] is not ("--kontrol" or "--analiz-kontrol")))
{
    Console.Error.WriteLine("Kullanım: ModelEgitimi [--kontrol | --analiz-kontrol]");
    return 1;
}

try
{
    var klasor = new DirectoryInfo(AppContext.BaseDirectory);
    while (klasor is not null && !File.Exists(Path.Combine(klasor.FullName, "ArizaBakimTakip.sln")))
        klasor = klasor.Parent;
    var kok = klasor?.FullName ?? AppContext.BaseDirectory;
    var veriDosyasi = Path.Combine(kok, "data", "ai4i2020.csv");
    var modelDosyasi = Path.Combine(kok, "models", "ariza-model.zip");
    Console.WriteLine("ML.NET MODEL EĞİTİMİ — AI4I 2020");
    Console.WriteLine("Altı ölçüm girdisinden, bu kayıtta arıza var/yok sınıflandırması.");
    Console.WriteLine("[1/6] CSV okunuyor ve değerler doğrulanıyor...");
    var veriler = Ai4iVeriOkuyucu.Oku(veriDosyasi);
    var bolum = Ai4iVeriOkuyucu.Bol(veriler);
    Console.WriteLine($"Toplam: {veriler.Length} | Arızalı: {veriler.Count(x => x.Label)} | Arızasız: {veriler.Count(x => !x.Label)}");
    Console.WriteLine($"[2/6] Eğitim: {bolum.Egitim.Length} ({bolum.Egitim.Count(x => x.Label)} arızalı) | Test: {bolum.Test.Length} ({bolum.Test.Count(x => x.Label)} arızalı)");
    var egitimKimlikleri = bolum.Egitim.Select(x => x.KayitNo).ToHashSet();
    if (bolum.Test.Any(x => egitimKimlikleri.Contains(x.KayitNo)) || bolum.Egitim.Length + bolum.Test.Length != veriler.Length)
        throw new InvalidOperationException("Eğitim ve test kayıtları ayrılmadı.");
    Console.WriteLine("Eğitim/test kayıtları çakışmıyor. Label ve arıza türü sütunları girdilerden ayrı.");
    if (args.Contains("--kontrol"))
    {
        Console.WriteLine("SONUÇ: Veri ve eğitim/test ayrımı doğrulandı. Model eğitilmedi.");
        return 0;
    }
    if (!args.Contains("--analiz-kontrol"))
    {
        Console.WriteLine();
        Console.WriteLine("EĞİTİMİ BAŞLATMAK İÇİN ENTER'A BAS. Bu adıma kadar eğitim yapılmadı.");
        if (Console.ReadLine() is null)
            throw new InvalidOperationException("Eğitim başlatılmadı. ModelEgitimi projesini Ctrl+F5 ile açıp Enter'a basın.");
        ModelEgiticisi.Egit(veriler, veriDosyasi, modelDosyasi, Console.WriteLine);
    }
    Console.WriteLine("[6/6] Kaydedilen ölçümden tahmin üretilip SQLite'a yazılıyor...");
    await AnalizKontrolu.CalistirAsync(kok, modelDosyasi, bolum.Test);
    Console.WriteLine($"Model: {modelDosyasi}");
    Console.WriteLine(args.Contains("--analiz-kontrol")
        ? "SONUÇ: Kayıtlı modelle analiz kaydı başarılı."
        : "SONUÇ: Model eğitimi, değerlendirme ve analiz kaydı başarılı.");
    return 0;
}
catch (Exception hata)
{
    Console.Error.WriteLine($"Model işlemi başarısız: {hata.Message}");
    return 1;
}
