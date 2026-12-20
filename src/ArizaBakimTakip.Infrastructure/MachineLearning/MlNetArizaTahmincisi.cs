using System.Security.Cryptography;
using System.Text.Json;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Application.Models;
using ArizaBakimTakip.Domain.Entities;
using Microsoft.ML;

namespace ArizaBakimTakip.Infrastructure.MachineLearning;

public sealed class MlNetArizaTahmincisi : IArizaTahmincisi
{
    private readonly MLContext ml = new(seed: 42);
    private readonly ITransformer model;
    private readonly string surum;

    public MlNetArizaTahmincisi(string modelDosyasi)
    {
        if (!File.Exists(modelDosyasi) || !File.Exists(Path.ChangeExtension(modelDosyasi, ".json")))
            throw new FileNotFoundException("Eğitilmiş model bulunamadı. Önce ModelEgitimi projesini çalıştırın.");
        var rapor = JsonSerializer.Deserialize<ModelEgitimRaporu>(File.ReadAllText(Path.ChangeExtension(modelDosyasi, ".json")))
            ?? throw new InvalidDataException("Model bilgileri okunamadı.");
        var hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(modelDosyasi))).ToLowerInvariant();
        if (hash != rapor.ModelSha256 || string.IsNullOrWhiteSpace(rapor.ModelSurumu))
            throw new InvalidDataException("Model dosyası ile sürüm bilgileri eşleşmiyor. Modeli yeniden eğitin.");
        surum = rapor.ModelSurumu;
        model = ml.Model.Load(modelDosyasi, out _);
    }

    public ArizaTahmini TahminEt(Olcum olcum)
    {
        ArgumentNullException.ThrowIfNull(olcum);
        // PredictionEngine paylaşılmaz; her çağrıda kendi tahmin motoru kullanılır.
        using var motor = ml.Model.CreatePredictionEngine<ModelGirdisi, ModelCiktisi>(model);
        var sonuc = motor.Predict(ModelGirdisi.Olcumden(olcum));
        return new ArizaTahmini(sonuc.ArizaVar, sonuc.Score, surum);
    }
}
