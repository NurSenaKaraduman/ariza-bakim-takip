using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Services;

public sealed class BakimServisi : IBakimServisi
{
    private readonly IBakimDeposu depo;
    private readonly IMakineDeposu makineler;

    public BakimServisi(IBakimDeposu depo, IMakineDeposu makineler)
    {
        ArgumentNullException.ThrowIfNull(depo);
        ArgumentNullException.ThrowIfNull(makineler);
        this.depo = depo;
        this.makineler = makineler;
    }

    public async Task<IReadOnlyList<BakimKaydi>> ListeleAsync(int? makineId = null, CancellationToken iptal = default)
    {
        if (makineId.HasValue)
            await MakineyiDogrulaAsync(makineId.Value, iptal);
        return await depo.ListeleAsync(makineId, iptal);
    }

    public async Task<BakimKaydi> GetirAsync(int id, CancellationToken iptal = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return await depo.GetirAsync(id, iptal)
            ?? throw new IsKuraliException("Bakım kaydı bulunamadı. Listeyi yenileyin.");
    }

    public async Task<BakimKaydi> EkleAsync(int makineId, DateTime tarih, string aciklama,
        bool tamamlandi = false, CancellationToken iptal = default)
    {
        var bakim = new BakimKaydi(makineId, tarih, aciklama, tamamlandi);
        await MakineyiDogrulaAsync(makineId, iptal);
        await depo.EkleAsync(bakim, iptal);
        return bakim;
    }

    public async Task<BakimKaydi> GuncelleAsync(int id, DateTime tarih, string aciklama,
        bool tamamlandi, CancellationToken iptal = default)
    {
        var bakim = await GetirAsync(id, iptal);
        bakim.BilgileriGuncelle(tarih, aciklama, tamamlandi);
        await depo.GuncelleAsync(bakim, iptal);
        return bakim;
    }

    public async Task SilAsync(int id, CancellationToken iptal = default)
    {
        var bakim = await GetirAsync(id, iptal);
        await depo.SilAsync(bakim, iptal);
    }

    private async Task MakineyiDogrulaAsync(int id, CancellationToken iptal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        if (await makineler.GetirAsync(id, iptal) is null)
            throw new IsKuraliException("Bakım için seçilen makine bulunamadı.");
    }
}
