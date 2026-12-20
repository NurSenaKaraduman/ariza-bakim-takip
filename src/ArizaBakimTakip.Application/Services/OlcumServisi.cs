using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Services;

public sealed class OlcumServisi : IOlcumServisi
{
    private readonly IOlcumDeposu depo;
    private readonly IMakineDeposu makineler;

    public OlcumServisi(IOlcumDeposu depo, IMakineDeposu makineler)
    {
        ArgumentNullException.ThrowIfNull(depo);
        ArgumentNullException.ThrowIfNull(makineler);
        this.depo = depo;
        this.makineler = makineler;
    }

    public async Task<IReadOnlyList<Olcum>> ListeleAsync(int? makineId = null, CancellationToken iptal = default)
    {
        if (makineId.HasValue)
            await MakineyiDogrulaAsync(makineId.Value, iptal);
        return await depo.ListeleAsync(makineId, iptal);
    }

    public async Task<Olcum> GetirAsync(int id, CancellationToken iptal = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return await depo.GetirAsync(id, iptal)
            ?? throw new IsKuraliException("Ölçüm bulunamadı. Listeyi yenileyin.");
    }

    public async Task<Olcum> EkleAsync(int makineId, string urunTipi, float havaSicakligiKelvin,
        float islemSicakligiKelvin, float donusHiziRpm, float torkNm, float takimAsinmasiDakika,
        CancellationToken iptal = default)
    {
        var olcum = new Olcum(makineId, urunTipi, havaSicakligiKelvin,
            islemSicakligiKelvin, donusHiziRpm, torkNm, takimAsinmasiDakika);
        await MakineyiDogrulaAsync(makineId, iptal);
        await depo.EkleAsync(olcum, iptal);
        return olcum;
    }

    public async Task SilAsync(int id, CancellationToken iptal = default)
    {
        var olcum = await GetirAsync(id, iptal);
        if (await depo.AnalizVarMiAsync(id, iptal))
            throw new IsKuraliException("Analiz sonucu bulunan ölçüm silinemez.");
        await depo.SilAsync(olcum, iptal);
    }

    private async Task MakineyiDogrulaAsync(int id, CancellationToken iptal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        if (await makineler.GetirAsync(id, iptal) is null)
            throw new IsKuraliException("Ölçüm için seçilen makine bulunamadı.");
    }
}
