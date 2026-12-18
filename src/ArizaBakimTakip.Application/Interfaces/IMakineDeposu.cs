using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

// Verinin nerede tutulacağını değil, hangi işlemlerin gerektiğini söyler.
public interface IMakineDeposu
{
    Task<IReadOnlyList<Makine>> ListeleAsync(CancellationToken iptal = default);
    Task<Makine?> GetirAsync(int id, CancellationToken iptal = default);
    Task<bool> KodKullaniliyorMuAsync(string kod, int? haricId = null, CancellationToken iptal = default);
    Task<bool> BagliKayitVarMiAsync(int makineId, CancellationToken iptal = default);
    Task EkleAsync(Makine makine, CancellationToken iptal = default);
    Task GuncelleAsync(Makine makine, CancellationToken iptal = default);
    Task SilAsync(Makine makine, CancellationToken iptal = default);
}
