using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IMakineServisi
{
    Task<IReadOnlyList<Makine>> ListeleAsync(CancellationToken iptal = default);
    Task<Makine> GetirAsync(int id, CancellationToken iptal = default);
    Task<Makine> EkleAsync(string kod, string ad, string model, CancellationToken iptal = default);
    Task<Makine> GuncelleAsync(int id, string kod, string ad, string model, CancellationToken iptal = default);
    Task SilAsync(int id, CancellationToken iptal = default);
}
