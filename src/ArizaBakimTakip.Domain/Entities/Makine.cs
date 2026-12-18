namespace ArizaBakimTakip.Domain.Entities;

public sealed class Makine
{
    public int Id { get; private set; }
    public string Kod { get; private set; } = string.Empty;
    public string Ad { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;

    public ICollection<Olcum> Olcumler { get; private set; } = new List<Olcum>();
    public ICollection<BakimKaydi> BakimKayitlari { get; private set; } = new List<BakimKaydi>();

    // EF Core veritabanından nesne oluştururken bu kurucuyu kullanabilir.
    private Makine() { }

    public Makine(string kod, string ad, string model)
    {
        BilgileriGuncelle(kod, ad, model);
    }

    // İlk günün bellekteki örnek listesiyle uyumluluk için korunmuştur.
    public Makine(int id, string kod, string ad, string model) : this(kod, ad, model)
    {
        Id = GirdiKontrolu.Kimlik(id, nameof(id));
    }

    public void BilgileriGuncelle(string kod, string ad, string model)
    {
        // Önce hepsi doğrulanır: son alanda hata olursa nesne yarım değişmez.
        var temizKod = GirdiKontrolu.Metin(kod, nameof(kod), 30);
        var temizAd = GirdiKontrolu.Metin(ad, nameof(ad), 100);
        var temizModel = GirdiKontrolu.Metin(model, nameof(model), 100);

        Kod = temizKod;
        Ad = temizAd;
        Model = temizModel;
    }
}
