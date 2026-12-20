using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Services;

public sealed class AnalizServisi : IAnalizServisi
{
    private readonly IOlcumDeposu olcumler;
    private readonly IAnalizDeposu analizler;
    private readonly IArizaTahmincisi tahminci;

    public AnalizServisi(IOlcumDeposu olcumler, IAnalizDeposu analizler, IArizaTahmincisi tahminci)
    {
        ArgumentNullException.ThrowIfNull(olcumler);
        ArgumentNullException.ThrowIfNull(analizler);
        ArgumentNullException.ThrowIfNull(tahminci);
        this.olcumler = olcumler;
        this.analizler = analizler;
        this.tahminci = tahminci;
    }

    public async Task<AnalizSonucu> AnalizEtAsync(int olcumId, CancellationToken iptal = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olcumId);
        var olcum = await olcumler.GetirAsync(olcumId, iptal)
            ?? throw new IsKuraliException("Analiz edilecek ölçüm bulunamadı.");
        iptal.ThrowIfCancellationRequested();
        var tahmin = tahminci.TahminEt(olcum);
        var sonuc = new AnalizSonucu(olcumId, tahmin.ArizaVar, tahmin.Skor, tahmin.ModelSurumu);
        await analizler.EkleAsync(sonuc, iptal);
        return sonuc;
    }

    public Task<IReadOnlyList<AnalizSonucu>> ListeleAsync(int? olcumId = null, CancellationToken iptal = default)
    {
        if (olcumId.HasValue)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olcumId.Value);
        return analizler.ListeleAsync(olcumId, iptal);
    }
}
