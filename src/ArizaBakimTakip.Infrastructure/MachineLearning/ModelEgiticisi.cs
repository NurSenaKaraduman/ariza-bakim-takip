using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.ML;
using Microsoft.ML.Trainers.FastTree;

namespace ArizaBakimTakip.Infrastructure.MachineLearning;

public static class ModelEgiticisi
{
    public static ModelEgitimRaporu Egit(ModelGirdisi[] veriler, string veriDosyasi,
        string modelDosyasi, Action<string> bildir)
    {
        var ml = new MLContext(seed: 42);
        var (egitim, test) = Ai4iVeriOkuyucu.Bol(veriler);
        var egitimData = ml.Data.LoadFromEnumerable(egitim);
        var testData = ml.Data.LoadFromEnumerable(test);

        // Sadece altı girdi: kategori vektörü ve beş sayısal ölçüm.
        // Label, KayitNo ve arıza alt türleri Features içinde değildir.
        var pipeline = ml.Transforms.Categorical.OneHotEncoding("TipVektoru", nameof(ModelGirdisi.UrunTipi))
            .Append(ml.Transforms.Concatenate("Features", "TipVektoru",
                nameof(ModelGirdisi.HavaSicakligiKelvin), nameof(ModelGirdisi.IslemSicakligiKelvin),
                nameof(ModelGirdisi.DonusHiziRpm), nameof(ModelGirdisi.TorkNm), nameof(ModelGirdisi.TakimAsinmasiDakika)))
            .Append(ml.BinaryClassification.Trainers.FastTree(new FastTreeBinaryTrainer.Options
            {
                LabelColumnName = nameof(ModelGirdisi.Label), FeatureColumnName = "Features",
                NumberOfTrees = 100, NumberOfLeaves = 20, MinimumExampleCountPerLeaf = 10,
                LearningRate = 0.2, NumberOfThreads = 1, Seed = 42
            }));

        bildir("[3/6] Eğitim başladı: pipeline.Fit(egitimData). Test satırları eğitime verilmiyor...");
        var sure = Stopwatch.StartNew();
        var model = pipeline.Fit(egitimData); // Modeli gerçekten eğiten satır budur.
        bildir($"Eğitim tamamlandı: {sure.Elapsed.TotalSeconds:F1} saniye.");
        bildir("[4/6] Ayrılmış test verisinde değerlendirme yapılıyor...");
        var skorlar = model.Transform(testData);
        var metrik = ml.BinaryClassification.Evaluate(skorlar, labelColumnName: nameof(ModelGirdisi.Label));
        var tahminler = ml.Data.CreateEnumerable<ModelCiktisi>(skorlar, reuseRowObject: false).ToArray();
        var rapor = new ModelEgitimRaporu
        {
            ModelSurumu = $"ai4i-fasttree-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}",
            EgitimZamaniUtc = DateTimeOffset.UtcNow,
            VeriSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(veriDosyasi))).ToLowerInvariant(),
            ToplamKayit = veriler.Length, ToplamArizali = veriler.Count(x => x.Label),
            EgitimKaydi = egitim.Length, EgitimArizali = egitim.Count(x => x.Label),
            TestKaydi = test.Length, TestArizali = test.Count(x => x.Label),
            Accuracy = metrik.Accuracy, Precision = metrik.PositivePrecision,
            Recall = metrik.PositiveRecall, F1 = metrik.F1Score, RocAuc = metrik.AreaUnderRocCurve,
            HepArizaYokAccuracy = (double)test.Count(x => !x.Label) / test.Length,
            DogruPozitif = tahminler.Count(x => x.Label && x.ArizaVar),
            YanlisNegatif = tahminler.Count(x => x.Label && !x.ArizaVar),
            YanlisPozitif = tahminler.Count(x => !x.Label && x.ArizaVar),
            DogruNegatif = tahminler.Count(x => !x.Label && !x.ArizaVar)
        };
        if (!double.IsFinite(rapor.F1) || !double.IsFinite(rapor.Recall) || !double.IsFinite(rapor.RocAuc))
            throw new InvalidOperationException("Model değerlendirmesi geçerli metrik üretmedi.");

        bildir($"Doğruluk: {rapor.Accuracy:P2} | Precision: {rapor.Precision:P2} | Recall: {rapor.Recall:P2} | F1: {rapor.F1:P2} | ROC AUC: {rapor.RocAuc:F4}");
        bildir($"Doğru arıza: {rapor.DogruPozitif} | Kaçırılan arıza: {rapor.YanlisNegatif} | Yanlış alarm: {rapor.YanlisPozitif} | Doğru arızasız: {rapor.DogruNegatif}");
        bildir($"Karşılaştırma: hep 'arıza yok' deseydik doğruluk {rapor.HepArizaYokAccuracy:P2}, arıza recall ve F1 = 0 olurdu.");

        bildir("[5/6] Model ve değerlendirme raporu kaydediliyor...");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(modelDosyasi))!);
        ml.Model.Save(model, egitimData.Schema, modelDosyasi);
        rapor.ModelSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(modelDosyasi))).ToLowerInvariant();
        File.WriteAllText(Path.ChangeExtension(modelDosyasi, ".json"),
            JsonSerializer.Serialize(rapor, new JsonSerializerOptions { WriteIndented = true }));

        // Diske kaydetme/yükleme tahmini değiştirmiş mi?
        var yuklenen = new MlNetArizaTahmincisi(modelDosyasi);
        using var onceki = ml.Model.CreatePredictionEngine<ModelGirdisi, ModelCiktisi>(model);
        foreach (var satir in test.Take(10))
        {
            var ilk = onceki.Predict(satir);
            var son = yuklenen.TahminEt(satir.OlcumeCevir(1));
            if (ilk.ArizaVar != son.ArizaVar || !float.IsFinite(son.Skor) || Math.Abs(ilk.Score - son.Skor) > 0.00001f)
                throw new InvalidOperationException("Kaydedilen model aynı tahmini üretmedi.");
        }
        bildir("Kaydet/yükle kontrolü: 10 test örneğinde karar ve skor aynı.");
        return rapor;
    }
}
