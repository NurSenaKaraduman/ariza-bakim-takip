using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IAnalizDeposu
{
    Task EkleAsync(AnalizSonucu sonuc, CancellationToken iptal = default);
    Task<IReadOnlyList<AnalizSonucu>> ListeleAsync(int? olcumId = null, CancellationToken iptal = default);
}
