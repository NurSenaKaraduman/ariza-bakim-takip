using ArizaBakimTakip.Application.Exceptions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Data;

internal static class VeritabaniYazimi
{
    internal static async Task KaydetAsync(ArizaBakimDbContext context, string kayitAdi,
        string iliskiHatasi, CancellationToken iptal)
    {
        try { await context.SaveChangesAsync(iptal); }
        catch (DbUpdateConcurrencyException hata)
        {
            throw new IsKuraliException($"{kayitAdi} artık bulunamıyor. Listeyi yenileyin.", hata);
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqliteException sqlite
            && sqlite.SqliteExtendedErrorCode is 787 or 1811
            && sqlite.Message.Contains("FOREIGN KEY constraint failed", StringComparison.OrdinalIgnoreCase))
        {
            throw new IsKuraliException(iliskiHatasi, hata);
        }
    }
}
