using ArizaBakimTakip.Domain.Entities;
using Microsoft.ML.Data;

namespace ArizaBakimTakip.Infrastructure.MachineLearning;

public sealed class ModelGirdisi
{
    // KayitNo yalnızca veri bölünmesini izlemek içindir; Features'a eklenmez.
    public int KayitNo { get; set; }
    public string UrunTipi { get; set; } = string.Empty;
    public float HavaSicakligiKelvin { get; set; }
    public float IslemSicakligiKelvin { get; set; }
    public float DonusHiziRpm { get; set; }
    public float TorkNm { get; set; }
    public float TakimAsinmasiDakika { get; set; }
    public bool Label { get; set; }

    public static ModelGirdisi Olcumden(Olcum olcum) => new()
    {
        UrunTipi = olcum.UrunTipi,
        HavaSicakligiKelvin = olcum.HavaSicakligiKelvin,
        IslemSicakligiKelvin = olcum.IslemSicakligiKelvin,
        DonusHiziRpm = olcum.DonusHiziRpm,
        TorkNm = olcum.TorkNm,
        TakimAsinmasiDakika = olcum.TakimAsinmasiDakika
    };

    public Olcum OlcumeCevir(int makineId) => new(makineId, UrunTipi, HavaSicakligiKelvin,
        IslemSicakligiKelvin, DonusHiziRpm, TorkNm, TakimAsinmasiDakika);
}

public sealed class ModelCiktisi
{
    public bool Label { get; set; }
    [ColumnName("PredictedLabel")]
    public bool ArizaVar { get; set; }
    public float Score { get; set; }
}
