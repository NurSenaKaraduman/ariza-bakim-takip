namespace ArizaBakimTakip.Domain.Entities;

public sealed class Makine
{
    public int Id { get; }
    public string Kod { get; }
    public string Ad { get; }
    public string Model { get; }

    public Makine(int id, string kod, string ad, string model)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(kod);
        ArgumentException.ThrowIfNullOrWhiteSpace(ad);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);

        Id = id;
        Kod = kod.Trim();
        Ad = ad.Trim();
        Model = model.Trim();
    }
}
