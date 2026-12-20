using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IAnalizServisi
{
    Task<AnalizSonucu> AnalizEtAsync(int olcumId, CancellationToken iptal = default);
    Task<IReadOnlyList<AnalizSonucu>> ListeleAsync(int? olcumId = null, CancellationToken iptal = default);
}
