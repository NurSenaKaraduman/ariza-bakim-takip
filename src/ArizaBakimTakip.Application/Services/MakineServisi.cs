using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Services;

public sealed class MakineServisi : IMakineServisi
{
    private readonly IMakineDeposu depo;

    public MakineServisi(IMakineDeposu depo)
    {
        ArgumentNullException.ThrowIfNull(depo);
        this.depo = depo;
    }

    public Task<IReadOnlyList<Makine>> ListeleAsync(CancellationToken iptal = default)
        => depo.ListeleAsync(iptal);

    public async Task<Makine> GetirAsync(int id, CancellationToken iptal = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return await depo.GetirAsync(id, iptal)
            ?? throw new IsKuraliException("Makine bulunamadı. Listeyi yenileyin.");
    }

    public async Task<Makine> EkleAsync(string kod, string ad, string model, CancellationToken iptal = default)
    {
        var makine = new Makine(kod, ad, model);
        if (await depo.KodKullaniliyorMuAsync(makine.Kod, iptal: iptal))
            throw new IsKuraliException("Bu makine kodu zaten kullanılıyor.");

        await depo.EkleAsync(makine, iptal);
        return makine;
    }

    public async Task<Makine> GuncelleAsync(int id, string kod, string ad, string model, CancellationToken iptal = default)
    {
        var makine = await GetirAsync(id, iptal);
        makine.BilgileriGuncelle(kod, ad, model);

        // Kendi kodunu korumak hata değildir; diğer makineler kontrol edilir.
        if (await depo.KodKullaniliyorMuAsync(makine.Kod, id, iptal))
            throw new IsKuraliException("Bu makine kodu başka bir makinede kullanılıyor.");

        await depo.GuncelleAsync(makine, iptal);
        return makine;
    }

    public async Task SilAsync(int id, CancellationToken iptal = default)
    {
        var makine = await GetirAsync(id, iptal);
        if (await depo.BagliKayitVarMiAsync(id, iptal))
            throw new IsKuraliException("Ölçüm veya bakım kaydı olan makine silinemez.");

        await depo.SilAsync(makine, iptal);
    }
}
