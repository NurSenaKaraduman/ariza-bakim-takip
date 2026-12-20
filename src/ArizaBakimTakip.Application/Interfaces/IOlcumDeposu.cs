using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IOlcumDeposu
{
    Task<IReadOnlyList<Olcum>> ListeleAsync(int? makineId = null, CancellationToken iptal = default);
    Task<Olcum?> GetirAsync(int id, CancellationToken iptal = default);
    Task EkleAsync(Olcum olcum, CancellationToken iptal = default);
    Task<bool> AnalizVarMiAsync(int olcumId, CancellationToken iptal = default);
    Task SilAsync(Olcum olcum, CancellationToken iptal = default);
}
