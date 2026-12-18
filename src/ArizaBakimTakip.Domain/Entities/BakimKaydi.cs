namespace ArizaBakimTakip.Domain.Entities;

public sealed class BakimKaydi
{
    public int Id { get; private set; }
    public int MakineId { get; private set; }
    public DateTime BakimTarihi { get; private set; }
    public string Aciklama { get; private set; } = string.Empty;
    public bool Tamamlandi { get; private set; }

    public Makine Makine { get; private set; } = null!;

    private BakimKaydi() { }

    public BakimKaydi(int makineId, DateTime bakimTarihi, string aciklama, bool tamamlandi = false)
    {
        MakineId = GirdiKontrolu.Kimlik(makineId, nameof(makineId));
        if (bakimTarihi == default)
            throw new ArgumentException("Bakım tarihi girilmelidir.", nameof(bakimTarihi));
        BakimTarihi = bakimTarihi;
        Aciklama = GirdiKontrolu.Metin(aciklama, nameof(aciklama), 1000);
        Tamamlandi = tamamlandi;
    }
}
