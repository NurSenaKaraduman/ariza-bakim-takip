using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Repositories;

public sealed class OlcumDeposu : IOlcumDeposu
{
    private readonly DbContextOptions<ArizaBakimDbContext> secenekler;

    public OlcumDeposu(DbContextOptions<ArizaBakimDbContext> secenekler)
    {
        ArgumentNullException.ThrowIfNull(secenekler);
        this.secenekler = secenekler;
    }

    public async Task<IReadOnlyList<Olcum>> ListeleAsync(int? makineId = null, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        var sorgu = context.Olcumler.AsNoTracking();
        if (makineId.HasValue)
            sorgu = sorgu.Where(o => o.MakineId == makineId.Value);
        return await sorgu.OrderByDescending(o => o.KayitZamaniUtc).ThenByDescending(o => o.Id).ToListAsync(iptal);
    }

    public async Task<Olcum?> GetirAsync(int id, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.Olcumler.AsNoTracking().SingleOrDefaultAsync(o => o.Id == id, iptal);
    }

    public async Task EkleAsync(Olcum olcum, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.Olcumler.Add(olcum);
        await VeritabaniYazimi.KaydetAsync(context, "Ölçüm", "Ölçümün bağlı olduğu makine bulunamadı. Listeyi yenileyin.", iptal);
    }

    public async Task<bool> AnalizVarMiAsync(int olcumId, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.AnalizSonuclari.AnyAsync(a => a.OlcumId == olcumId, iptal);
    }

    public async Task SilAsync(Olcum olcum, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.Entry(olcum).State = EntityState.Deleted;
        await VeritabaniYazimi.KaydetAsync(context, "Ölçüm", "Analiz sonucu bulunan ölçüm silinemez.", iptal);
    }
}
