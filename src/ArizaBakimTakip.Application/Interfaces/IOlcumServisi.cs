using ArizaBakimTakip.Domain.Entities;

namespace ArizaBakimTakip.Application.Interfaces;

public interface IOlcumServisi
{
    Task<IReadOnlyList<Olcum>> ListeleAsync(int? makineId = null, CancellationToken iptal = default);
    Task<Olcum> GetirAsync(int id, CancellationToken iptal = default);
    Task<Olcum> EkleAsync(int makineId, string urunTipi, float havaSicakligiKelvin,
        float islemSicakligiKelvin, float donusHiziRpm, float torkNm, float takimAsinmasiDakika,
        CancellationToken iptal = default);
    Task SilAsync(int id, CancellationToken iptal = default);
}
