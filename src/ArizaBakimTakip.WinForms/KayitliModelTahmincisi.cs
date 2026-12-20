using System.Diagnostics;
using ArizaBakimTakip.Application.Exceptions;
using ArizaBakimTakip.Application.Interfaces;
using ArizaBakimTakip.Application.Models;
using ArizaBakimTakip.Domain.Entities;
using ArizaBakimTakip.Infrastructure.MachineLearning;

namespace ArizaBakimTakip.WinForms;

// Model ilk analizde yüklenir; eksik model makine ve bakım ekranlarını engellemez.
internal sealed class KayitliModelTahmincisi(string modelDosyasi) : IArizaTahmincisi
{
    private readonly Lazy<MlNetArizaTahmincisi> model = new(() => new MlNetArizaTahmincisi(modelDosyasi));

    public ArizaTahmini TahminEt(Olcum olcum)
    {
        MlNetArizaTahmincisi tahminci;
        try { tahminci = model.Value; }
        catch (Exception hata)
        {
            Debug.WriteLine(hata);
            throw new IsKuraliException("Eğitilmiş model yüklenemedi. ZIP ve JSON model dosyalarını kontrol edin, uygulamayı yeniden başlatın.", hata);
        }
        return tahminci.TahminEt(olcum);
    }
}
