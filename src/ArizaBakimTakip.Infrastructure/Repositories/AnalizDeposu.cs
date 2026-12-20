using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Repositories;

public sealed class AnalizDeposu : IAnalizDeposu
{
    private readonly DbContextOptions<ArizaBakimDbContext> secenekler;

    public AnalizDeposu(DbContextOptions<ArizaBakimDbContext> secenekler)
    {
        ArgumentNullException.ThrowIfNull(secenekler);
        this.secenekler = secenekler;
    }

    public async Task EkleAsync(AnalizSonucu sonuc, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.AnalizSonuclari.Add(sonuc);
        await VeritabaniYazimi.KaydetAsync(context, "Analiz sonucu", "Analiz edilecek ölçüm artık bulunamıyor.", iptal);
    }

    public async Task<IReadOnlyList<AnalizSonucu>> ListeleAsync(int? olcumId = null, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        var sorgu = context.AnalizSonuclari.AsNoTracking();
        if (olcumId.HasValue)
            sorgu = sorgu.Where(a => a.OlcumId == olcumId.Value);
        return await sorgu.OrderByDescending(a => a.AnalizZamaniUtc).ThenByDescending(a => a.Id).ToListAsync(iptal);
    }
}
