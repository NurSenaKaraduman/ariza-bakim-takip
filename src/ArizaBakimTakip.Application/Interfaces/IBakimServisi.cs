using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IBakimServisi
{
    Task<IReadOnlyList<BakimKaydi>> ListeleAsync(int? makineId = null, CancellationToken iptal = default);
    Task<BakimKaydi> GetirAsync(int id, CancellationToken iptal = default);
    Task<BakimKaydi> EkleAsync(int makineId, DateTime tarih, string aciklama,
        bool tamamlandi = false, CancellationToken iptal = default);
    Task<BakimKaydi> GuncelleAsync(int id, DateTime tarih, string aciklama, bool tamamlandi,
        CancellationToken iptal = default);
    Task SilAsync(int id, CancellationToken iptal = default);
}
