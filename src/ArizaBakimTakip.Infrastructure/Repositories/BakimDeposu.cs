using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Repositories;

public sealed class BakimDeposu : IBakimDeposu
{
    private readonly DbContextOptions<ArizaBakimDbContext> secenekler;

    public BakimDeposu(DbContextOptions<ArizaBakimDbContext> secenekler)
    {
        ArgumentNullException.ThrowIfNull(secenekler);
        this.secenekler = secenekler;
    }

    public async Task<IReadOnlyList<BakimKaydi>> ListeleAsync(int? makineId = null, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        var sorgu = context.BakimKayitlari.AsNoTracking();
        if (makineId.HasValue)
            sorgu = sorgu.Where(b => b.MakineId == makineId.Value);
        return await sorgu.OrderByDescending(b => b.BakimTarihi).ThenByDescending(b => b.Id).ToListAsync(iptal);
    }

    public async Task<BakimKaydi?> GetirAsync(int id, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.BakimKayitlari.AsNoTracking().SingleOrDefaultAsync(b => b.Id == id, iptal);
    }

    public async Task EkleAsync(BakimKaydi bakim, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.BakimKayitlari.Add(bakim);
        await VeritabaniYazimi.KaydetAsync(context, "Bakım kaydı", "Bakımın bağlı olduğu makine bulunamadı. Listeyi yenileyin.", iptal);
    }

    public async Task GuncelleAsync(BakimKaydi bakim, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.Entry(bakim).State = EntityState.Modified;
        await VeritabaniYazimi.KaydetAsync(context, "Bakım kaydı", "Bakımın bağlı olduğu makine bulunamadı. Listeyi yenileyin.", iptal);
    }

    public async Task SilAsync(BakimKaydi bakim, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.Entry(bakim).State = EntityState.Deleted;
        await VeritabaniYazimi.KaydetAsync(context, "Bakım kaydı", "Bakımın bağlı olduğu kayıt değişmiş. Listeyi yenileyin.", iptal);
    }
}
