namespace ArizaBakimTakip.Domain.Entities;

internal static class GirdiKontrolu
{
    internal static string Metin(string deger, string alan, int enFazla)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deger, alan);
        var sonuc = deger.Trim();
        if (sonuc.Length > enFazla)
            throw new ArgumentException($"Bu alan en fazla {enFazla} karakter olabilir.", alan);
        return sonuc;
    }

    internal static int Kimlik(int deger, string alan)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deger, alan);
        return deger;
    }

    internal static float Sayi(float deger, string alan, bool sifirOlabilir = false)
    {
        if (!float.IsFinite(deger) || deger < 0 || (!sifirOlabilir && deger == 0))
            throw new ArgumentOutOfRangeException(alan, "Geçerli bir sayısal değer girilmelidir.");
        return deger;
    }
}
