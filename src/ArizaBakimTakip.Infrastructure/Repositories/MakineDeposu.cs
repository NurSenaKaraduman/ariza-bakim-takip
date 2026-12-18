using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Repositories;

public sealed class MakineDeposu : IMakineDeposu
{
    private readonly DbContextOptions<ArizaBakimDbContext> secenekler;

    public MakineDeposu(DbContextOptions<ArizaBakimDbContext> secenekler)
    {
        ArgumentNullException.ThrowIfNull(secenekler);
        this.secenekler = secenekler;
    }

    public async Task<IReadOnlyList<Makine>> ListeleAsync(CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.Makineler.AsNoTracking().OrderBy(m => m.Kod).ToListAsync(iptal);
    }

    public async Task<Makine?> GetirAsync(int id, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.Makineler.AsNoTracking().SingleOrDefaultAsync(m => m.Id == id, iptal);
    }

    public async Task<bool> KodKullaniliyorMuAsync(string kod, int? haricId = null, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.Makineler.AnyAsync(m => m.Kod == kod && (!haricId.HasValue || m.Id != haricId.Value), iptal);
    }

    public async Task<bool> BagliKayitVarMiAsync(int makineId, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        return await context.Olcumler.AnyAsync(o => o.MakineId == makineId, iptal)
            || await context.BakimKayitlari.AnyAsync(b => b.MakineId == makineId, iptal);
    }

    public async Task EkleAsync(Makine makine, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.Makineler.Add(makine);
        await KaydetAsync(context, iptal);
    }

    public async Task GuncelleAsync(Makine makine, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        // Ayrı context'ten gelen tek makineyi güncelle; ilişki listelerini değiştirme.
        context.Entry(makine).State = EntityState.Modified;
        await KaydetAsync(context, iptal);
    }

    public async Task SilAsync(Makine makine, CancellationToken iptal = default)
    {
        await using var context = new ArizaBakimDbContext(secenekler);
        context.Entry(makine).State = EntityState.Deleted;
        await KaydetAsync(context, iptal);
    }

    private static async Task KaydetAsync(ArizaBakimDbContext context, CancellationToken iptal)
    {
        try
        {
            await context.SaveChangesAsync(iptal);
        }
        catch (DbUpdateConcurrencyException hata)
        {
            throw new IsKuraliException("Makine artık bulunamıyor. Listeyi yenileyin.", hata);
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // Kontrolden sonra başka bir işlem aynı kodu eklemiş olabilir.
            throw new IsKuraliException("Bu makine kodu zaten kullanılıyor.", hata);
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqliteException sqlite
            && sqlite.SqliteExtendedErrorCode is 787 or 1811
            && sqlite.Message.Contains("FOREIGN KEY constraint failed", StringComparison.OrdinalIgnoreCase))
        {
            throw new IsKuraliException("Ölçüm veya bakım kaydı olan makine silinemez.", hata);
        }
    }
}
