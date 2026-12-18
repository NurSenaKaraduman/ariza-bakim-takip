namespace ArizaBakimTakip.Domain.Entities;

public sealed class AnalizSonucu
{
    public int Id { get; private set; }
    public int OlcumId { get; private set; }
    public DateTime AnalizZamaniUtc { get; private set; } = DateTime.UtcNow;
    public bool ArizaVar { get; private set; }
    public float Skor { get; private set; }
    public string ModelSurumu { get; private set; } = string.Empty;

    public Olcum Olcum { get; private set; } = null!;

    private AnalizSonucu() { }

    public AnalizSonucu(int olcumId, bool arizaVar, float skor, string modelSurumu)
    {
        OlcumId = GirdiKontrolu.Kimlik(olcumId, nameof(olcumId));
        if (!float.IsFinite(skor))
            throw new ArgumentOutOfRangeException(nameof(skor), "Model skoru sonlu bir sayı olmalıdır.");
        ArizaVar = arizaVar;
        Skor = skor;
        ModelSurumu = GirdiKontrolu.Metin(modelSurumu, nameof(modelSurumu), 100);
    }
}
