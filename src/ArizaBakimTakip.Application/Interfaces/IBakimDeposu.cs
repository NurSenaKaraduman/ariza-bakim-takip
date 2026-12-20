using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IBakimDeposu
{
    Task<IReadOnlyList<BakimKaydi>> ListeleAsync(int? makineId = null, CancellationToken iptal = default);
    Task<BakimKaydi?> GetirAsync(int id, CancellationToken iptal = default);
    Task EkleAsync(BakimKaydi bakim, CancellationToken iptal = default);
    Task GuncelleAsync(BakimKaydi bakim, CancellationToken iptal = default);
    Task SilAsync(BakimKaydi bakim, CancellationToken iptal = default);
}
