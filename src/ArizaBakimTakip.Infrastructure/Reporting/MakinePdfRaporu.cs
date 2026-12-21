using ArizaBakimTakip.Domain.Entities;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace ArizaBakimTakip.Infrastructure.Reporting;

// Yalnızca rapor üretir; veritabanını ve kayıtları değiştirmez.
public static class MakinePdfRaporu
{
    private static readonly object fontKilidi = new();
    public static void Kaydet(string dosya, IReadOnlyList<Makine> makineler)
    {
        lock (fontKilidi)
            GlobalFontSettings.FontResolver ??= new WindowsArial();
        using var belge = new PdfDocument();
        belge.Info.Title = "Makine Envanter Raporu";
        var normal = new XFont("Arial", 10);
        var kalin = new XFont("Arial", 11, XFontStyleEx.Bold);
        XGraphics? g = null;
        double y = 0;
        int sayfa = 0;
        void YeniSayfa()
        {
            g?.Dispose();
            var p = belge.AddPage();
            p.Size = PdfSharp.PageSize.A4;
            g = XGraphics.FromPdfPage(p);
            g.DrawString("ARIZA ANALİZİ VE BAKIM TAKİP SİSTEMİ", kalin, XBrushes.DarkSlateBlue, 42, 40);
            g.DrawString("Makine envanteri — tüm kayıtlar", normal, XBrushes.Black, 42, 60);
            g.DrawString($"Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}   Kayıt: {makineler.Count}", normal, XBrushes.Black, 42, 78);
            g.DrawLine(XPens.LightGray, 42, 90, 552, 90);
            g.DrawString($"Sayfa {++sayfa}", normal, XBrushes.Gray, 480, 805);
            y = 113;
        }
        void Satir(string text, bool bold = false)
        {
            var f = bold ? kalin : normal;
            string line = "";
            // Uzun kod/ad/model değerlerini de sayfa genişliğine göre böler.
            foreach (char c in text.Replace('\r', ' ').Replace('\n', ' '))
            {
                if (g!.MeasureString(line + c, f).Width > 505 && line.Length > 0)
                {
                    if (y > 770) YeniSayfa();
                    g!.DrawString(line, f, XBrushes.Black, 42, y); y += 16; line = "";
                }
                line += c;
            }
            if (y > 770) YeniSayfa();
            g!.DrawString(line.Length == 0 ? " " : line, f, XBrushes.Black, 42, y); y += 16;
        }
        YeniSayfa();
        try
        {
            if (makineler.Count == 0) Satir("Kayıtlı makine bulunmuyor.");
            foreach (var m in makineler)
            {
                if (y > 700) YeniSayfa();
                Satir($"#{m.Id}  {m.Kod}", true);
                Satir("Makine adı: " + m.Ad);
                Satir("Ekipman modeli: " + m.Model);
                y += 12;
            }
        }
        finally { g?.Dispose(); }
        // Önce bellekte üret: PDF oluşturma hatası mevcut dosyayı bozmasın.
        using var akis = new MemoryStream();
        belge.Save(akis, false);
        string hedef = Path.GetFullPath(dosya);
        string gecici = Path.Combine(Path.GetDirectoryName(hedef)!, $".rapor-{Guid.NewGuid():N}.tmp");
        try { File.WriteAllBytes(gecici, akis.ToArray()); File.Move(gecici, hedef, true); }
        finally { if (File.Exists(gecici)) File.Delete(gecici); }
    }

    private sealed class WindowsArial : IFontResolver
    {
        public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
            => familyName == "Arial" ? new FontResolverInfo(bold ? "arialbd" : "arial") : null;
        public byte[] GetFont(string faceName)
        {
            string dosya = faceName switch { "arial" => "arial.ttf", "arialbd" => "arialbd.ttf", _ => throw new ArgumentException("Yazı tipi bulunamadı.") };
            return File.ReadAllBytes(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), dosya));
        }
    }
}
