using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ArizaBakimTakip.Infrastructure.Data;

public static class VeritabaniBaglantisi
{
    public static DbContextOptions<ArizaBakimDbContext> SecenekleriOlustur(string dosyaYolu)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dosyaYolu);
        var tamYol = Path.GetFullPath(dosyaYolu);
        Directory.CreateDirectory(Path.GetDirectoryName(tamYol)!);

        var baglanti = new SqliteConnectionStringBuilder
        {
            DataSource = tamYol,
            ForeignKeys = true
        };

        return new DbContextOptionsBuilder<ArizaBakimDbContext>()
            .UseSqlite(baglanti.ToString())
            .Options;
    }
}
