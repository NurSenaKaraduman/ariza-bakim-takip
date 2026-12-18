namespace ArizaBakimTakip.Domain.Entities;

public sealed class Olcum
{
    public int Id { get; private set; }
    public int MakineId { get; private set; }
    public DateTime KayitZamaniUtc { get; private set; } = DateTime.UtcNow;
    public string UrunTipi { get; private set; } = string.Empty;
    public float HavaSicakligiKelvin { get; private set; }
    public float IslemSicakligiKelvin { get; private set; }
    public float DonusHiziRpm { get; private set; }
    public float TorkNm { get; private set; }
    public float TakimAsinmasiDakika { get; private set; }

    public Makine Makine { get; private set; } = null!;
    public ICollection<AnalizSonucu> AnalizSonuclari { get; private set; } = new List<AnalizSonucu>();

    private Olcum() { }

    public Olcum(int makineId, string urunTipi, float havaSicakligiKelvin,
        float islemSicakligiKelvin, float donusHiziRpm, float torkNm, float takimAsinmasiDakika)
    {
        MakineId = GirdiKontrolu.Kimlik(makineId, nameof(makineId));
        var tip = GirdiKontrolu.Metin(urunTipi, nameof(urunTipi), 1).ToUpperInvariant();
        if (tip is not ("L" or "M" or "H"))
            throw new ArgumentException("Ürün tipi L, M veya H olmalıdır.", nameof(urunTipi));

        UrunTipi = tip;
        HavaSicakligiKelvin = GirdiKontrolu.Sayi(havaSicakligiKelvin, nameof(havaSicakligiKelvin));
        IslemSicakligiKelvin = GirdiKontrolu.Sayi(islemSicakligiKelvin, nameof(islemSicakligiKelvin));
        DonusHiziRpm = GirdiKontrolu.Sayi(donusHiziRpm, nameof(donusHiziRpm));
        TorkNm = GirdiKontrolu.Sayi(torkNm, nameof(torkNm), sifirOlabilir: true);
        TakimAsinmasiDakika = GirdiKontrolu.Sayi(takimAsinmasiDakika, nameof(takimAsinmasiDakika), sifirOlabilir: true);
    }
}
